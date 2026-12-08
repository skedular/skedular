# Validation Guide: GraphQL API Documentation

## Prerequisites

- Repository dependencies and .NET tools are restored.
- Work from the repository root.

## Generate schemas

```bash
scripts/generate-graphql.sh
```

Expected result: all domain subgraph SDL, composed gateway SDL, and test schema artifacts are regenerated successfully.

## Check documentation coverage

```bash
scripts/graphql/check_all.sh
```

Acceptance target: zero missing descriptions for Skedular-owned elements in every domain, gateway, and generated test
schema. Verified after schema generation: `scripts/graphql/check_all.sh` passed across all 20 generated schema files
with zero findings. Each failure reports its domain, schema coordinate, element kind, and SDL path. Generated framework
and Fusion exclusions are named with rationale.

## Review generated output

Inspect the affected `src/*/apis/*Api/schema.graphqls`, `api-definitions/graphql/skedular/v1/schema.graphql`, generated
domain test schemas, and `src/system/Skedular.SystemTests/schema.graphql`. Confirm source descriptions appear in
generated output and no generated schema was manually edited.

## Continuous integration

The `GraphQL schema documentation` job in `.github/workflows/skedular-cicd-pipeline.yml` installs the checker dependency
and runs `scripts/graphql/check_all.sh` as a required pipeline check.
