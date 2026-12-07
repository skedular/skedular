using Booking.Shared.Services.Cache;
using Enterprise.Shared.Cache;
using Enterprise.Shared.Configurations;
using Enterprise.Shared.Security.ApiKey;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Booking.Domain.IntegrationTests.Services.Cache;

[Trait(CategoryNames.Key, CategoryNames.Integration)]
[Collection("Booking.Api")]
public class RemoveApiKeyCredentialShould(
    ICachedCustomerService cachedCustomerService,
    ApplicationConfiguration applicationConfiguration,
    IConfiguration configuration)
{
    [Theory]
    [AutoFakeItEasyData]
    public async Task Evict_the_redis_entry_for_a_fresh_cache_instance_after_customer_key_revocation(
        CancellationToken cancellationToken)
    {
        var publicKeyId = $"sk_{Guid.NewGuid():N}";
        var cacheKey = $"{applicationConfiguration.Environment}:{applicationConfiguration.Domain}:customer-api-key:{publicKeyId}";
        var cachedCredential = new ApiKeyAuthenticationCredential(
            Guid.NewGuid().ToString(),
            Guid.NewGuid().ToString(),
            Guid.NewGuid().ToString("N"),
            null,
            false);
        var missCredential = new ApiKeyAuthenticationCredential(
            Guid.NewGuid().ToString(),
            Guid.NewGuid().ToString(),
            Guid.NewGuid().ToString("N"),
            null,
            false);

        var writerServices = new ServiceCollection();
        writerServices.AddRedis(configuration, "redis");
        writerServices.AddHybridCache();
        using var writerProvider = writerServices.BuildServiceProvider();
        var writerCache = writerProvider.GetRequiredService<HybridCache>();
        var cached = await writerCache.GetOrCreateAsync(
            cacheKey,
            _ => ValueTask.FromResult(cachedCredential),
            new HybridCacheEntryOptions
            {
                Expiration = TimeSpan.FromMinutes(5),
            },
            cancellationToken: cancellationToken);
        cached.ShouldBe(cachedCredential);

        var readerServices = new ServiceCollection();
        readerServices.AddRedis(configuration, "redis");
        readerServices.AddHybridCache();
        using var readerProvider = readerServices.BuildServiceProvider();
        var readerCache = readerProvider.GetRequiredService<HybridCache>();
        var valueAfterRestart = await readerCache.GetOrCreateAsync(
            cacheKey,
            _ => ValueTask.FromResult(missCredential),
            new HybridCacheEntryOptions
            {
                Expiration = TimeSpan.FromMinutes(5),
            },
            cancellationToken: cancellationToken);
        valueAfterRestart.ShouldBe(cachedCredential);

        await cachedCustomerService.RemoveApiKeyCredentialAsync(publicKeyId, cancellationToken);

        var restartedServices = new ServiceCollection();
        restartedServices.AddRedis(configuration, "redis");
        restartedServices.AddHybridCache();
        using var restartedProvider = restartedServices.BuildServiceProvider();
        var restartedCache = restartedProvider.GetRequiredService<HybridCache>();
        var resolved = await restartedCache.GetOrCreateAsync(
            cacheKey,
            _ => ValueTask.FromResult(missCredential),
            new HybridCacheEntryOptions
            {
                Expiration = TimeSpan.FromMinutes(5),
            },
            cancellationToken: cancellationToken);

        resolved.ShouldBe(missCredential);
    }
}
