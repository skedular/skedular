using Enterprise.Shared.Security.ApiKey;

namespace Enterprise.Shared.UnitTests.Security.ApiKey.ApiKeySecretTests;

[Trait(CategoryNames.Key, CategoryNames.Unit)]
public class TryParseShould
{
    [Theory]
    [AutoFakeItEasyData]
    public void Parse_generated_authorization_credential(string malformedCredential)
    {
        var generated = ApiKeySecret.Generate();

        ApiKeySecret.TryParse(generated.AuthorizationCredential, out var publicKeyId, out var secret).ShouldBeTrue();
        publicKeyId.ShouldBe(generated.PublicKeyId);
        secret.ShouldBe(generated.Secret);
        ApiKeySecret.TryParse(malformedCredential + ".invalid", out _, out _).ShouldBeFalse();
    }

    [Theory]
    [InlineData("")]
    [InlineData("sk_id.secret.extra")]
    [InlineData("wrong_id.secret")]
    [InlineData("sk_!@#.not-base64!")]
    [InlineData("sk_abc.def")]
    public void Reject_malformed_credentials(string input)
    {
        ApiKeySecret.TryParse(input, out var publicKeyId, out var secret).ShouldBeFalse();
        publicKeyId.ShouldBe(string.Empty);
        secret.ShouldBe(string.Empty);
    }
}
