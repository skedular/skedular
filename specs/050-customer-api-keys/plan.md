# Implementation Plan: Customer API Keys

**Branch**: `codex/050-customer-api-keys` | **Date**: 2026-12-06 | **Spec**: [spec.md](spec.md)

**Input**: Customer-generated-once API credentials, full customer permissions, deliberate SSO bypass, full-set event
replication, local removal and cache invalidation.

## Summary

Generate high-entropy customer API keys, show the secret once, and store it encrypted in the customer database using a
Customer application-settings key. Persist its SHA-256 verifier and publish only the public key ID and verifier to
domain replicas. Every domain hashes a presented secret and compares it to the verifier in constant time; no domain
decrypts the secret or needs the Customer encryption key. Model key credentials as explicitly typed customer identities
with separate credential details, not as raw identity IDs. Reuse the existing full Customer event and identity
reconciliation flow, plus a trusted authentication-method marker. Add a customer-profile key-management surface in each
of the four product apps. Keep interactive sign-in mandatory for key creation/revocation.

Use the existing one-way Customer event and subscriber flow. Every customer publication includes the complete active
API-key set; subscribers reconcile local identity/key rows and purge Redis cache when applying the event. In-memory
authentication entries expire within 60 seconds. No revision-check service or domain acknowledgment is added; the
profile marks revocation immediately and shows no global propagation status.

## Technical Context

**Language/Version**: C# / .NET 11; TypeScript, React 19 and Next.js (use installed workspace versions).

**Primary Dependencies**: HotChocolate/Fusion GraphQL, Relay, EF Core/PostgreSQL, Kafka/protobuf/outbox,
HybridCache/Redis, existing identity providers and shared request context.

**Storage**: Customer-owned credential details; replicated identity/key credential rows in relevant domain databases;
Redis plus in-process HybridCache. No plaintext secret storage; ciphertext and its storage encryption key remain within
Customer, while events and replicas contain only identity/public key IDs, verifier and optional expiry.

**Testing**: Unit-first xUnit/AutoFakeItEasy, focused integration coverage for transactional persistence, Kafka ordering
and cache failure; Vitest/React Testing Library for UI; narrowly scoped cross-domain validation.

**Target Platform**: Existing .NET customer-facing API hosts and processors; four web product apps.

**Project Type**: Distributed backend and web applications.

**Performance Goals**: In-memory authentication cache absolute lifetime at most 60 seconds; no guaranteed event-delivery
deadline.

**Constraints**: Plaintext key secrets never appear in logs, caches, event payloads, URLs or routine query responses;
ciphertext and its application-settings encryption key remain Customer-domain only; domain authentication uses the
replicated SHA-256 verifier and does not require that key. Verified API keys bypass SSO only, not customer
authorization. Credential management requires interactive authentication.

**Scale/Scope**: All customer-authenticating domains and four web apps; precise eligible-domain inventory is an
implementation verification step, including customer, booking, location, marketplace, organization, team, core, Slack
and MsTeams where their actual host accepts customer authentication. No fixed throughput target was provided.

## Constitution Check

**Pre-research: PASS, conditional on execution**

- Contract-first: change customer event protobuf, GraphQL source and any required internal gRPC source before
  generation; run event generator, `scripts/generate-graphql.sh`, `pnpm --dir src/web relay` and `make generate` where
  multiple surfaces change. Never edit generated artifacts by hand.
- Ownership: Customer owns credentials and outbox. Domains own replicas; middleware uses service interfaces, not
  repositories or DbContext. Repository implementations own all database operations and reconciliation.
- Tests: unit coverage for core behavior; boundary-focused tests for persistence, outbox/event ordering, cache
  invalidation and subscriber reconciliation; integration tests inspect via repositories. No duplicated broad
  integration suites.
- Frontend: shared reusable UI/design system and Relay normalization/refetch; no mutation reload. Review public
  documentation and update it or record why it remains accurate.
- Persistence: explicit local FK/navigation pairs, NRT requiredness and generated migrations. Typed identities preserve
  existing provider IDs; companion credential record is justified by lifecycle and secret separation (see research).
