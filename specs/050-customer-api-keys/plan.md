# Implementation Plan: Customer API Keys

**Branch**: `codex/050-customer-api-keys` | **Date**: 2026-12-06 | **Spec**: [spec.md](spec.md)

**Input**: Customer-generated-once API credentials, full customer permissions, deliberate SSO bypass, full-set event replication, local removal and cache invalidation.

## Summary

Generate high-entropy customer API keys, show the secret once, and store it encrypted in the customer database using a Customer application-settings key. Persist its SHA-256 verifier and publish only the public key ID and verifier to domain replicas. Every domain hashes a presented secret and compares it to the verifier in constant time; no domain decrypts the secret or needs the Customer encryption key. Model key credentials as explicitly typed customer identities with separate credential details, not as raw identity IDs. Reuse existing customer event, domain identity reconciliation and customer resolution while extending them for versioned snapshots, reliable invalidation, and a trusted authentication-method marker. Add a customer-profile key-management surface in each of the four product apps. Keep interactive sign-in mandatory for key creation/revocation.

To meet the previously accepted fail-closed freshness rule, add an authoritative customer credential-revision check with a maximum 60-second proof lifetime per customer/domain. On mismatch, deny key authentication until local reconciliation and cache invalidation complete; on check failure, use an existing proof only until it expires. A successful revision check is not a subscriber heartbeat. Durable per-domain acknowledgments report propagation, but global completion additionally waits for the one-minute local cache bound. See [research.md](research.md) for rollout, proof and failure conditions.

## Technical Context

**Language/Version**: C# / .NET 11; TypeScript, React 19 and Next.js (use installed workspace versions).

**Primary Dependencies**: HotChocolate/Fusion GraphQL, Relay, EF Core/PostgreSQL, Kafka/protobuf/outbox, HybridCache/Redis, existing identity providers and shared request context.

**Storage**: Customer-owned credential details and immutable lifecycle audit; replicated identity/credential projections and revisions in relevant domain databases; Redis plus in-process HybridCache. No plaintext secret storage; ciphertext and its storage encryption key remain within Customer, while events and replicas contain only the public key ID and SHA-256 verifier.

**Testing**: Unit-first xUnit/AutoFakeItEasy, focused integration coverage for transactional persistence, Kafka ordering/acknowledgment and cache failure; Vitest/React Testing Library for UI; narrowly scoped cross-domain validation.

**Target Platform**: Existing .NET customer-facing API hosts and processors; four web product apps.

**Project Type**: Distributed backend and web applications.

**Performance Goals**: In-memory authentication cache absolute lifetime at most 60 seconds; freshness proofs at most 60 seconds; no guaranteed event-delivery deadline. Profile key revocation within two minutes in acceptance testing.

**Constraints**: Plaintext key secrets never appear in logs, caches, event payloads, URLs or routine query responses; ciphertext and its application-settings encryption key remain Customer-domain only; domain authentication uses the replicated SHA-256 verifier and does not require that key. Verified API keys bypass SSO only, not customer authorization. Credential management requires interactive authentication. Do not authenticate from stale or unverifiable revision proof after 60 seconds.

**Scale/Scope**: All customer-authenticating domains and four web apps; precise eligible-domain inventory is an implementation verification step, including customer, booking, location, marketplace, organization, team, core, Slack and MsTeams where their actual host accepts customer authentication. No fixed throughput target was provided.

## Constitution Check

**Pre-research: PASS, conditional on execution**

- Contract-first: change customer event protobuf, GraphQL source and any required internal gRPC source before generation; run event generator, `scripts/generate-graphql.sh`, `pnpm --dir src/web relay` and `make generate` where multiple surfaces change. Never edit generated artifacts by hand.
- Ownership: customer owns credentials, revision, audit and outbox. Domains own replicas; middleware uses service interfaces, not repositories or DbContext. Repository implementations own all database operations and atomic reconciliation.
- Tests: unit coverage for core behavior; boundary-focused tests for persistence, outbox/event ordering, cache invalidation and freshness; integration tests inspect via repositories. No duplicated broad integration suites.
- Frontend: shared reusable UI/design system and Relay normalization/refetch; no mutation reload. Review public documentation and update it or record why it remains accurate.
- Persistence: explicit local FK/navigation pairs, NRT requiredness and generated migrations. Typed identities preserve existing provider IDs; companion credential record is justified by lifecycle and secret separation (see research).
- Logging: structured lifecycle, propagation, freshness failures, retries and recovery, with safe identifiers and no secrets or verifiers. Test successful and failed logging paths.

**Post-design: PASS, conditional on the above.** The freshness/revision and durable acknowledgment infrastructure is a new shared pattern, justified because existing customer events and cache TTLs cannot prove a domain is current or globally synchronized. Failure and recovery tests are mandatory. No constitutional exception is requested.

## Project Structure

### Documentation (this feature)

```text
specs/050-customer-api-keys/
├── spec.md
├── plan.md
├── research.md
├── data-model.md
├── contracts/
│   ├── customer-api-keys.md
│   └── replication-and-freshness.md
├── quickstart.md
└── tasks.md  # generated by speckit-tasks, not this phase
```

### Source Code (repository root)

```text
api-definitions/events/skedular/             # customer snapshots and acknowledgments
api-definitions/grpc/skedular/               # authoritative revision/check service if needed
src/customer/shared/Customer.Shared/          # identity, credential, audit, repositories, outbox
src/customer/apis/Customer.Api/               # service and GraphQL management contract
src/shared/Enterprise.Shared/                # trusted auth context, verification and freshness abstractions
src/{booking,location,marketplace,organization,team,core,slack,msteams}/
  shared/ and processors/                    # assess host eligibility, replicas, subscribers, caches
src/web/apps/{webapp,webapp-teams,webapp-spaces,webapp-host}/
src/web/packages/{shared,ui}/                # reusable profile/key management UI as appropriate
```

**Structure Decision**: Adapt existing domain boundaries, gateway request forwarding, and generated contracts. Do not assume every named domain exposes a customer-authenticated endpoint: inventory host registrations, request middleware and subscribers before implementing, and include every actual eligible domain. Spaces and Host require profile entry points or shared-account routing; their current settings screens are not equivalent profile pages. Preserve the user requirement that all four apps provide access to the profile management experience.

## Complexity Tracking

No constitution violations. The synchronization proof and acknowledgment protocol add required operational complexity; neither existing cache invalidation nor event timestamps establish correctness under lag or outage.
