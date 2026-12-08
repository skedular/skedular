#!/usr/bin/env bash
set -euo pipefail
ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/../../.." && pwd)"
output=$(python3 "$ROOT/scripts/graphql/check_documentation.py" "$ROOT/scripts/graphql/tests/undocumented.graphqls" 2>&1) && {
  echo "Expected missing descriptions to fail coverage check" >&2
  exit 1
}
printf '%s\n' "$output" | rg -q 'Viewer.id has no description'
printf '%s\n' "$output" | rg -q 'GraphQL documentation coverage failed: 3 missing descriptions.'
echo "Coverage checker fixture passed."
