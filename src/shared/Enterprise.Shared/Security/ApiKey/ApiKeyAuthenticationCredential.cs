namespace Enterprise.Shared.Security.ApiKey;

public sealed record ApiKeyAuthenticationCredential(
    string CustomerId,
    string IdentityId,
    string Verifier,
    DateTimeOffset? ExpiresAt,
    bool CustomerDeleted,
    bool Revoked = false);
