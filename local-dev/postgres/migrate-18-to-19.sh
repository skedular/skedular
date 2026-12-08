#!/usr/bin/env bash
set -euo pipefail

if [[ $# -ne 0 ]]; then
  echo "Usage: $0" >&2
  echo "Migrates all configured application databases and every additional connectable, non-template database except the default postgres database from local Postgres 18 to Postgres 19, preserving database names." >&2
  exit 2
fi

docker compose -f docker-compose.yml run --rm --no-deps \
  -e PGUSER=8b974997c3c54b10a556f089377505d7 \
  -e PGPASSWORD=123456 \
  --entrypoint /bin/bash postgres19 -ceu '
    set -o pipefail

    echo "Checking PostgreSQL server versions..."
    pg_isready -h postgres -U "$PGUSER" -d postgres
    pg_isready -h postgres19 -U "$PGUSER" -d postgres
    source_version=$(psql -h postgres -U "$PGUSER" -d postgres -Atc "SHOW server_version_num")
    target_version=$(psql -h postgres19 -U "$PGUSER" -d postgres -Atc "SHOW server_version_num")
    if (( source_version < 180000 || source_version >= 190000 )); then
      echo "Expected PostgreSQL 18 source, got server_version_num=$source_version" >&2
      exit 1
    fi
    if (( target_version < 190000 || target_version >= 200000 )); then
      echo "Expected PostgreSQL 19 target, got server_version_num=$target_version" >&2
      exit 1
    fi

    expected_databases=(
      local.booking
      local.core
      local.customer
      local.location
      local.marketplace
      local.msteams
      local.organization
      local.slack
      local.team
      quickwit
      temporal
      temporal_visibility
    )
    mapfile -t databases < <(psql -h postgres -U "$PGUSER" -d postgres -Atc "SELECT datname FROM pg_database WHERE datallowconn AND NOT datistemplate AND datname NOT IN ('\''postgres'\'', '\''8b974997c3c54b10a556f089377505d7'\'') ORDER BY datname")
    if (( ${#databases[@]} == 0 )); then
      echo "No source databases found." >&2
      exit 1
    fi

    for expected_database in "${expected_databases[@]}"; do
      if ! printf "%s\n" "${databases[@]}" | grep -Fxq "$expected_database"; then
        echo "Expected local application database is missing from PostgreSQL 18: $expected_database" >&2
        exit 1
      fi
    done

    echo "Migrating ${#databases[@]} PostgreSQL 18 databases, including all configured local application databases: ${databases[*]}"
    for source_database in "${databases[@]}"; do
      target_database="$source_database"
      if psql -h postgres19 -U "$PGUSER" -d postgres -Atc "SELECT 1 FROM pg_database WHERE datname = '\''$target_database'\''" | grep -q 1; then
        echo "Target already exists; refusing to overwrite any database: $target_database" >&2
        exit 1
      fi
    done

    for source_database in "${databases[@]}"; do
      target_database="$source_database"
      echo "Creating target database $target_database..."
      createdb -h postgres19 -U "$PGUSER" --template=template0 "$target_database"

      echo "Dumping $source_database and restoring into $target_database..."
      pg_dump -h postgres -U "$PGUSER" -d "$source_database" --format=custom --no-owner --no-acl \
        | pg_restore -h postgres19 -U "$PGUSER" -d "$target_database" --no-owner --no-acl --exit-on-error

      source_count=$(psql -h postgres -U "$PGUSER" -d "$source_database" -Atc "SELECT count(*) FROM pg_tables WHERE schemaname NOT IN ('\''pg_catalog'\'', '\''information_schema'\'')")
      target_count=$(psql -h postgres19 -U "$PGUSER" -d "$target_database" -Atc "SELECT count(*) FROM pg_tables WHERE schemaname NOT IN ('\''pg_catalog'\'', '\''information_schema'\'')")
      printf "User tables: source=%s target=%s\n" "$source_count" "$target_count"
      if [[ $source_count != "$target_count" ]]; then
        echo "User table counts differ for $source_database; target left in place for inspection." >&2
        exit 1
      fi
      echo "Completed $source_database -> $target_database"
    done

    echo "All discovered databases were copied. Source databases were not modified."
  '
