using Enterprise.Shared.Security.ApiKey;

namespace Api.Shared.Services.Security.ApiKey;

public sealed class CustomerApiKeyAuthenticationService(IApiKeyCredentialLookup credentialLookup, TimeProvider timeProvider)
    : IApiKeyAuthenticationService
{
    public async Task<ApiKeyAuthenticationResult> AuthenticateAsync(string publicKeyId, string secret, CancellationToken cancellationToken)
    {
        var credential = await credentialLookup.GetApiKeyCredentialAsync(publicKeyId, cancellationToken);
        if (credential is null || credential.CustomerDeleted || credential.Revoked ||
            (credential.ExpiresAt.HasValue && timeProvider.GetUtcNow() >= credential.ExpiresAt.Value) ||
            !ApiKeySecret.Verify(secret, credential.Verifier))
        {
            return ApiKeyAuthenticationResult.Unauthorized;
        }

        return new ApiKeyAuthenticationResult(true, credential.CustomerId, credential.IdentityId);
    }
}
