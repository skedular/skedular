---
description: "Dependency-ordered implementation tasks for customer API keys"
---

# Tasks: Customer API Keys

**Input**: [plan.md](plan.md), [spec.md](spec.md), [research.md](research.md), [data-model.md](data-model.md), [contracts/](contracts/), [quickstart.md](quickstart.md)

**Tests**: Included because the specification requires verifiable acceptance scenarios and the constitution mandates unit and proportionate infrastructure-boundary tests. Integration assertions use repositories, never direct EF access. Follow existing method-based test file and AutoFakeItEasyData conventions.

**Format**: `- [ ] Tnnn [P?] [USn?] Action with paths`; `[P]` denotes independent files and no dependency on unfinished tasks in the same parallel batch. Story tests may be authored before their production tasks but must be executed after the corresponding interfaces exist; test-first is not required.

## Phase 1: Setup

- [ ] T001 Inventory every customer-authenticating API host, its SSO check, customer subscriber, local identity model, lookup cache, Redis namespace and AppHost in `specs/050-customer-api-keys/plan.md`; record explicit included/excluded status for customer, booking, location, marketplace, organization, team, core, Slack and MsTeams.
- [ ] T002 [P] Inventory customer-profile entry points and shared settings navigation for `src/web/apps/webapp/`, `src/web/apps/webapp-teams/`, `src/web/apps/webapp-spaces/` and `src/web/apps/webapp-host/`; record the four-app route strategy in `specs/050-customer-api-keys/plan.md`.
- [ ] T003 [P] Inspect applicable nested agent notes and existing tests, EF migrations, generated contracts and cache/subscriber conventions under `src/customer/`, `src/shared/Enterprise.Shared/` and the domains identified in T001; record implementation-specific commands and constraints in `specs/050-customer-api-keys/quickstart.md`.

## Phase 2: Foundational (blocks all stories)

