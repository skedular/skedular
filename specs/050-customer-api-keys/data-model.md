# Data Model: Customer API Keys

## Customer-owned identity and credential

- **Identity.id**: required opaque stable identifier; never contains a secret or verifier.
- **Identity.kind**: required domain-model enum distinguishing provider identity and API-key identity. Persist its
  stable string constant, never its enum ordinal. Co-locate enum/constants/conversions, use explicit bidirectional
  switches, and reject unknown persisted values.
- **Identity.customerId / Identity.customer**: the existing required customer FK and navigation; preserve the current
  one-to-many relationship.
- **ApiKeyCredential.identityId / ApiKeyCredential.identity**: required one-to-one local FK/navigation linking key-only
  metadata to its typed identity.
- **ApiKeyCredential.publicKeyId**: required immutable random public identifier; unique and not secret.
- **ApiKeyCredential.encryptedSecret**: required authenticated ciphertext stored only in Customer, encrypted with the
  Customer application's settings key. It is never returned or published.
- **ApiKeyCredential.verifier**: fixed-length SHA-256 digest of the high-entropy generated secret; unique and used for
  constant-time authentication checks in every domain.
- **ApiKeyCredential.label**: customer-visible label, maximum 100 characters.
- **ApiKeyCredential.createdAt**: required UTC instant.
- **ApiKeyCredential.expiresAt**: optional UTC instant later than creation; requests are denied at or after expiry.
- **ApiKeyCredential.revokedAt**: optional terminal UTC revocation instant.

The existing Customer event carries the complete identity list. An API-key identity includes its typed kind and nested
key metadata: identity ID, public key ID, verifier, and optional expiry. It excludes label, ciphertext, and plaintext.
Every Customer publication includes all current identities and active key metadata. Each domain stores the public key
ID, verifier, and expiry in a local key-credential table linked to its existing customer identity table.

Generate at least 256 uniformly random secret bits with a cryptographic RNG and a separate public ID. Store the secret
only as authenticated ciphertext plus its SHA-256 verifier in Customer. Verify presented secrets by hashing and
constant-time comparison; downstream domains do not decrypt and do not receive the Customer encryption key. Never put
secrets or verifiers in logs, customer views, cache keys or error responses. Creation returns the secret once; later
list views return safe metadata only. No audit table is included.

## Domain replication and cache behavior

- **ReplicatedIdentity.id / kind / customerId / customer**: existing local customer identity record, extended with the
  typed kind and the existing customer FK/navigation.
- **ReplicatedApiKeyCredential.identityId / identity**: required one-to-one local FK/navigation to the replicated
  identity.
- **ReplicatedApiKeyCredential.publicKeyId / verifier / expiresAt**: local key lookup and verification data. Only keys
  in a present active-key snapshot are stored.
- Existing customer-event subscribers reconcile the complete identity state using the current repository and timestamp
  conventions. The identity rebuild removes revoked API keys that are absent from the received full record. Domains do
  not acknowledge receipt or report global propagation status.
- Each subscriber purges its affected Redis customer cache entries when applying an event that removes key identities.
  In-memory authentication entries have a non-sliding lifetime of at most 60 seconds. A lagging domain waits for the
  normal Customer event stream; no direct snapshot fetch/replay/republish mechanism is added.
- Expiry is checked at request time. A request already authorized before its domain processes revocation may finish;
  subsequent requests use the latest locally received state and cache bound.

## Transitions

1. Create: signed-in owner bearer session → generate secret → persist typed identity and encrypted credential → enqueue
   full customer event in the same unit of work → return the secret once.
2. Revoke: signed-in owner bearer session → set `revokedAt` → enqueue full customer event without the key in the same
   unit of work → show revoked immediately in Customer; downstream domains converge when they consume the event.
3. Requests authenticated by API key cannot create or revoke keys. Existing customer permissions apply after customer
   identification.
