---
description: "Dependency-ordered implementation tasks for customer API keys"
---

# Tasks: Customer API Keys

**Input**: [plan.md](plan.md), [spec.md](spec.md), [research.md](research.md), [data-model.md](data-model.md), [contracts/](contracts/), [quickstart.md](quickstart.md)

**Tests**: Included because the specification requires verifiable acceptance scenarios and the constitution mandates
unit and proportionate infrastructure-boundary tests. Integration assertions use repositories, never direct EF access.
Follow existing method-based test file and AutoFakeItEasyData conventions.

**Format**: `- [ ] Tnnn [P?] [USn?] Action with paths`; `[P]` denotes independent files and no dependency on unfinished
tasks in the same parallel batch. Story tests may be authored before their production tasks but must be executed after
the corresponding interfaces exist; test-first is not required.

## Phase 1: Setup

- [X] T001 Inventory every customer-authenticating API host, its SSO check, customer subscriber, local identity model,
  lookup cache, Redis namespace and AppHost in `specs/050-customer-api-keys/plan.md`; record explicit included/excluded
  status for customer, booking, location, marketplace, organization, team, core, Slack and MsTeams.
- [X] T002 [P] Inventory customer-profile entry points and shared settings navigation for `src/web/apps/webapp/`,
  `src/web/apps/webapp-teams/`, `src/web/apps/webapp-spaces/` and `src/web/apps/webapp-host/`; record the four-app route
  strategy in `specs/050-customer-api-keys/plan.md`.
- [X] T003 [P] Inspect applicable nested agent notes and existing tests, EF migrations, generated contracts and
  cache/subscriber conventions under `src/customer/`, `src/shared/Enterprise.Shared/` and the domains identified in
  T001; record implementation-specific commands and constraints in `specs/050-customer-api-keys/quickstart.md`.

## Phase 2: Foundational (blocks all stories)

- [X] T004 Define a stable non-secret typed identity and credential model with exact field names and constraints from
  `specs/050-customer-api-keys/data-model.md` for `Identity.id`, `Identity.kind`, `Identity.customerId`,
  `Identity.customer`, `ApiKeyCredential.identityId`, `ApiKeyCredential.identity`, `ApiKeyCredential.publicKeyId`,
  `ApiKeyCredential.encryptedSecret`, `ApiKeyCredential.verifier`, `ApiKeyCredential.label`,
  `ApiKeyCredential.createdAt`, `ApiKeyCredential.expiresAt` and `ApiKeyCredential.revokedAt` in
  `src/customer/shared/Customer.Shared/Models/` and `src/customer/shared/Customer.Shared/Database/Entities/`; keep
  `Identity.kind` as a domain enum and its persisted entity property as a stable string constant, never an enum ordinal.
  Co-locate the enum, constants and conversion/name extensions, use explicit bidirectional switch-based conversions with
  an explicit unknown-value policy, and follow the `BookingFrequency` pattern in
  `src/booking/shared/Booking.Shared/Models/BookingFrequency.cs` with string persistence and mapping as in
  `src/booking/shared/Booking.Shared/Database/Entities/RecurringBooking.cs` and
  `src/booking/shared/Booking.Shared/Mappers/EntityMapper.cs`. Use explicit FK/navigation mappings and keep existing
  provider identity values compatible.
- [X] T005 Implement Customer-owned API-key credential persistence for encrypted secret, verifier, label, optional
  expiry and revocation in `src/customer/shared/Customer.Shared/Database/Entities/` and
  `src/customer/shared/Customer.Shared/Repositories/`; keep persistence behind repositories and add no audit/revision
  fields.
- [X] T006 Generate and inspect the Customer EF migration, designer and snapshot for T004–T005 from the source mappings
  in `src/customer/shared/Customer.Shared/Database/Migrations/`; verify existing customer/provider identities migrate
  safely.
- [X] T007 Define shared authenticated request-kind and verified customer/identity context without storing raw secrets
  in `src/shared/Enterprise.Shared/Context/` and `src/shared/Enterprise.Shared/Security/`; distinguish validated API-key
  authentication from interactive identity-provider authentication.