- [ ] T004 Define a stable non-secret typed identity and credential model with exact field names and constraints from `specs/050-customer-api-keys/data-model.md` for `Identity.id`, `Identity.kind`, `Identity.customerId`, `Identity.customer`, `ApiKeyCredential.identityId`, `ApiKeyCredential.identity`, `ApiKeyCredential.publicKeyId`, `ApiKeyCredential.encryptedSecret`, `ApiKeyCredential.verifier`, `ApiKeyCredential.label`, `ApiKeyCredential.createdAt`, `ApiKeyCredential.expiresAt` and `ApiKeyCredential.revokedAt` in `src/customer/shared/Customer.Shared/Models/` and `src/customer/shared/Customer.Shared/Database/Entities/`; keep `Identity.kind` as a domain enum and its persisted entity property as a stable string constant, never an enum ordinal. Co-locate the enum, constants and conversion/name extensions, use explicit bidirectional switch-based conversions with an explicit unknown-value policy, and follow the `BookingFrequency` pattern in `src/booking/shared/Booking.Shared/Models/BookingFrequency.cs` with string persistence and mapping as in `src/booking/shared/Booking.Shared/Database/Entities/RecurringBooking.cs` and `src/booking/shared/Booking.Shared/Mappers/EntityMapper.cs`. Use explicit FK/navigation mappings and keep existing provider identity values compatible.
- [ ] T005 Implement customer-owned persistence and concurrency for `Customer.credentialRevision` and `CredentialAudit.id`, `CredentialAudit.customerId`, `CredentialAudit.keyId`, `CredentialAudit.actorCustomerId`, `CredentialAudit.action` and `CredentialAudit.occurredAt` as defined in `specs/050-customer-api-keys/data-model.md` in `src/customer/shared/Customer.Shared/Database/Entities/` and `src/customer/shared/Customer.Shared/Repositories/`; keep all persistence operations in repositories.
- [ ] T006 Generate and inspect the Customer EF migration, designer and snapshot for T004–T005 from the source mappings in `src/customer/shared/Customer.Shared/Database/Migrations/`; verify existing customer/provider identities migrate safely.
- [ ] T007 Define shared authenticated request-kind and verified customer/identity context without storing raw secrets in `src/shared/Enterprise.Shared/Context/` and `src/shared/Enterprise.Shared/Security/`; distinguish validated API-key authentication from interactive identity-provider authentication.
- [ ] T008 [P] Implement cryptographically random credential generation, canonical public-ID/secret format, SHA-256 verification and constant-time comparison based on `ApiKeyCredential.publicKeyId` and `ApiKeyCredential.verifier` in `specs/050-customer-api-keys/data-model.md` in shared authentication code under `src/shared/Enterprise.Shared/Security/`; verification must not require or distribute the Customer storage encryption key.
- [ ] T009 [P] Add unit tests for trusted context-kind transitions, secret generation/verification, malformed formats, collisions and no raw secret exposure in `src/shared/Enterprise.Shared.UnitTests/Security/` and `src/shared/Enterprise.Shared.UnitTests/Context/`.
- [ ] T010 Add presence-aware full credential snapshot, customer revision and durable domain acknowledgment definitions to `api-definitions/events/skedular/customer_v1_value.proto` and appropriate new event definitions in `api-definitions/events/skedular/`; specify `Customer.credentialRevision`, `DomainAcknowledgment.customerId`, `DomainAcknowledgment.revision`, `DomainAcknowledgment.domainId` and `DomainAcknowledgment.invalidationCompletedAt` per `specs/050-customer-api-keys/data-model.md`.
- [ ] T011 Define an authenticated internal authoritative revision-check contract in `api-definitions/grpc/skedular/` with semantics in `specs/050-customer-api-keys/contracts/replication-and-freshness.md`; run `api-definitions/events/generate.sh` and build relevant consuming projects so generated protobuf surfaces exist before downstream code.
- [ ] T012 Implement the customer authoritative revision service and transport adapter in `src/customer/shared/Customer.Shared/Repositories/` and `src/customer/apis/Customer.Api/Grpc/`; read committed owner state, route transport through services only, and add service/authentication boundary tests in `src/customer/apis/Customer.Api.UnitTests/`.
- [ ] T013 Implement atomic full-set customer snapshot mapping and outbox publication with version/presence, customer revision and transactional audit in `src/customer/shared/Customer.Shared/Mappers/EventMapper.cs`, `src/customer/shared/Customer.Shared/Publishers/CustomerOutboxPublisher.cs` and `src/customer/shared/Customer.Shared/Repositories/`; legacy events must never imply an empty set.
- [ ] T014 Add repository/outbox boundary tests for atomic revision changes, snapshot presence, empty set, rollback and collisions in `src/customer/domain/Customer.Domain.IntegrationTests/` using repository-layer assertions.

**Checkpoint**: Typed identities, protection, contract definitions and authoritative revision are ready; user story work can begin with the dependencies listed below.

## Phase 3: User Story 1 — Establish an API key (P1)

**Goal**: A signed-in customer can create multiple keys with optional expiration and receive each generated secret once.

**Independent test**: Create two keys for one customer, with and without expiry, verify separate safe metadata and that neither secret can be retrieved after its initial display. This proves creation, not usable cross-domain access.

### Tests for User Story 1

- [ ] T015 [P] [US1] Add service unit tests for own-customer creation, multiple keys, future/null/past expiration, entropy, collisions, failed publication and no secret disclosure in `src/customer/apis/Customer.Api.UnitTests/Services/`.
- [ ] T016 [P] [US1] Add GraphQL authorization and response tests for valid bearer-session owner-only management, one-time secret and no-store behavior in `src/customer/apis/Customer.Api.UnitTests/GraphQL/Customer/`.
- [ ] T017 [P] [US1] Add component tests for creation, expiration validation, copy-once display, dismissal and error/retry behavior in `src/web/packages/shared/` and the four `src/web/apps/` test locations selected in T002.

### Implementation for User Story 1

