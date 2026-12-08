# Tasks: GraphQL API Documentation

**Input**: Design documents from `/specs/051-graphql-api-documentation/`

**Prerequisites**: `spec.md`, `plan.md`, `research.md`, `data-model.md`, `quickstart.md`

**Tests**: No application behavior tests are requested. Coverage checker validation and generated-schema verification
are required contract checks.

## Phase 1: Setup

- [X] T001 [P] Inventory exported GraphQL elements, descriptions, and source ownership for all nine domains in
  `specs/051-graphql-api-documentation/domain-inventory.md` using current `src/*/apis/*Api/schema.graphqls` outputs.
- [X] T002 Identify the existing CI validation workflow that runs generation or contract checks and record its exact
  path in `specs/051-graphql-api-documentation/research.md`.

## Phase 2: Foundational

- [X] T003 Implement an SDL documentation coverage checker in `scripts/graphql/check_documentation.py` that parses type,
  field, operation, subscription root/field, argument, input-field, enum-value, custom-scalar, authored-directive, and
  authored-directive-argument descriptions, reporting domain, element kind, coordinate, and schema file.
- [X] T004 Add the named generated-element exclusion list with a reason per entry in
  `scripts/graphql/documentation_exclusions.json`; exclude only known framework, introspection, built-in, and
  federation-generated elements outside Skedular ownership.
- [X] T005 Add checker usage and scope rules to `api-definitions/graphql/AGENTS.md` and document exact invocation in
  `specs/051-graphql-api-documentation/quickstart.md`.
- [X] T006 Validate checker parsing and exclusions against all currently generated domain SDL and gateway SDL; add a
  representative missing-description fixture under `scripts/graphql/tests/` and assert it produces an actionable
  finding.

## Phase 3: User Story 1 - Understand any GraphQL operation (P1, MVP)

**Goal**: Complete Customer documentation first, then document all remaining domain GraphQL contracts.

**Independent Test**: Run the checker on Customer's exported schema and receive zero findings for Skedular-owned
elements, with all authored types, fields, arguments, enum values, and operations described.

- [X] T007 [US1] Add meaningful type, field, argument, input-field, enum-value, scalar, query, and mutation descriptions
  at their authoritative source locations for all elements found in `src/customer/apis/Customer.Api/schema.graphqls`,
  including sources outside `src/customer/apis/Customer.Api/GraphQL/`.
- [X] T008 [US1] Export Customer SDL with the repository schema-export command from `src/customer/apis/Customer.Api/`
  and fix checker findings until Customer has zero undocumented in-scope elements.
- [X] T009 [P] [US1] Add descriptions at authoritative source locations for all elements found in
  `src/booking/apis/Booking.Api/schema.graphqls`, including sources outside `src/booking/apis/Booking.Api/GraphQL/`.
- [X] T010 [P] [US1] Add descriptions at authoritative source locations for all elements found in
  `src/core/apis/Core.Api/schema.graphqls`, including sources outside `src/core/apis/Core.Api/GraphQL/`.
- [X] T011 [P] [US1] Add descriptions at authoritative source locations for all elements found in
  `src/location/apis/Location.Api/schema.graphqls`, including sources outside `src/location/apis/Location.Api/GraphQL/`.
- [X] T012 [P] [US1] Add descriptions at authoritative source locations for all elements found in
  `src/marketplace/apis/Marketplace.Api/schema.graphqls`, including sources outside
  `src/marketplace/apis/Marketplace.Api/GraphQL/`.
- [X] T013 [P] [US1] Add descriptions at authoritative source locations for all elements found in
  `src/msteams/apis/MsTeams.Api/schema.graphqls`, including sources outside `src/msteams/apis/MsTeams.Api/GraphQL/`.
- [X] T014 [P] [US1] Add descriptions at authoritative source locations for all elements found in
  `src/organization/apis/Organization.Api/schema.graphqls`, including sources outside
  `src/organization/apis/Organization.Api/GraphQL/`.