- [X] T008 [P] Implement cryptographically random credential generation, canonical public-ID/secret format, SHA-256
  verification and constant-time comparison based on `ApiKeyCredential.publicKeyId` and `ApiKeyCredential.verifier` in
  `specs/050-customer-api-keys/data-model.md` in shared authentication code under
  `src/shared/Enterprise.Shared/Security/`; verification must not require or distribute the Customer storage encryption
  key.
- [X] T009 [P] Add unit tests for trusted context-kind transitions, secret generation/verification, malformed formats,
  collisions and no raw secret exposure in `src/shared/Enterprise.Shared.UnitTests/Security/` and
  `src/shared/Enterprise.Shared.UnitTests/Context/`.
- [X] T010 Add the typed identity kind and safe API-key metadata to the existing full Customer event in
  `api-definitions/events/skedular/customer_v1_value.proto`; do not add a new topic, revision or acknowledgment
  contract.
- [X] T013 Map the current full Customer identity set, including active API-key metadata, in
  `src/customer/shared/Customer.Shared/Mappers/EventMapper.cs` and include credential records in the Customer repository
  graph used for publication.
- [X] T014 Add repository/outbox boundary tests for full identity publication, revoked-key absence, rollback behavior
  and key-id collisions in `src/customer/domain/Customer.Domain.IntegrationTests/`; assert through repositories.

**Checkpoint**: Typed identities, encrypted Customer storage, shared request context and the existing full Customer
event contract are ready; user story work can begin with the dependencies listed below.

## Phase 3: User Story 1 — Establish an API key (P1)

**Goal**: A signed-in customer can create multiple keys with optional expiration and receive each generated secret once.

**Independent test**: Create two keys for one customer, with and without expiry, verify separate safe metadata and that
neither secret can be retrieved after its initial display. This proves creation; cross-domain access is covered in US2.

### Tests for User Story 1

- [X] T015 [P] [US1] Add service unit tests for own-customer creation, multiple keys, future/null/past expiration,
  entropy, collisions, failed publication and no secret disclosure in
  `src/customer/apis/Customer.Api.UnitTests/Services/`.
- [X] T016 [P] [US1] Add GraphQL response tests for bearer-session owner-only service enforcement, one-time secret and
  no-store behavior in `src/customer/apis/Customer.Api.UnitTests/GraphQL/Customer/`.
- [X] T017 [P] [US1] Add shared component tests for creation, expiration submission, copy-once display, dismissal and
  error/retry behavior in `src/web/packages/shared/`; all four web apps consume this shared component.

### Implementation for User Story 1

- [X] T018 Implement creation with authenticated encryption of `ApiKeyCredential.encryptedSecret` using Customer
  appsettings configuration, reject missing/invalid configuration, enforce the 100-character label maximum and
  future/null expiry, and log safely in Customer API services and repositories.
- [X] T019 Add service-owned GraphQL create/list/revoke operations with valid bearer-session ownership, safe metadata
  and a no-store creation response in `src/customer/apis/Customer.Api/GraphQL/Customer/`.
- [X] T020 [US1] After T019 defines the backend GraphQL source operations, run `scripts/generate-graphql.sh` and inspect
  generated schema changes under `api-definitions/graphql/` before implementing frontend Relay operations.
- [X] T021 [US1] Implement reusable accessible key creation/list UI and isolated ephemeral secret handling in
  `src/web/packages/shared/`, following `specs/050-customer-api-keys/contracts/customer-api-keys.md`; never persist the
  secret in Relay/browser state, URLs, telemetry or logs.
- [X] T022 [P] [US1] Integrate the shared profile key-management entry into
  `src/web/apps/webapp/src/components/mySettings/` and its profile route with stable Relay records/refetch and no page
  reload.
- [X] T023 [P] [US1] Integrate the shared profile key-management entry into
  `src/web/apps/webapp-teams/src/components/mySettings/` and its profile route with stable Relay records/refetch and no
  page reload.
- [X] T024 [P] [US1] Add customer-profile access and integrate shared key creation/list UI in
  `src/web/apps/webapp-spaces/src/` without treating organization settings as the customer profile.