- [ ] T018 [US1] Implement creation with authenticated encryption of `ApiKeyCredential.encryptedSecret` using the Customer application's configured settings key, reject missing/invalid configuration, and safe-list service methods with future/null expiry validation, `ApiKeyCredential.expiresAt` and `ApiKeyCredential.createdAt` per `specs/050-customer-api-keys/data-model.md`, and safe structured create/failure logs in `src/customer/apis/Customer.Api/Services/` and `src/customer/shared/Customer.Shared/Repositories/`.
- [ ] T019 [US1] Add service-only GraphQL create/list operations, owner and valid bearer-session enforcement, no-store creation response and safe metadata mapping in `src/customer/apis/Customer.Api/GraphQL/Customer/` and `src/customer/apis/Customer.Api/Mappers/`.
- [ ] T020 [US1] After T019 defines the backend GraphQL source operations, run `scripts/generate-graphql.sh` and inspect generated schema changes under `api-definitions/graphql/` before implementing frontend Relay operations.
- [ ] T021 [US1] Implement reusable accessible key creation/list UI and isolated ephemeral secret handling in `src/web/packages/shared/`, following `specs/050-customer-api-keys/contracts/customer-api-keys.md`; never persist the secret in Relay/browser state, URLs, telemetry or logs.
- [ ] T022 [P] [US1] Integrate the shared profile key-management entry into `src/web/apps/webapp/src/components/mySettings/` and its profile route with stable Relay records/refetch and no page reload.
- [ ] T023 [P] [US1] Integrate the shared profile key-management entry into `src/web/apps/webapp-teams/src/components/mySettings/` and its profile route with stable Relay records/refetch and no page reload.
- [ ] T024 [P] [US1] Add customer-profile access and integrate shared key creation/list UI in `src/web/apps/webapp-spaces/src/` without treating organization settings as the customer profile.
- [ ] T025 [P] [US1] Add customer-profile access and integrate shared key creation/list UI in `src/web/apps/webapp-host/src/` without replacing host operations settings.
- [ ] T026 [US1] After T022–T025 define the four app Relay operations, run `pnpm --dir src/web relay` and inspect generated changes under `src/web/apps/`.

**Checkpoint**: Creation is demonstrable with key-authentication capability disabled until US2 and US3 release gates pass.

## Phase 4: User Story 2 — Authenticate across domains (P1)

**Goal**: A valid customer key identifies its owner across eligible domains, retains existing permissions, bypasses only SSO, and fails closed on stale credential state.

**Independent test**: Provision a test credential and current projection, authenticate against each inventoried host, and compare its customer/authorization outcome with interactive authentication; test invalid, expired, ambiguous and freshness-failed requests.

### Tests for User Story 2

- [ ] T027 [P] [US2] Add middleware and provider unit tests covering `Authorization: Bearer` and `Authorization: ApiKey` scheme selection, malformed/multiple credentials, trusted context, constant-time verification outcome, generic failures, expiry and secret-free logging in `src/shared/Enterprise.Shared.UnitTests/Security/`.
- [ ] T028 [P] [US2] Add unit tests with controlled time for `FreshnessProof.customerId`, `FreshnessProof.domainId`, `FreshnessProof.authoritativeRevision`, `FreshnessProof.appliedRevision`, `FreshnessProof.confirmedAt` and `FreshnessProof.expiresAt`, including matching revisions, maximum expiry and no renewal on reads, mismatches, restart, clock skew, failed refresh, accepted temporary access loss during delayed events and recovery after normal event delivery, and cache hits as defined in `specs/050-customer-api-keys/data-model.md` under `src/shared/Enterprise.Shared.UnitTests/Security/`.
- [ ] T029 [P] [US2] Add focused domain service tests for API-key SSO bypass and unchanged customer permission and membership enforcement in `src/customer/apis/Customer.Api.UnitTests/`, `src/booking/apis/Booking.Api.UnitTests/`, and each other eligible domain's API unit-test project recorded in `specs/050-customer-api-keys/plan.md`.
- [ ] T030 [P] [US2] Add a narrow real-infrastructure test for authenticated revision lookup and fail-closed refresh/recovery against the owning service in `src/customer/domain/Customer.Domain.IntegrationTests/`.

