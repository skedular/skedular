using Enterprise.Shared.Encryption.Configurations;

namespace Customer.Api.Configurations;

public sealed class ApiKeyConfiguration
{
    public const string Key = "ApiKeys";
    public EncryptionKeyConfiguration EncryptionKey { get; set; } = new();
}
