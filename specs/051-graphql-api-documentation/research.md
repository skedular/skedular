# Research: GraphQL API Documentation

## Decision: Author descriptions at schema source and regenerate SDL

**Rationale**: Repository guidance identifies API GraphQL source as authoritative and `scripts/generate-graphql.sh` as
the generator for subgraph, composed gateway, and test schemas. Generated SDL must not be patched directly.

**Alternatives considered**: Manually editing exported schemas was rejected because regeneration overwrites those
changes and creates drift.

## Decision: Measure coverage on exported SDL for each domain and gateway

**Rationale**: SDL is the observable contract consumed by clients; checking only source annotations cannot prove
descriptions survive schema inference and federation composition. The checker must cover types, fields, operations,
arguments, input fields, enum values, custom scalars, and authored directives.

**Alternatives considered**: Source-only annotation scanning was rejected because it cannot validate generated output or
composed schema behavior.

## Decision: Explicitly inventory generated exclusions

**Rationale**: Built-in/introspection and federation protocol elements are outside Skedular authorship, but broad
prefix-based exclusions could conceal Skedular elements. The checker will use named exclusions with reasons and test
coverage.

**Alternatives considered**: Treating every visible element as Skedular-owned was rejected because generated protocol
fields cannot be meaningfully documented at domain source; blanket prefix exclusions were rejected as unsafe.

## Decision: Roll out Customer first, then remaining domains

**Rationale**: Customer is explicitly the first complete domain in the spec and provides a pilot for validating checker
semantics before applying them across the monorepo.

**Alternatives considered**: Editing all domains before validating coverage was rejected because scope and federation
behavior could multiply rework.

## Implementation discovery: CI workflow

The repository workflow is `.github/workflows/skedular-cicd-pipeline.yml`. It currently selects affected projects and
jobs based on changed paths. Before adding coverage enforcement, update path selection so changes to `scripts/graphql/`
and GraphQL source files trigger the appropriate validation job.

## CI coverage enforcement

The `GraphQL schema documentation` job in `.github/workflows/skedular-cicd-pipeline.yml` installs the web workspace
GraphQL parser dependency and runs `scripts/graphql/check_all.sh` against the generated subgraph, gateway,
integration-test, and system-test SDL artifacts. The required pipeline status now depends on this job.