### Implementation for User Story 2

- [ ] T031 [US2] Add `Authorization` parsing for `Bearer` and `ApiKey` schemes, malformed/multiple credentials, and safe error handling to `src/shared/Enterprise.Shared/Security/Token/SecurityContextEnricherMiddleware.cs` and a dedicated verifier service under `src/shared/Enterprise.Shared/Security/`; preserve bearer behavior.
- [ ] T032 [US2] Implement `FreshnessProof.customerId`, `FreshnessProof.domainId`, `FreshnessProof.authoritativeRevision`, `FreshnessProof.appliedRevision`, `FreshnessProof.confirmedAt` and `FreshnessProof.expiresAt` with the constraints in `specs/050-customer-api-keys/data-model.md` in `src/shared/Enterprise.Shared/Security/` using the authenticated revision client; fail closed on mismatch or expired proof, including cache hits, and instrument safe success/failure/recovery logs.
- [ ] T033 [US2] Extend `src/customer/shared/Customer.Shared/Repositories/CustomerRepository.cs`, `src/customer/shared/Customer.Shared/Services/Cache/CachedCustomerService.cs` and corresponding eligible-domain customer repository/cache services to resolve validated opaque API-key identities without using the secret or verifier as a cache key.
- [ ] T034 [US2] Update SSO authorization services and registrations in `src/customer/apis/Customer.Api/`, `src/booking/apis/Booking.Api/` and every eligible domain identified in T001 so only trusted validated API-key context bypasses SSO; retain membership, permissions and normal interactive flows.
- [ ] T035 [US2] Configure `src/gateway/apis/Gateway/` to forward `Authorization` unchanged to the selected downstream API without interpreting or logging credentials; wire the internal revision client, SHA-256 verifier, request context and domain lookup services into each eligible API host under `src/customer/`, `src/booking/`, `src/location/`, `src/marketplace/`, `src/organization/`, `src/team/`, `src/core/`, `src/slack/` and `src/msteams/` as applicable from T001. Domain hosts must not require the Customer storage encryption key. Default rollout to disabled.
- [ ] T036 [US2] Exercise representative eligible host routes with valid/invalid keys, SSO and existing bearer identities using the domain test harnesses in `src/` and `specs/050-customer-api-keys/quickstart.md`; report domain inventory coverage and test failures.

**Checkpoint**: Authentication can be independently exercised with provisioned current test projections, but customer rollout remains disabled until US3 replication, revocation and cache recovery pass.

## Phase 5: User Story 3 — Manage and revoke access (P1)

**Goal**: The signed-in owner can revoke a key; all eligible domains reconcile the full key set, invalidate caches and truthfully report propagation.

**Independent test**: Revoke one of two keys, process its snapshot in every eligible domain, verify exact Redis eviction and bounded local cache, confirm the other key remains usable and global status waits for acknowledgments and the cache window.

### Tests for User Story 3

- [ ] T037 [P] [US3] Add service and GraphQL unit tests for owner-only bearer-session revoke/list, repeat revocation, audit, full-set event without revoked key and safe log/error output in `src/customer/apis/Customer.Api.UnitTests/`.
- [ ] T038 [P] [US3] Add subscriber/cache unit tests for absent versus empty snapshots, stale/equal revisions, duplicate events, exact old/new lookup keys, local TTL and retry decisions in `src/booking/processors/Booking.Processors.UnitTests/` and corresponding eligible domain processor/shared unit tests.
- [ ] T039 [P] [US3] Add targeted persistence/Kafka/Redis boundary tests for concurrent ordered revisions, crash after commit, durable eviction retry, stale cache refill, acknowledgments and restart recovery in `src/booking/domain/Booking.Domain.IntegrationTests/` and `src/customer/domain/Customer.Domain.IntegrationTests/`; assert persisted state through repositories.
- [ ] T040 [P] [US3] Add customer-profile component tests for revocation confirmation, pending/failure/completed state, other-key preservation, accessible controls and no reload in `src/web/packages/shared/` and the four `src/web/apps/` test locations.

