# Feature Specification: Customer API Keys

**Feature Branch**: `codex/050-customer-api-keys`

**Created**: 2026-12-06

**Status**: Draft

**Input**: Customer-owned API keys with optional expiration, distributed customer recognition and authentication across customer-facing domains.

## Clarifications

### Session 2026-12-06

- Q: Should a customer be able to create and revoke API keys using an existing API key? → A: No. Creating or revoking an API key requires a valid bearer session belonging to the customer; API key authentication cannot perform either action.
- Q: What should happen if a domain cannot confirm whether its API-key information is current? → A: It may accept cached keys for up to 60 seconds after the last freshness confirmation, then must reject them until freshness is restored.

- Q: Where should customers manage their API keys in this first release? → A: On the existing customer profile page in all four web apps, supported by a management API.

- Q: Who should be allowed to create and revoke a customer’s API keys? → A: Only the signed-in customer can manage their own keys.

- Q: How should key revocation propagate and invalidate caches? → A: Publish the current set of non-revoked keys in the customer event. Each domain subscriber removes absent keys from its local replica and purges Redis; in-memory cached entries may remain for at most one minute. The identity table is a preferred option to evaluate during implementation.
- Q: If a domain detects that its credential revision is behind the customer domain, should it fetch a fresh snapshot directly? → A: No. Credential state is distributed only through the normal customer event stream; a lagging domain waits for events to arrive. No direct snapshot fetch, replay trigger, or republishing control is provided.

- Q: What session is required to manage API keys? → A: Any valid bearer session for the signed-in customer is sufficient for now; no separate recent interactive sign-in is required.

- Q: Should requests already authenticated with a key be allowed to finish after revocation? → A: Yes. Revocation prevents new authentication after domain propagation and cache invalidation; requests already authenticated may finish.

- Q: When should the profile show a key as revoked? → A: Immediately after the customer-domain revocation succeeds; show propagation status separately until every eligible domain confirms processing.

- Q: If a customer event is delayed past the freshness limit, should API-key requests fail closed? → A: Yes. The customer accepts temporary loss of API access during event delays; a domain denies API-key requests after the 60-second freshness proof expires and resumes only after the normal event stream makes its replica current.

- Q: Should propagation be complete only after every eligible customer-authenticating domain acknowledges the revocation? → A: Yes. Completion is measured against the eligible-domain set captured for that revocation.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Establish an API key (Priority: P1)

An authorized customer can create more than one independently identifiable API key, with or without an expiration date, to allow integrations to act on their behalf. Skedular generates each secret and displays it once. Customers manage keys on the existing customer profile page in all four web apps.

**Why this priority**: A credential must exist before an integration can use it.

**Independent Test**: Establish two keys for one customer, one expiring and one without expiration, and verify their ownership and separate status.

**Acceptance Scenarios**:

1. **Given** an eligible customer, **When** an authorized actor establishes two keys, **Then** both belong to that customer and have distinct identities.
2. **Given** a key with a future expiration or no expiration, **When** it is established, **Then** its expiration choice is retained.
3. **Given** an expiration at or before the current time, **When** a key is established, **Then** the request is rejected.
4. **Given** a newly created key, **When** the secret is shown, **Then** it is shown only once and cannot be returned again through management views; a lost key must be replaced.
5. **Given** a request authenticated with an API key, **When** it attempts to create or revoke a key, **Then** the action is denied.

### User Story 2 - Authenticate across domains (Priority: P1)

An integration presents a customer API key using the `ApiKey` scheme in the `Authorization` header and is recognized as the associated customer by each customer-facing domain that accepts customer authentication. Each request uses one `Authorization` scheme: `Bearer` or `ApiKey`.

**Why this priority**: Credential creation alone does not provide API access.

**Independent Test**: Use an active key for the same customer against each eligible domain and verify the resulting customer identity and existing authorization decisions.

**Acceptance Scenarios**:

1. **Given** an active key and an eligible domain that has received its current state, **When** the key is presented, **Then** the request is authenticated as its owning customer and existing authorization is applied.
2. **Given** an expired, known-revoked, unknown, or malformed key, **When** it is presented, **Then** authentication fails without revealing whether the key or customer exists. A newly revoked key may remain usable until the domain processes the customer event and any existing in-memory cache entry expires.
3. **Given** existing bearer authentication, **When** a valid bearer credential is presented without an API key, **Then** existing behavior remains available.
4. **Given** a client has both a bearer token and an API key, **When** it sends `Authorization: Bearer <token>`, **Then** existing bearer authentication is used; to authenticate with the API key, it must instead send `Authorization: ApiKey <public-key-id>.<secret>`.
5. **Given** a customer subject to SSO, **When** a valid API key is presented, **Then** the customer is authenticated without an SSO challenge and the customer’s existing permissions are applied.

