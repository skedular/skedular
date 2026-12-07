using Customer.Api.Configurations;
using Enterprise.Shared.Encryption;
using Enterprise.Shared.Encryption.Configurations;
using Microsoft.Extensions.Options;

namespace Customer.Shared.Services;

public interface IApiKeyEncryptionService
{
    string Encrypt(string secret);
}

public sealed class ApiKeyEncryptionService(IOptions<ApiKeyConfiguration> configuration, IStringEncryptionAlgorithm algorithm)
    : IApiKeyEncryptionService
{
    private readonly EncryptionKeyConfiguration _encryptionKey = configuration.Value.EncryptionKey;

    public string Encrypt(string secret) => algorithm.Encrypt(secret, _encryptionKey);
}
