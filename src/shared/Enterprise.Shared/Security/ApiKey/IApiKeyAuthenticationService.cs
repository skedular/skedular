namespace Enterprise.Shared.Security.ApiKey;

public sealed record ApiKeyAuthenticationResult(bool IsAuthenticated, string CustomerId, string IdentityId)
{
    public static ApiKeyAuthenticationResult Unauthorized { get; } = new(false, string.Empty, string.Empty);
}

public interface IApiKeyAuthenticationService
{
    Task<ApiKeyAuthenticationResult> AuthenticateAsync(string publicKeyId, string secret, CancellationToken cancellationToken);
}
