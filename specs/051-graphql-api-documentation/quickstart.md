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
<checker command to be finalized by T004>
```

Expected result: zero missing descriptions for Skedular-owned elements in every domain and gateway schema. Any finding reports its domain, schema coordinate, element kind, and SDL path. Generated exclusions are named with rationale.

## Review generated output

Inspect the affected `src/*/apis/*Api/schema.graphqls`, `api-definitions/graphql/skedular/v1/schema.graphql`, generated domain test schemas, and `src/system/Skedular.SystemTests/schema.graphql`. Confirm source descriptions appear in generated output and no generated schema was manually edited.
