using Microsoft.Extensions.Caching.Hybrid;

namespace Enterprise.Shared.Security.ApiKey;

public static class ApiKeyAuthenticationCachePolicy
{
    public static HybridCacheEntryOptions CreateEntryOptions() => new()
    {
        Expiration = TimeSpan.FromSeconds(60),
        LocalCacheExpiration = TimeSpan.FromSeconds(60),
    };
}
