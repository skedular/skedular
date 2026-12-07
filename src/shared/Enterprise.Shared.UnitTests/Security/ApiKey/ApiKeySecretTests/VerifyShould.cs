using Enterprise.Shared.Security.ApiKey;

namespace Enterprise.Shared.UnitTests.Security.ApiKey.ApiKeySecretTests;

[Trait(CategoryNames.Key, CategoryNames.Unit)]
public class VerifyShould
{
    [Theory]
    [AutoFakeItEasyData]
    public void Verify_generated_secret_against_sha256_verifier(string unrelatedSecret)
    {
        var generated = ApiKeySecret.Generate();
        var verifier = ApiKeySecret.ComputeVerifier(generated.Secret);

        ApiKeySecret.Verify(generated.Secret, verifier).ShouldBeTrue();
        ApiKeySecret.Verify(unrelatedSecret, verifier).ShouldBeFalse();
    }
}