- [X] T015 [P] [US1] Add descriptions at authoritative source locations for all elements found in
  `src/slack/apis/Slack.Api/schema.graphqls`, including sources outside `src/slack/apis/Slack.Api/GraphQL/`.
- [X] T016 [P] [US1] Add descriptions at authoritative source locations for all elements found in
  `src/team/apis/Team.Api/schema.graphqls`, including sources outside `src/team/apis/Team.Api/GraphQL/`.
- [X] T017 [US1] Export all nine subgraph schemas and run `scripts/graphql/check_documentation.py` against each; resolve
  every finding at its authoritative source.

## Phase 4: User Story 2 - Rely on generated gateway documentation (P1)

**Goal**: Ensure all documented domain schemas retain descriptions through gateway composition and test-schema
generation.

**Independent Test**: Full generation succeeds, and the checker reports zero findings for each generated subgraph and
composed gateway SDL.

- [X] T018 [US2] Run `scripts/generate-graphql.sh` to regenerate subgraph schemas,
  `src/gateway/apis/Gateway/gateway.far`, `api-definitions/graphql/skedular/v1/schema.graphql`, and generated test
  schemas.
- [X] T019 [US2] Check every generated domain schema, `api-definitions/graphql/skedular/v1/schema.graphql`, domain
  integration-test schema, and `src/system/Skedular.SystemTests/schema.graphql` with
  `scripts/graphql/check_documentation.py`.
- [X] T020 [US2] Resolve missing or conflicting gateway descriptions in authoritative domain source and rerun
  `scripts/generate-graphql.sh` until generated coverage is zero.

## Phase 5: User Story 3 - Maintain documentation across domains (P2)

**Goal**: Make documentation coverage repeatable and prevent undocumented schema elements from passing repository
validation.

**Independent Test**: The checker validates description presence and scope, succeeding on complete schemas and failing
on an intentionally undocumented fixture with its domain and schema coordinate; reviewers assess whether descriptions
are useful and accurate.

- [X] T021 [US3] Add the checker invocation to the CI workflow identified in
  `specs/051-graphql-api-documentation/research.md`.
- [X] T022 [US3] Update `api-definitions/graphql/AGENTS.md` with the requirement to rerun coverage validation whenever
  GraphQL source or generated schemas change.

## Final Phase: Polish & Cross-Cutting Concerns

- [X] T023 Review all descriptions for consumer usefulness, accurate authorization, side effects, validation, and
  concise field semantics; update every authoritative GraphQL source contributing to generated schemas, including type
  configuration and files outside `GraphQL/` folders.
- [X] T024 Run `scripts/generate-graphql.sh` and `scripts/graphql/check_documentation.py` across every domain, gateway,
  and generated test schema; record the zero-finding result in `specs/051-graphql-api-documentation/quickstart.md`.

## Dependencies & Execution Order

- T001-T002 establish inventory and CI location.
- T003-T006 build and validate the coverage foundation before documentation work.
- T007-T008 complete Customer as the MVP.
- T009-T016 document remaining domains; these may run in parallel after conventions and checker scope are stable, with
  generation runs coordinated to avoid concurrent writes.
- T017 depends on all domain source descriptions.
- T018-T020 generate and verify composed and test schemas.
- T021-T022 wire ongoing checks after the checker is validated.
- T023-T024 are final review and acceptance.

## Parallel Opportunities

- T001 and T002 can run in parallel.
- T003 and T004 can run in parallel because they create separate checker and exclusion files.
- T009-T016 can be assigned independently to domain owners after T003-T006 establish conventions; avoid simultaneous
  schema generation.

## Implementation Strategy

Complete the coverage inventory and checker first. Document Customer and verify its exported schema as the MVP. Continue
through the other eight domains, generate all subgraphs and the gateway, then enforce the checker in CI and finish with
a full zero-finding run.
