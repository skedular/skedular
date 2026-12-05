# Data Model: Customer API Keys

## Customer-owned identity and credential

- **Customer.credentialRevision**: required nonnegative monotonic integer; incremented atomically with every key create/revoke and its outbox snapshot.
- **Identity.id**: required opaque stable identifier; never contains the secret or verifier.
- **Identity.kind**: required domain-model enum distinguishing provider identity and API-key identity; existing provider values remain valid. The persisted `Identity` entity column is a string containing a stable persisted constant, never an enum ordinal. Co-locate the enum, constants, and conversion/name extensions; use explicit switch-based conversions in both directions and an explicit error/fallback for unknown stored values, never reflection-based enum parsing.
- **Identity.customerId / Identity.customer**: required local customer FK and navigation.
- **ApiKeyCredential.identityId / ApiKeyCredential.identity**: required one-to-one local identity FK and navigation.
- **ApiKeyCredential.publicKeyId**: required immutable public random identifier; unique; not secret.
- **ApiKeyCredential.encryptedSecret**: required authenticated ciphertext of the generated secret, encrypted at rest with the Customer application's settings key; never exposed to APIs, events or replicas. Only the Customer domain requires this encryption key.
- **ApiKeyCredential.verifier**: required unique indexed fixed-length SHA-256 digest of the high-entropy generated secret; used for authentication by the Customer domain and replicas. Domains hash the presented secret and compare in constant time; they do not decrypt it or require the storage encryption key.
- **ApiKeyCredential.label**: required customer-visible label; maximum length 100 characters.
- **ApiKeyCredential.createdAt**: required UTC instant.
- **ApiKeyCredential.expiresAt**: optional UTC instant; if present, must be later than creation and authentication is denied at or after this instant.
- **ApiKeyCredential.revokedAt**: optional UTC instant; once set, immutable and terminal.
- **CredentialAudit.id**: required stable audit identifier.
- **CredentialAudit.customerId**: required customer identifier.
- **CredentialAudit.keyId**: required public key identifier.
- **CredentialAudit.actorCustomerId**: required authenticated owner identifier.
- **CredentialAudit.action**: required enum (`Created`, `Revoked`).
- **CredentialAudit.occurredAt**: required UTC instant.

The generated secret is returned only in the creation response; it is not returned by later management views. The customer domain stores ciphertext and a SHA-256 verifier; domain events and replicas carry only the public key ID and verifier. The Customer application's encryption key must be present and valid before creation is enabled, and is never stored in the customer database or distributed to other domains. Authentication computes SHA-256 over the presented secret and compares it to the replicated verifier in constant time; no domain decrypts the ciphertext. Audit records contain no secret, ciphertext, verifier or raw header. No API key can create or revoke another. Generate at least 256 uniformly random secret bits using a cryptographic RNG and a separate public key identifier. On collision, safely regenerate. Only non-revoked keys appear in snapshots; expired keys may remain stored but are always denied.

## Domain replicas

- **ReplicatedIdentity.kind / ReplicatedIdentity.customerId / ReplicatedIdentity.id**: preserve typed identity semantics and the local customer FK; `kind` is an enum in the domain model and a stable string constant in the persisted entity, never an enum ordinal, with the same co-located explicit bidirectional switch conversion and unknown-value policy. API-key identity IDs are opaque, not verifiers.
- **ReplicatedApiKeyCredential.publicKeyId / ReplicatedApiKeyCredential.verifier / ReplicatedApiKeyCredential.expiresAt**: required key lookup and optional absolute expiry; the verifier is SHA-256 of the secret and is sufficient for constant-time authentication without a decryption key; only current non-revoked credentials are projected.
- **CustomerCredentialProjection.customerId**: required local customer key.
- **CustomerCredentialProjection.appliedRevision**: required highest atomically applied customer revision; only greater revisions apply.
- **CustomerCredentialProjection.snapshotSchemaVersion**: required version for present credential snapshots; absent legacy snapshots are unknown, never empty.
- **CustomerCredentialProjection.customerDeleted**: required deletion state used to deny authentication.
- **PendingCredentialInvalidation.customerId / PendingCredentialInvalidation.revision**: required customer and revision for idempotent invalidation work.
- **PendingCredentialInvalidation.cacheKeys**: required list of exact affected cache keys, including removed identities.
- **PendingCredentialInvalidation.status**: required enum (`Pending`, `Succeeded`, `RetryableFailure`).
- **PendingCredentialInvalidation.attemptCount**: required nonnegative retry count.
- **DomainAcknowledgment.customerId / DomainAcknowledgment.revision / DomainAcknowledgment.domainId**: required idempotent acknowledgment identity.
- **DomainAcknowledgment.invalidationCompletedAt**: required UTC instant after replica persistence and Redis invalidation.
- **RevocationRequiredDomain.revocationRevision / RevocationRequiredDomain.domainId**: immutable required-domain snapshot captured for each revocation revision; later membership changes do not alter it.
- **FreshnessProof.customerId / FreshnessProof.domainId**: required scope.
- **FreshnessProof.authoritativeRevision / FreshnessProof.appliedRevision**: required equal revisions for a usable proof.
- **FreshnessProof.confirmedAt / FreshnessProof.expiresAt**: required UTC instants; expires no more than 60 seconds after confirmation, with conservative clock-skew handling. Never extend on reads.

A missing, mismatched or expired proof denies API-key authentication. A newer observed authoritative revision invalidates older proofs. Freshness and credential validity are checked on cache hits. Customer snapshots are distributed only by the normal customer event stream. A lagging domain waits for events; it does not fetch snapshots, initiate replay or request republishing. Temporary access loss after proof expiry is accepted until event delivery restores a current replica.

## Transitions and concurrency

1. Create: valid customer bearer session → generate → store identity/details, increment `Customer.credentialRevision`, audit and enqueue complete snapshot atomically → reveal secret once.
2. Revoke: valid owning-customer bearer session → set `ApiKeyCredential.revokedAt`, increment revision, audit, capture immutable `RevocationRequiredDomain` set and enqueue snapshot without that key atomically → each subscriber applies strictly newer revision, records `PendingCredentialInvalidation`, purges Redis and acknowledges.
3. The customer profile marks revoked immediately after the owner-domain commit and shows propagation separately. Global propagation completes only when every captured domain acknowledges and the remaining one-minute in-memory cache bound has passed.
4. Requests already authenticated before revocation takes effect in their domain may finish; subsequent authentication attempts are subject to updated state and freshness.
5. Expiry is evaluated at request time; no event is required solely to deny an expired key.

Database concurrency must serialize or conditionally compare revisions with replica mutation. Stale events and cache-fill races must not reinstate revoked credentials.
