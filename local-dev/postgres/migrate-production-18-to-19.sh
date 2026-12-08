#!/usr/bin/env bash
set -euo pipefail

if [[ $# -ne 0 ]]; then
  echo "Usage: $0" >&2
  echo "Migrates all configured prod.* and staging.* databases plus shared infrastructure databases from PostgreSQL 18 to PostgreSQL 19, preserving names. Existing targets are never overwritten." >&2
  exit 2
fi

if [[ -z ${COMPOSE_PROJECT_NAME:-} ]]; then
  mapfile -t source_containers < <(docker ps --filter "label=com.docker.compose.service=postgres18" --format "{{.ID}}")
  if (( ${#source_containers[@]} != 1 )); then
    echo "Could not identify exactly one running postgres18 Compose container. Set COMPOSE_PROJECT_NAME to the running stack's project name and retry." >&2
    exit 1
  fi
  COMPOSE_PROJECT_NAME=$(docker inspect --format '{{ index .Config.Labels "com.docker.compose.project" }}' "${source_containers[0]}")
fi

if [[ -z $COMPOSE_PROJECT_NAME ]]; then
  echo "Compose project name is empty; set COMPOSE_PROJECT_NAME to the running stack's project name." >&2
  exit 1
fi

echo "Using Compose project: $COMPOSE_PROJECT_NAME"
docker compose -p "$COMPOSE_PROJECT_NAME" -f docker-compose-production.yml run --rm --no-deps \
  --entrypoint /bin/bash postgres19 -ceu '
    set -o pipefail
    export PGUSER="$POSTGRES_USER"
    export PGPASSWORD="$POSTGRES_PASSWORD"

    echo "Checking PostgreSQL server versions..."
    pg_isready -h postgres18 -U "$PGUSER" -d postgres
    pg_isready -h postgres19 -U "$PGUSER" -d postgres
    source_version=$(psql -h postgres18 -U "$PGUSER" -d postgres -Atc "SHOW server_version_num")
    target_version=$(psql -h postgres19 -U "$PGUSER" -d postgres -Atc "SHOW server_version_num")
    if (( source_version < 180000 || source_version >= 190000 )); then
      echo "Expected PostgreSQL 18 source, got server_version_num=$source_version" >&2
      exit 1
    fi
    if (( target_version < 190000 || target_version >= 200000 )); then
      echo "Expected PostgreSQL 19 target, got server_version_num=$target_version" >&2
      exit 1
    fi

    expected_databases=()
    for environment in prod staging; do
      for service in booking core customer location marketplace msteams organization slack team; do
        expected_databases+=("${environment}.${service}")
      done
    done
    expected_databases+=(quickwit temporal temporal_visibility)

    mapfile -t databases < <(psql -h postgres18 -U "$PGUSER" -d postgres -Atc "SELECT datname FROM pg_database WHERE datallowconn AND NOT datistemplate AND datname <> '\''postgres'\'' ORDER BY datname" | grep -Fxv "$PGUSER" || true)
    if (( ${#databases[@]} == 0 )); then
      echo "No source databases found." >&2
      exit 1
    fi

    discovered_databases=("${databases[@]}")
    for expected_database in "${expected_databases[@]}"; do
      if ! printf "%s\n" "${discovered_databases[@]}" | grep -Fxq "$expected_database"; then
        echo "Expected production/staging database is missing from PostgreSQL 18: $expected_database" >&2
        exit 1
      fi
    done

    # Drive migration from the explicit expected set, then append any other
    # source databases so every expected target is created with the same name.
    databases=("${expected_databases[@]}")
    for discovered_database in "${discovered_databases[@]}"; do
      if ! printf "%s\n" "${expected_databases[@]}" | grep -Fxq "$discovered_database"; then
        databases+=("$discovered_database")
      fi
    done

    echo "Migrating ${#databases[@]} databases, including all expected prod.*, staging.*, and shared infrastructure databases: ${databases[*]}"
    for database in "${databases[@]}"; do
      if psql -h postgres19 -U "$PGUSER" -d postgres -Atc "SELECT 1 FROM pg_database WHERE datname = '\''$database'\''" | grep -q 1; then
        echo "Target already exists; refusing to overwrite: $database" >&2
        exit 1
      fi
    done

    for database in "${databases[@]}"; do
      echo "Creating target database $database..."
      createdb -h postgres19 -U "$PGUSER" --template=template0 "$database"

      echo "Dumping $database from PostgreSQL 18 and restoring it to PostgreSQL 19..."
      pg_dump -h postgres18 -U "$PGUSER" -d "$database" --format=custom --no-owner --no-acl \
        | pg_restore -h postgres19 -U "$PGUSER" -d "$database" --no-owner --no-acl --exit-on-error

      source_count=$(psql -h postgres18 -U "$PGUSER" -d "$database" -Atc "SELECT count(*) FROM pg_tables WHERE schemaname NOT IN ('\''pg_catalog'\'', '\''information_schema'\'')")
      target_count=$(psql -h postgres19 -U "$PGUSER" -d "$database" -Atc "SELECT count(*) FROM pg_tables WHERE schemaname NOT IN ('\''pg_catalog'\'', '\''information_schema'\'')")
      printf "User tables in %s: source=%s target=%s\n" "$database" "$source_count" "$target_count"
      if [[ $source_count != "$target_count" ]]; then
        echo "User table counts differ for $database; target left in place for inspection." >&2
        exit 1
      fi
      echo "Completed $database"
    done

    echo "All discovered databases were copied. PostgreSQL 18 source databases were not modified."
  '
