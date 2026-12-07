# Research: Customer API Keys

## Credential representation

**Decision**: Generate at least 256 random bits using a cryptographic RNG. Use a public, random credential identifier
and high-entropy secret; persist the secret only as authenticated ciphertext in the customer domain, encrypted with a
key supplied through Customer application settings; persist a SHA-256 verifier for lookup and constant-time comparison;
never log or publish plaintext or ciphertext. Every domain verifies the presented secret by hashing it and comparing it
to the replicated verifier, so domains do not decrypt the secret and do not need the Customer encryption key. Isolate
key kind from provider identities and use a separate 1:1 credential-details record keyed by an opaque identity ID, with
customer FK, indexed unique verifier, expiry and lifecycle data. The local replica retains only active verification
data; revoked credentials are removed from snapshots and local authentication projections.

**Rationale**: Existing `Identity.Id` is an identity-provider subject and is used by `GetByVerifiableToken...` and cache
keys. A raw key or verifier as that ID risks accidental collisions, leakage and confusion with ordinary
identity-provider subjects. A typed identity plus separate details keeps the user's preferred identity relationship and
reusable reconciliation while separating credentials, states and lookup semantics. A fast cryptographic digest is
suitable for uniformly random high-entropy machine-generated secrets; the entropy requirement is essential. Treat
verifier, ciphertext and identifiers as sensitive operational data. Fail closed if the Customer application's configured
encryption key is missing or invalid. Avoid distributing that key to every domain; verifiers are sufficient for request
authentication.

**Alternatives considered**: Distribute encrypted secret (rejected; domains receive verifiers only); store all fields
directly on identity (nullable and lifecycle coupling); wholly independent key table (simpler credential isolation but
forfeits explicit identity relationship); use key or verifier as provider ID (unsafe). The encryption key is
application-settings configuration and must be protected by deployment configuration controls.

## Request authentication and access

**Decision**: Use `Authorization: ApiKey <public-key-id>.<secret>` as a Skedular-defined scheme alongside existing
`Authorization: Bearer <token>`; a request uses exactly one scheme. Verify before populating trusted request context
with the opaque identity/customer and an explicit API-key authentication kind. Extend existing customer
helper/repositories to use that validated identity. Do not put the raw header into context, cache keys, trace baggage or
logs. Apply the existing customer authorization after identification. Only validated key authentication bypasses SSO
checks, across all domain implementations; management explicitly checks a valid bearer session and customer ownership;
API-key requests cannot manage credentials. Preserve normal bearer flows. The Fusion gateway forwards `Authorization`
unchanged to the selected downstream API; it does not authenticate, rewrite or log credentials.

**Rationale**: `src/shared/Enterprise.Shared/Security/Token/SecurityContextEnricherMiddleware.cs` currently handles
bearer tokens; providers set context verifiable identity and domain customer services resolve it. Context presently does
not establish an authentication-kind signal. SSO authorization exists in multiple domain services and cannot be bypassed
merely by trusting a caller-supplied header.

**Alternatives considered**: Send API key as bearer token (contrary to requested header); use header presence for bypass
(spoofable); place secret in existing verifiable-token cache key (secret leakage).

## Customer event replication and cache invalidation

**Decision**: Use the existing full Customer event and subscriber flow. Every customer publication includes the full set
of non-revoked API-key identities and verification metadata. Subscribers use their existing timestamp ordering and
identity rebuild behavior; absent identities, including revoked keys, are removed from their local identity/key tables.
After applying a removal, subscribers purge the corresponding Redis customer and API-key lookup entries. API-key
authentication lookup uses a 60-second absolute HybridCache lifetime, including the in-memory layer. No revision field,
freshness RPC, separate topic, durable invalidation queue, domain acknowledgment, or propagation status is introduced.
Domains wait for normal event delivery; event delay can therefore delay revocation in a domain.

**Rationale**: This matches the established customer replication pattern and the requested one-way event model. The
in-memory TTL bounds stale cache entries after they are created; it does not promise end-to-end event delivery timing.

**Alternatives considered**: A key-specific topic or acknowledgment protocol (outside scope); a revision/freshness
service (unneeded duplication of current customer replication); publishing revocation tombstones (the full customer
event carries the remaining identity set).

## Management UI and one-time secret

**Decision**: Add create/list/revoke operations to Customer GraphQL through service-owned models; expose the secret only
on the creation response, with no-store handling and no logging. Ensure the secret is held only in ephemeral component
state and removed on dismissal/navigation; never write it into persisted Relay records, browser storage, cacheable URLs
or telemetry. Return safe metadata and stable IDs for Relay normalization and targeted refetch. Add accessible copy,
expiration input, loss warning, confirmation and failure/retry states.

**Rationale**: Existing `webapp` and `webapp-teams` have customer `my-settings` profile screens, while `webapp-host`
settings are host operations and `webapp-spaces` lacks the same profile route. Implement profile access in all four
without treating organization settings as customer settings.

**Alternatives considered**: Operator-only management (contrary to user decision); independently duplicated UI in each
app (inconsistent); secret in normal customer query (violates one-time disclosure).