- Logging: structured lifecycle, event processing and cache invalidation failures/recovery, with safe identifiers and no
  secrets or verifiers. Test successful and failed logging paths.

**Post-design: PASS, conditional on the above.** Existing customer events, subscriber timestamp handling and cache
invalidation provide the replication path; no new revision or acknowledgment infrastructure is required. Failure and
recovery tests remain mandatory. No constitutional exception is requested.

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
api-definitions/events/skedular/             # customer snapshots
src/customer/shared/Customer.Shared/          # identity, credential, repositories, outbox
src/customer/apis/Customer.Api/               # service and GraphQL management contract
src/shared/Enterprise.Shared/                # trusted auth context and verification abstractions
src/{booking,location,marketplace,organization,team,core,slack,msteams}/
  shared/ and processors/                    # assess host eligibility, replicas, subscribers, caches
src/web/apps/{webapp,webapp-teams,webapp-spaces,webapp-host}/
src/web/packages/{shared,ui}/                # reusable profile/key management UI as appropriate
```

**Structure Decision**: Adapt existing domain boundaries, gateway request forwarding, and generated contracts. Do not
assume every named domain exposes a customer-authenticated endpoint: inventory host registrations, request middleware
and subscribers before implementing, and include every actual eligible domain. Spaces and Host require profile entry
points or shared-account routing; their current settings screens are not equivalent profile pages. Preserve the user
requirement that all four apps provide access to the profile management experience.

### Eligibility and profile inventory

All nine domain API hosts are included in this implementation: Customer, Booking, Location, Marketplace, Organization,
Team, Core, Slack, and MsTeams. Each currently registers the shared security middleware and SSO pipeline, and each has
a local identity entity/model and `CachedCustomerService`. The eight non-Customer domains consume Customer events in a
`CustomerSubscriber`; Customer is authoritative and publishes through its outbox, so it has no self-subscriber. All
nine hosts therefore need the API-key verification path; the eight replicas need event reconciliation and cache purge.

| Domain       | API host / AppHost                                 | Customer identity/cache          | Customer event role                | Scope    |
|--------------|----------------------------------------------------|----------------------------------|------------------------------------|----------|
| Customer     | `Customer.Api` / `Customer.Domain.AppHost`         | Authoritative identity and cache | Produces full credential snapshots | Included |
| Booking      | `Booking.Api` / `Booking.Domain.AppHost`           | Local identity and cache         | `CustomerSubscriber`               | Included |
| Location     | `Location.Api` / `Location.Domain.AppHost`         | Local identity and cache         | `CustomerSubscriber`               | Included |
| Marketplace  | `Marketplace.Api` / `Marketplace.Domain.AppHost`   | Local identity and cache         | `CustomerSubscriber`               | Included |
| Organization | `Organization.Api` / `Organization.Domain.AppHost` | Local identity and cache         | `CustomerSubscriber`               | Included |
| Team         | `Team.Api` / `Team.Domain.AppHost`                 | Local identity and cache         | `CustomerSubscriber`               | Included |
| Core         | `Core.Api` / `Core.Domain.AppHost`                 | Local identity and cache         | `CustomerSubscriber`               | Included |
| Slack        | `Slack.Api` / `Slack.Domain.AppHost`               | Local identity and cache         | `CustomerSubscriber`               | Included |
| MsTeams      | `MsTeams.Api` / `MsTeams.Domain.AppHost`           | Local identity and cache         | `CustomerSubscriber`               | Included |

Personal profile entry points already exist at `/settings` in Webapp and Webapp Teams. Webapp Spaces has no personal
profile route; its settings routes are organization-owned. Webapp Host's `/settings` is Host Operations. Add a separate
customer-profile route and account-menu entry in Spaces and Host without reusing organization settings or replacing
Host Operations. Relay documents and generated artifacts remain app-local.

The enum persistence convention for both authoritative and replicated `Identity.kind` follows the existing
`BookingFrequency` model: domain enum plus co-located string constants/conversions, persisted entity property is a
string, and explicit switch mappings convert in both directions with an explicit unknown-value policy. Preserve
existing identity-provider string values during migration.

## Complexity Tracking

No constitution violations. The existing Customer event subscriber flow and bounded local cache are used for eventual
key replication and revocation.