### Implementation for User Story 3

- [ ] T041 [US3] Implement owner-only bearer-session revoke, immutable audit and revision/outbox transaction plus secret-free lifecycle logs in `src/customer/apis/Customer.Api/Services/`, `src/customer/apis/Customer.Api/GraphQL/Customer/` and `src/customer/shared/Customer.Shared/Repositories/`.
- [ ] T042 [US3] Implement local projection fields and source mappings for `ReplicatedIdentity.id`, `ReplicatedIdentity.kind`, `ReplicatedIdentity.customerId`, `ReplicatedApiKeyCredential.publicKeyId`, `ReplicatedApiKeyCredential.verifier`, `ReplicatedApiKeyCredential.expiresAt`, `CustomerCredentialProjection.customerId`, `CustomerCredentialProjection.appliedRevision`, `CustomerCredentialProjection.snapshotSchemaVersion`, and `CustomerCredentialProjection.customerDeleted` in `specs/050-customer-api-keys/data-model.md` across each eligible domain's `src/*/shared/*/Database/Entities/` and repositories. Keep `ReplicatedIdentity.kind` as a domain enum and its persisted entity property as a stable string constant, never an enum ordinal; apply the same co-located enum/constants/extensions and explicit bidirectional switch mapping, using `BookingFrequency` as the repository reference. Generate each affected EF migration and snapshot.
- [ ] T043 [US3] Implement atomic strictly-newer full-set reconciliation, preserve provider identities, collect removed IDs and enqueue `PendingCredentialInvalidation.customerId`, `PendingCredentialInvalidation.revision`, `PendingCredentialInvalidation.cacheKeys`, `PendingCredentialInvalidation.status`, and `PendingCredentialInvalidation.attemptCount` per `specs/050-customer-api-keys/data-model.md` within domain repositories and `src/booking/processors/Booking.Processors/Subscribers/CustomerSubscriber.cs` plus each eligible domain subscriber identified by T001.
- [ ] T044 [US3] Fix exact customer-ID, token-to-ID and existence cache invalidation, including removed pre-change identities, in `src/booking/shared/Booking.Shared/Services/Cache/CachedCustomerService.cs` and each eligible `src/*/shared/*/Services/Cache/CachedCustomerService.cs`; enforce absolute <=60-second local authentication entry lifetime and prevent stale-refill races.
- [ ] T045 [US3] Implement durable retryable Redis purge and domain acknowledgment publishing after completed local reconciliation in shared infrastructure under `src/shared/Enterprise.Shared/` and eligible domain processors; implement `DomainAcknowledgment.customerId`, `DomainAcknowledgment.revision`, `DomainAcknowledgment.domainId`, and `DomainAcknowledgment.invalidationCompletedAt` per `specs/050-customer-api-keys/data-model.md`.
- [ ] T046 [US3] Implement customer-owned acknowledgment tracking and `RevocationRequiredDomain.revocationRevision` and `RevocationRequiredDomain.domainId` as the immutable per-revocation eligible-domain snapshot defined in `specs/050-customer-api-keys/data-model.md`, including later-revision coverage, safe global-completion window, pending/error status and operator logging in `src/customer/processors/Customer.Processors/`, `src/customer/shared/Customer.Shared/Repositories/` and `src/customer/apis/Customer.Api/`.
- [ ] T047 [US3] Implement accessible revoke controls and immediate revoked lifecycle status with separate pending/failure/completed propagation display in `src/web/packages/shared/` and wire them into the four profile entry points under `src/web/apps/`; use targeted Relay updates or refetch, never page reload.
- [ ] T048 [US3] Implement guarded staged enablement for event-delivered snapshots in `src/customer/apis/Customer.Api/Services/WorkaroundService.cs` and domain host configuration under `src/`; legacy missing snapshots must not delete keys, no replay/republish control is provided by this feature, and enablement requires all eligible domains ready.
- [ ] T049 [US3] Document operational repair of stalled events, invalidation, acknowledgments and freshness checks without secrets in `specs/050-customer-api-keys/quickstart.md`; include logs, measurements and domain readiness verification.

