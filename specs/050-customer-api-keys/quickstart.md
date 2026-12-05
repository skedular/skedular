# Validation Guide: Customer API Keys

These are post-implementation instructions; no implementation is implied by this plan.

## Prerequisites

- .NET and Node/pnpm versions selected by the repository, a running local Skedular stack, PostgreSQL, Kafka, Redis and configured existing identity-provider login.
- A customer able to access all four product apps and a second customer for authorization isolation. Apply generated migrations to all participating domain databases. Determine ports and startup commands from the existing domain AppHosts and `src/web/README.md`.
- Complete the eligible-domain inventory and staged snapshot backfill before enabling API-key authentication.

## Generate and build

After implementing source contract and schema changes:

```bash
make generate
pnpm --dir src/web relay
dotnet build src/Skedular.slnx --no-restore
```

The umbrella generator includes the event and GraphQL generation scripts; follow `AGENTS.md` if a narrower regeneration is used. Inspect generated diffs and failures; never modify generated schema artifacts manually. Run the owning project unit tests and targeted real-infrastructure boundary tests selected in the implementation tasks using `dotnet test <project.csproj> --no-restore`; run affected app tests using `pnpm --dir src/web --filter <app> test` and verify current scripts before use.

## End-to-end scenarios

1. Sign in interactively in each app and open the customer profile. Create one key with a future expiry and one without expiry; record the generated secret securely. Verify the secret appears only once and later list/refetch cannot reveal it.
2. Present each key using the header contract in [customer-api-keys.md](contracts/customer-api-keys.md). Verify the gateway forwards `Authorization` unchanged to each selected downstream API. Test `Bearer` and `ApiKey` as mutually exclusive schemes, including unsupported and malformed values. Verify the same customer identity and existing permissions across every inventoried eligible domain, including a customer subject to SSO. Verify existing bearer sign-in and membership checks remain intact.
3. Attempt to create/revoke a key using API-key authentication and to manage another customer's key using interactive login; both fail. Test repeated/combined headers, malformed and unknown keys, expiry boundary and disabled/deleted customer.
4. Revoke one of two keys. Inspect event and local replica through appropriate service/repository test helpers; snapshot excludes the revoked key and retains the other. Verify each subscriber's exact old/new Redis keys are purged; other key works. A cached revoked key cannot survive its existing local entry beyond one minute; global status remains pending until acknowledgments and cache bound are satisfied.
5. Pause one subscriber or the authoritative revision check. Confirm delayed propagation is visible, no false global completion is reported, and key requests fail once a successful matching proof is older than 60 seconds. Restart and catch up; verify recovery. Test stale/equal/reordered snapshots, duplicate retries, crash after commit before invalidation, and in-flight stale cache fills.
6. Inspect application logs, traces, error payloads, cache keys, event payloads and browser network/storage: no plaintext secret or verifier is logged; the customer database contains only authenticated ciphertext and verifier; events and replicas contain only the public key ID and SHA-256 verifier; no plaintext secret appears in a cache key, later response, persisted browser/Relay state or error. Verify a missing/invalid Customer application-settings encryption key prevents creation, and downstream domains can authenticate from the verifier without that encryption key. Confirm audit events and actionable failure/recovery logs use only safe identifiers.
7. Verify all four apps' accessibility, lost-secret and network-failure flows, and update customer-facing documentation.

See [data-model.md](data-model.md) and [replication-and-freshness.md](contracts/replication-and-freshness.md) for lifecycle and synchronization details.
