#!/usr/bin/env bash
set -euo pipefail
ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
cd "$ROOT"
schemas=()
for schema in \
  src/{booking,core,customer,location,marketplace,msteams,organization,slack,team}/apis/*Api/schema.graphqls \
  src/{booking,core,customer,location,marketplace,msteams,organization,slack,team}/domain/*IntegrationTests/schema.graphql \
  src/system/Skedular.SystemTests/schema.graphql \
  api-definitions/graphql/skedular/v1/schema.graphql; do
  [[ -f "$schema" ]] && schemas+=("$schema")
done
if [[ ${#schemas[@]} -eq 0 ]]; then
  echo "No generated GraphQL schemas were found. Run scripts/generate-graphql.sh first." >&2
  exit 2
fi
python3 scripts/graphql/check_documentation.py "${schemas[@]}"