### User Story 3 - Manage and revoke access (Priority: P1)

An authorized customer can identify and revoke an individual key without interrupting the customer's other keys or normal sign-in.

**Why this priority**: A leaked or obsolete credential must be stoppable.

**Independent Test**: Revoke one of two active keys and check both across eligible domains after propagation.

**Acceptance Scenarios**:

1. **Given** two active keys belonging to a customer, **When** one is revoked, **Then** the customer event contains the remaining key but not the revoked key, and each domain removes the revoked key from its local replica and purges the affected Redis cache. The other key remains usable.
2. **Given** a key reaches its expiration instant, **When** it is presented, **Then** authentication fails, including where customer details were previously cached.
3. **Given** a customer is deleted or disabled under existing account rules, **When** an associated key is presented, **Then** it cannot bypass those rules.
4. **Given** a revoked key remains in a domain’s in-memory cache when its subscriber processes the update, **When** at most one minute has elapsed since that cached entry was created, **Then** that cache entry can no longer authenticate the revoked key.

### Edge Cases

- Domain updates may arrive late, more than once, or out of order; older information must not restore revoked access.
- When customer events are delayed or a domain is unavailable, API-key requests fail closed after the 60-second freshness proof expires. The customer accepts temporary loss of API access; the domain waits for normal event delivery to restore access. Operators must be able to detect delayed propagation.
- Until propagation to every eligible domain is confirmed, management must not report revocation as fully effective.
- Errors, audit records, logs, and ordinary customer views must not expose a usable secret.
- Keys with identical values must not authenticate as different customers.
- Clock-boundary checks use the expiration instant, not a local calendar-day interpretation.

- Requests already authenticated before a revocation takes effect in their domain may finish; revocation applies to subsequent authentication attempts.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: The system MUST associate each API key with exactly one customer and support multiple independently managed keys per customer.
- **FR-002**: Each key MUST support an optional expiration instant; keys without one remain valid until revoked or otherwise invalidated.
- **FR-003**: Skedular MUST generate each key secret, display it once at creation, and never reveal or return it again afterward. A lost key MUST be replaced with a newly generated key.
- **FR-004**: The customer domain MUST store each generated API-key secret encrypted at rest using an encryption key supplied through its application settings. It MUST also store a SHA-256 verifier of the high-entropy secret. Events and domain replicas MUST contain only the public key ID and verifier, never plaintext or ciphertext. Domains MUST verify a presented secret by calculating SHA-256 and comparing it in constant time; they MUST NOT need the customer-domain encryption key or decrypt the stored secret.
- **FR-005**: The customer domain MUST remain authoritative for key ownership, expiration and revocation. Customer events MUST carry the current full set of non-revoked keys and their non-recoverable verification material; a revoked key MUST be absent. Each eligible domain subscriber MUST reconcile its locally replicated keys to that set, removing keys no longer present.
- **FR-006**: The gateway MUST forward the `Authorization` header unchanged to the downstream API selected for the request. Every eligible customer-facing domain MUST accept `Authorization: ApiKey <public-key-id>.<secret>`, resolve it to its owning customer and apply the resulting customer's existing access rules. Existing `Authorization: Bearer <token>` authentication MUST remain supported.
- **FR-007**: An API key MUST identify its owning customer; all existing customer permissions MUST apply. Per-key permission restrictions are outside this release.
- **FR-008**: The system MUST reject expired, known-revoked, malformed and unknown API keys. A request MUST present one supported `Authorization` scheme: `Bearer` or `ApiKey`; the two credentials cannot be combined in one header. A newly revoked key is subject to the event propagation and cache behavior in FR-010 and FR-011.
- **FR-009**: Authorized actors MUST be able to list a customer's keys by safe identifying metadata and revoke each key independently, without revealing its usable secret in subsequent views. The existing customer profile page in all four web apps MUST provide key creation, listing and revocation, backed by a management API.
- **FR-010**: Each eligible domain subscriber MUST purge affected Redis customer cache entries when it processes a customer event that removes an API key. An in-memory customer cache entry MUST live no longer than one minute from creation and MUST NOT be extended by access. Expiration MUST be enforced at the instant of expiry even if a cache entry remains present.
- **FR-011**: The system MUST mark a key revoked in the customer profile immediately after the customer-domain revocation succeeds. The system MUST expose propagation separately and MUST NOT claim global propagation complete until every domain in the eligible-domain set captured for that revocation has processed the update and affected in-memory entries can no longer be used. Event delivery delays or unavailable domains MUST be visible to operators; the one-minute in-memory cache limit is not an end-to-end propagation guarantee. If a domain cannot confirm credential-state freshness, it MUST reject API-key authentication after 60 seconds from its last confirmation until freshness is restored.
- **FR-012**: Duplicate or out-of-order updates MUST NOT reinstate older key state, including after a key is revoked.
- **FR-013**: Only the signed-in customer may create, list or revoke their own keys; all requests to manage another customer’s keys MUST be denied. Creating or revoking a key requires a valid bearer session belonging to the customer; API key authentication MUST NOT authorize either action.
- **FR-014**: The system MUST retain an audit trail of key creation and revocation, including actor, customer, key identifier and time, without recording a usable secret.
- **FR-015**: Sensitive credential material MUST be protected in persistent storage, transit, logs, error responses and normal management views. Missing or invalid Customer application-settings encryption configuration MUST prevent API-key creation and MUST fail closed for credential storage; Customer startup must report the configuration failure without exposing key material. Other domains MUST NOT require this encryption configuration to verify API keys.
- **FR-016**: Existing customer authentication and authorization MUST remain functional when no API key is presented.
- **FR-017**: Operators MUST be able to identify failed propagation and credential lifecycle failures without access to the secret.
- **FR-018**: API key authentication MUST bypass SSO enforcement in this release, including for customers otherwise subject to SSO. SSO enforcement for API key access is deferred to future work.