**Checkpoint**: Revocation converges safely across domains, with no false global-completion claim and with freshness failure handled as specified.

## Phase 6: Polish & Cross-Cutting Concerns

- [ ] T050 Run `make generate` and `pnpm --dir src/web relay`; review generated event, GraphQL and client artifacts under `api-definitions/` and `src/web/apps/` for source alignment without hand edits.
- [ ] T051 Execute relevant unit suites, the narrow infrastructure tests, `dotnet build src/Skedular.slnx --no-restore`, and each affected app's tests described in `specs/050-customer-api-keys/quickstart.md`; record actual results and blockers in that file.
- [ ] T052 Run the cross-domain, cache outage, lifecycle and four-app acceptance scenarios in `specs/050-customer-api-keys/quickstart.md`; verify secret/verifier handling, operator logs and rollback/backfill, and record measured results.
- [ ] T053 [P] Review and update customer-facing API-key and SSO-bypass documentation in `src/web/apps/public-web/` or document why existing content remains accurate in `specs/050-customer-api-keys/quickstart.md`.
- [ ] T054 Review credential-revision check load, failure behavior and no-secret telemetry across `src/shared/Enterprise.Shared/Security/` and affected domain hosts; record tested limits and rollout risks in `specs/050-customer-api-keys/quickstart.md`.
- [ ] T055 Run `graphify update .` after implementation and inspect tracked changes under `graphify-out/`; do not modify unrelated user changes.

## Dependencies & Execution Order

- Setup T001–T003 precedes host-specific design. Foundational T004–T014 provides shared contracts, owner model, generators and revision service. T004–T006 and T010–T013 are ordered by schema/contract dependencies; T007–T009 can proceed separately where files do not overlap.
- US1 follows foundational work. Its service and GraphQL operations precede schema generation T020; frontend Relay operations T022–T025 follow backend schema generation T020 and may run in parallel after T021, followed by Relay generation T026.
- US2 can be developed against seeded credentials and projections after foundational work; T031–T032 precede host wiring and T036. It integrates with US1 for real creation.
- US3 can develop repository/subscriber and invalidation tests after the foundation; it depends on US1's credential model and creation/revision behavior, and integrates with US2 for actual authentication verification. T042 precedes T043–T046; status UI depends on the revoke/status contract.
- Run final generation after all backend and UI operations; perform full release validation only after all stories and safe staged enablement complete. A US1-only increment is a development demo, not a release of usable API credentials.

## Parallel Examples

- **US1**: After backend schema generation T020 and shared UI T021, T022 (webapp), T023 (Teams), T024 (Spaces), and T025 (Host) touch separate app trees; T026 regenerates Relay afterward. T015–T017 may be authored in parallel.
- **US2**: T027, T028, T029 and T030 target separate test areas. Domain-specific SSO adapters can be implemented concurrently only when assigned disjoint domain paths and after shared trusted-context interfaces exist.
- **US3**: T037–T040 target separate test areas. After T042, reconciliation and cache work can be split by disjoint domain paths, but acknowledgment completion must wait for each domain's durable invalidation.

## Implementation Strategy

1. Deliver setup and foundational contracts, then US1 as a guarded MVP demonstration of creation and one-time display.
2. Implement US2 and US3 as independently testable slices using seeded/provisioned data; integrate and gate activation until both are complete.
3. Backfill current versioned snapshots, verify every eligible domain and four profile entry points, then enable key authentication only after all required tests, generation, observability and rollout checks pass.
4. Preserve existing user changes, record real validation outcomes, and do not claim deployment or tests that were not performed.
