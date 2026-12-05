# Contract: Customer API Keys

This is a proposed behavior contract; concrete GraphQL names are subject to existing schema conventions and generation.

## Manage own credentials

- `myApiKeys`: valid bearer session for the signed-in customer only; returns safe ID, label/masked suffix, created time, optional expiration, status and propagation status. No secret or verifier. Return only the current customer's keys.
- `createMyApiKey(input: { label, expiresAt? })`: valid bearer session for the signed-in customer only. Validate future expiry or null; generate a key and return safe metadata and the secret exactly once. Set no-store response handling; secret must not enter normal queries, Relay records, logs or telemetry. Network response failure after commit must not cause reuse/re-disclosure: customer can revoke an unrecoverable key and create another.
- `revokeMyApiKey(input: { id })`: valid bearer session for the signed-in owner only; idempotent for an already revoked own key, deny access to other customers' keys without revealing ownership. Return safe metadata with lifecycle status `revoked` immediately after owner-domain commit, plus a separate propagation status. The profile shows `revoked` immediately; it must not label propagation complete until all required acknowledgments and the local-cache safety window complete.
- API-key-authenticated requests cannot create or revoke keys. Listing is restricted to the valid bearer session for the signed-in owner for a consistent management boundary. Errors do not disclose secrets or cross-customer existence. Existing permission checks still apply.

Mutation payloads include stable IDs and fields needed for Relay normalization; update connections or targeted refetch as necessary, without page reload. Isolate the one-time secret from normalized/persisted Relay state and response caching. Shared account settings in all four apps expose keyboard-accessible creation, list, copy-once, expiry, revocation and error states.

## Authenticate API requests

The gateway forwards `Authorization` unchanged to the selected downstream API. It does not authenticate, rewrite, log, or use credentials for routing. A request uses exactly one supported authorization scheme: `Bearer` or `ApiKey`.

`Authorization: ApiKey <public-key-id>.<secret>` over TLS; format/version/prefix to be fixed in implementation and documented for customers. Existing `Authorization: Bearer <token>` requests continue through bearer authentication. The header accepts one scheme and one credential only; reject unsupported schemes, malformed values, and multiple credentials. `ApiKey` is a Skedular-defined authorization scheme, not the standardized OAuth `Bearer` scheme. Externally return the existing generic unauthenticated behavior for unknown, invalid, expired, revoked and freshness-failed credentials; no customer/key existence detail. The Customer domain encrypts the secret at rest using its application-settings key and stores a SHA-256 verifier. Events and replicas contain only the public key ID and verifier. Each domain hashes the presented secret with SHA-256 and compares in constant time; no domain decrypts the secret or needs the Customer encryption key. Never log the authorization header, plaintext, ciphertext or verifier.

Validate verifier in constant time, expiry, current customer status, revision proof and local projected state. Resolve the trusted customer identity, mark the trusted context as API-key authentication, bypass only SSO and retain all customer permission checks. Existing bearer behavior stays unchanged. Endpoint-specific authorization continues to determine whether the customer may perform an operation.
