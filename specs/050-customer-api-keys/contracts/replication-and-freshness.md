# Contract: Customer Event Replication

## Customer identity event

API keys use the existing full Customer event and identity collection. An API-key identity carries its typed `kind` and
nested key metadata (`identityId`, `publicKeyId`, SHA-256 `verifier`, optional UTC `expiresAt`). Provider identities
retain their existing fields. The event excludes labels, encrypted secrets, and plaintext secrets. Every Customer
publication includes the complete identity list and all active API-key metadata; revocation removes that identity from
the published list.

Each domain applies the Customer event through its existing `CustomerSubscriber`, timestamp ordering, identity
repository, and full identity rebuild. Missing identities are removed by the same reconciliation used for provider
identities. Subscribers purge the affected customer cache after applying the event. No revision, freshness RPC, separate
key topic, receipt acknowledgment, or propagation status is introduced. Domains wait for normal Customer event delivery.

In-process API-key authentication cache entries have an absolute, non-sliding lifetime of at most 60 seconds. Redis
customer cache is purged when the subscriber applies the update. A domain may retain access until it receives the
revocation event; this delay is accepted.

## Authentication from the local identity

The API-key resolver looks up `publicKeyId`, hashes the presented secret with SHA-256, and compares it to the local
verifier in constant time. It rejects unknown, malformed, expired, revoked, or deleted-customer credentials with the
existing generic unauthenticated behavior. It does not require the Customer encryption key. Customer events are the only
source of replicated key state.

Revocation takes effect in Customer immediately after its local transaction commits. Other domains remove the identity
when they receive the full Customer event and purge their Redis customer cache. Existing in-flight requests may finish.
The profile shows revoked immediately and does not claim global convergence.