- [X] T025 [P] [US1] Add customer-profile access and integrate shared key creation/list UI in
  `src/web/apps/webapp-host/src/` without replacing host operations settings.
- [X] T026 [US1] After T022–T025 define the four app Relay operations, run `pnpm --dir src/web relay` and inspect
  generated changes under `src/web/apps/`.

**Checkpoint**: Creation and one-time display are available; cross-domain authentication and revocation are handled in
US2 and US3.

## Phase 4: User Story 2 — Authenticate across domains (P1)

**Goal**: A valid customer key identifies its owner across eligible domains, retains existing permissions, and bypasses
only SSO.

**Independent test**: Provision a test credential and current projection, authenticate against each inventoried host,
and compare its customer/authorization outcome with interactive authentication; test invalid, expired, malformed and
unknown credentials.

### Tests for User Story 2

- [X] T027 Add middleware/provider unit tests for Bearer and ApiKey parsing, bearer precedence, malformed/multiple
  values, trusted context, expiry rejection, generic failures and secret-free logs in
  `src/shared/Enterprise.Shared.UnitTests/Security/`.
- [X] T028 Add controlled-time API-key authentication and cache tests for valid, malformed, expired and deleted/revoked
  customer credentials, including the 60-second absolute local cache bound; do not add revision-proof tests.
- [X] T029 Add a focused test that validated API-key authentication bypasses SSO while retaining the existing downstream
  customer authorization pipeline in shared security tests.
- [X] T030 Add a narrow Customer event/repository integration test for full identity replication and removal of
  identities absent from the received event in `src/customer/domain/Customer.Domain.IntegrationTests/`; no RPC or
  acknowledgment flow.

### Implementation for User Story 2

- [X] T031 Parse `Authorization: Bearer` and `Authorization: ApiKey` in `SecurityContextEnricherMiddleware`; preserve
  bearer behavior, reject malformed/multiple values, and only set trusted API-key context after verification.
- [X] T033 Extend Customer repositories and cached services across eligible domains to resolve API keys by public key
  ID/verifier; use the opaque identity ID as the existing customer verifiable token, never the raw secret or verifier as
  a cache key.
- [X] T034 Update all nine API security registrations so only validated API-key context bypasses SSO; retain membership,
  permission and interactive bearer behavior.
- [X] T035 Forward `Authorization` unchanged through the gateway and register API-key verification in each eligible
  host. Only Customer needs storage-encryption configuration; replicas use event-provided verifier data.
- [X] T036 Exercise valid/invalid keys and bearer flows against representative eligible routes using existing domain
  test harnesses; record actual domain coverage in quickstart.

**Checkpoint**: Authentication uses locally replicated customer identity data; complete event replication and cache
acceptance in US3.

## Phase 5: User Story 3 — Manage and revoke access (P1)

**Goal**: The signed-in owner can revoke a key; all eligible domains reconcile the full key set, invalidate caches and
show the customer’s local revocation state immediately.

**Independent test**: Revoke one of two keys, process its snapshot in every eligible domain, verify Redis eviction and
bounded local cache, and confirm the other key remains usable.

### Tests for User Story 3

- [X] T037 Add Customer service and GraphQL tests for bearer-owned list/create/revoke, repeat revoke, event contents,
  no-store secret response and safe errors/logs in `src/customer/apis/Customer.Api.UnitTests/`.
- [X] T038 Add subscriber/cache tests for full identity rebuilds, removal of absent identities, Redis eviction for
  public-key and identity lookup entries, duplicate delivery and the 60-second cache limit in eligible domain unit-test
  projects.
- [X] T039 Add persistence/Kafka/Redis boundary tests for event processing, cache eviction and restart behavior; assert
  persisted state through repository APIs.
- [X] T040 Add profile component tests for create, one-time secret dismissal, revoke, accessibility and error/retry
  behavior in the shared UI and four app test locations.

### Implementation for User Story 3

- [X] T041 Implement owner-only bearer-session revoke with the Customer event/outbox transaction and safe lifecycle
  logs; no audit or revision writes.
