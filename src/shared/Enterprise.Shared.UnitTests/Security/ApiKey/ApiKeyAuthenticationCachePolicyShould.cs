using Enterprise.Shared.Security.ApiKey;

namespace Enterprise.Shared.UnitTests.Security.ApiKey;

[Trait(CategoryNames.Key, CategoryNames.Unit)]
public class ApiKeyAuthenticationCachePolicyShould
{
    [Fact]
    public void Bound_distributed_and_local_credential_caches_to_one_minute()
    {
        var options = ApiKeyAuthenticationCachePolicy.CreateEntryOptions();

        options.Expiration.ShouldBe(TimeSpan.FromSeconds(60));
        options.LocalCacheExpiration.ShouldBe(TimeSpan.FromSeconds(60));
    }
}
