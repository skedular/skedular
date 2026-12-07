using Enterprise.Shared.Security.ApiKey;

namespace Enterprise.Shared.UnitTests.Security.ApiKey.ApiKeySecretTests;

[Trait(CategoryNames.Key, CategoryNames.Unit)]
public class GenerateShould
{
    [Theory]
    [AutoFakeItEasyData]
    public void Generate_distinct_high_entropy_credentials(int credentialCount)
    {
        var credentials = Enumerable.Range(0, Math.Clamp(credentialCount, 2, 10)).Select(_ => ApiKeySecret.Generate()).ToArray();
        var first = credentials[0];

        first.PublicKeyId.ShouldStartWith("sk_");
        first.Secret.Length.ShouldBeGreaterThanOrEqualTo(40);
        credentials.Select(item => item.PublicKeyId).Distinct().Count().ShouldBe(credentials.Length);
        credentials.Select(item => item.Secret).Distinct().Count().ShouldBe(credentials.Length);
        first.AuthorizationCredential.ShouldBe($"{first.PublicKeyId}.{first.Secret}");
    }
}