- [X] T042 Implement typed API-key identity and one-to-one credential projections in all eight domains’
  models/entities/repositories; preserve the existing Customer FK direction and provider identities, and generate each
  EF migration/snapshot.
- [X] T043 Reconcile the full identity list through each existing CustomerSubscriber, preserve provider identities,
  follow existing event timestamp ordering, and remove local key identities absent from the event.
- [X] T044 Purge API-key lookup, customer verifiable-token, existence and identity-to-customer cache entries when
  credentials change; cap authentication cache entries at an absolute 60 seconds.
- [X] T045 Purge relevant Redis entries after applying the existing Customer event; add no acknowledgment, separate
  topic, durable receipt tracking or propagation status.
- [X] T047 Implement shared create/list/revoke controls and immediate profile state in all four apps; use targeted
  client state updates and never reload the page.
- [X] T049 Document event-only propagation, the 60-second local cache bound, appsettings encryption configuration and
  validation steps in quickstart; omit acknowledgment/freshness operations.

**Checkpoint**: Revocation converges through the existing one-way Customer event flow; the profile does not expose
domain receipt or propagation status.

## Phase 6: Polish & Cross-Cutting Concerns

- [X] T050 Run `scripts/generate-graphql.sh` and `pnpm --dir src/web relay`, build the event-consuming projects per
  repository convention, and generate/inspect all nine EF migrations from model source.
- [X] T051 Run the solution build and focused backend/web unit suites; record exact outcomes and integration-test limits
  in quickstart.
- [X] T052 Run cross-domain lifecycle and four-app acceptance scenarios when the local database/Kafka/Redis stack is
  available; record outcomes in quickstart.
- [X] T053 Review public API-key/SSO documentation or record why existing interactive sign-in guidance remains accurate
  in quickstart.
- [X] T054 Review Customer appsettings encryption and verifier-only domain handling; inspect for credential material in
  logs and record results in quickstart.
- [X] T055 Run `graphify update .` after implementation and inspect tracked changes under `graphify-out/`; preserve
  unrelated changes.

## Dependencies & Execution Order

- Setup T001–T003 precedes host-specific design. Foundational T004–T014 provides the typed identity, Customer-owned
  credential, event contract and shared auth context; no revision service is added. T004–T006 and T010–T013 are ordered
  by schema/contract dependencies; T007–T009 can proceed separately where files do not overlap.
- US1 follows foundational work. Its service and GraphQL operations precede schema generation T020; frontend Relay
  operations T022–T025 follow backend schema generation T020 and may run in parallel after T021, followed by Relay
  generation T026.
- US2 can be developed against seeded credentials and projections after foundational work; T031 precedes host wiring and
  T036. It integrates with US1 for real creation.
- US3 can develop repository/subscriber and invalidation tests after the foundation; it depends on US1's credential
  model and creation behavior, and integrates with US2 for actual authentication verification. T042 precedes T043–T045;
  the profile updates immediately from the Customer-domain mutation response.
- Complete source generation after backend and UI operations. Validate event delivery, cache invalidation and all four
  profile entry points against the existing domain flows; a local-stack acceptance pass remains separate from the
  implementation build.

## Parallel Examples

- **US1**: After backend schema generation T020 and shared UI T021, T022 (webapp), T023 (Teams), T024 (Spaces), and T025
  (Host) touch separate app trees; T026 regenerates Relay afterward. T015–T017 may be authored in parallel.
- **US2**: T027, T028, T029 and T030 target separate test areas. Domain-specific SSO adapters can be implemented
  concurrently only when assigned disjoint domain paths and after shared trusted-context interfaces exist.
- **US3**: T037–T040 target separate test areas. After T042, subscriber reconciliation and cache invalidation work can
  be split across disjoint domain paths.

## Implementation Strategy

1. Deliver setup and foundational contracts, then US1 creation and one-time display.
2. Implement US2 and US3 using existing Customer event projections and subscriber/cache behavior.
3. Verify eligible domains and all four profile entry points; domains catch up through normal one-way event delivery.
4. Preserve existing user changes, record real validation outcomes, and do not claim deployment or tests that were not
   performed.
