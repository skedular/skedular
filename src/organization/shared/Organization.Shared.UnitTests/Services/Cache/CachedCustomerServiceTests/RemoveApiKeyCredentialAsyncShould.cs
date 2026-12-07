using Microsoft.Extensions.Caching.Hybrid;
using Organization.Shared.Services.Cache;

namespace Organization.Shared.UnitTests.Services.Cache.CachedCustomerServiceTests;

[Trait(CategoryNames.Key, CategoryNames.Unit)]
public class RemoveApiKeyCredentialAsyncShould
{
    [Theory]
    [AutoFakeItEasyData]
    public async Task Evict_the_public_key_lookup_entry(
        [Frozen]
        HybridCache hybridCache,
        CachedCustomerService sut,
        string publicKeyId,
        CancellationToken cancellationToken)
    {
        await sut.RemoveApiKeyCredentialAsync(publicKeyId, cancellationToken);

        A.CallTo(() => hybridCache.RemoveAsync(
                A<string>.That.Matches(key => key.EndsWith($":customer-api-key:{publicKeyId}", StringComparison.Ordinal)),
                cancellationToken))
            .MustHaveHappenedOnceExactly();
    }
}
