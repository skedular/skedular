using Enterprise.Shared.Security.ApiKey;

namespace Api.Shared.Services.Security.ApiKey;

public interface IApiKeyCredentialLookup
{
    ValueTask<ApiKeyAuthenticationCredential?> GetApiKeyCredentialAsync(string publicKeyId, CancellationToken cancellationToken);
}