### Key Entities *(include if feature involves data)*

- **Customer**: The account on whose behalf an integration acts and whose existing access rules apply.
- **API key**: An independently identifiable credential belonging to one customer, with creation time, optional expiration, and active or revoked state.
- **Domain credential projection**: The information a customer-facing domain needs to recognize a customer and enforce current key state.
- **Credential audit event**: An accountable record of a key lifecycle action, excluding the secret.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: In acceptance testing, a customer can establish two independently managed keys, including one with no expiration and one with a future expiration.
- **SC-002**: In acceptance testing, an active key identifies the same customer in 100% of eligible domains after propagation.
- **SC-003**: In acceptance testing, 100% of eligible subscribers remove absent keys from their local replicas and purge the affected Redis cache after processing a revocation event; incomplete propagation is visible to an operator.
- **SC-004**: In acceptance testing, expired, known-revoked, unknown and malformed credentials are denied, including out-of-order-update cases; no in-memory cache entry remains usable more than one minute after creation.
- **SC-005**: In acceptance testing, authorized users can identify and revoke an individual key within two minutes without disrupting another active key.
- **SC-006**: In security review, no usable key appears in ordinary management views, operational logs, audit entries or error messages after its initial delivery.

## Assumptions

- This first release covers customer-level credentials for existing customer-facing authenticated capabilities; it does not introduce a new independent service account. Keys do not have independent permission scopes. Key creation and revocation require a valid customer bearer session even though API keys inherit the customer’s other existing permissions.
- Enforcing SSO for API key access is outside this release and is deferred to future work.
- The customer database stores the generated secret as ciphertext using an encryption key supplied through Customer application settings and stores its SHA-256 verifier. Domain events and replicas contain only the public key ID and verifier, never ciphertext or plaintext. Each domain verifies presented secrets by calculating SHA-256 and comparing in constant time; only Customer needs the encryption key.
- A credential's expiry is evaluated as an absolute instant. Revocation is permanent; replacement is performed by creating another key.
- One minute bounds the lifetime of an in-memory cache entry, not customer-event delivery time or total revocation propagation time.
- Each API key is represented by a typed customer `Identity` with a separate one-to-one `ApiKeyCredential` record for credential-specific fields. The identity ID is opaque and contains neither the secret nor verifier.
- The eligible domain inventory and operational verification of event ordering and propagation belong in planning.
- Customer-facing documentation, operational logging, generated contract alignment, domain ownership and proportionate tests are subject to the applicable review gates in the Skedular constitution.
