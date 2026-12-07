using Api.Shared.Services.Security.ApiKey;
using Enterprise.Shared.Security.ApiKey;

namespace Api.Shared.Services.UnitTests.Security.ApiKey.CustomerApiKeyAuthenticationServiceTests;

[Trait(CategoryNames.Key, CategoryNames.Unit)]
public class AuthenticateAsyncShould
{
    [Theory]
    [AutoFakeItEasyData]
    public async Task Authenticate_matching_unexpired_secret(
        [Frozen]
        IApiKeyCredentialLookup credentialLookup,
        [Frozen]
        TimeProvider timeProvider,
        CustomerApiKeyAuthenticationService sut)
    {
        var generated = ApiKeySecret.Generate();
        var customerId = Guid.NewGuid().ToString();
        var identityId = Guid.NewGuid().ToString();
        var now = DateTimeOffset.UtcNow;
        A.CallTo(() => timeProvider.GetUtcNow()).Returns(now);
        A.CallTo(() => credentialLookup.GetApiKeyCredentialAsync(generated.PublicKeyId, A<CancellationToken>._))
            .Returns(new ApiKeyAuthenticationCredential(customerId, identityId, ApiKeySecret.ComputeVerifier(generated.Secret), now.AddMinutes(1),
                false));

        var result = await sut.AuthenticateAsync(generated.PublicKeyId, generated.Secret, CancellationToken.None);

        result.IsAuthenticated.ShouldBeTrue();
        result.CustomerId.ShouldBe(customerId);
        result.IdentityId.ShouldBe(identityId);
    }

    [Theory]
    [AutoFakeItEasyData]
    public async Task Reject_expired_secret(
        [Frozen]
        IApiKeyCredentialLookup credentialLookup,
        [Frozen]
        TimeProvider timeProvider,
        CustomerApiKeyAuthenticationService sut)
    {
        var generated = ApiKeySecret.Generate();
        var now = DateTimeOffset.UtcNow;
        A.CallTo(() => timeProvider.GetUtcNow()).Returns(now);
        A.CallTo(() => credentialLookup.GetApiKeyCredentialAsync(generated.PublicKeyId, A<CancellationToken>._))
            .Returns(new ApiKeyAuthenticationCredential(Guid.NewGuid().ToString(), Guid.NewGuid().ToString(),
                ApiKeySecret.ComputeVerifier(generated.Secret), now, false));

        var result = await sut.AuthenticateAsync(generated.PublicKeyId, generated.Secret, CancellationToken.None);

        result.IsAuthenticated.ShouldBeFalse();
    }

    [Theory]
    [AutoFakeItEasyData]
    public async Task Reject_unknown_public_key_id(
        [Frozen]
        IApiKeyCredentialLookup credentialLookup,
        CustomerApiKeyAuthenticationService sut,
        string publicKeyId,
        string secret,
        CancellationToken cancellationToken)
    {
        A.CallTo(() => credentialLookup.GetApiKeyCredentialAsync(publicKeyId, cancellationToken)).Returns(null);

        var result = await sut.AuthenticateAsync(publicKeyId, secret, cancellationToken);

        result.IsAuthenticated.ShouldBeFalse();
    }

    [Theory]
    [AutoFakeItEasyData]
    public async Task Reject_revoked_credential(
        [Frozen]
        IApiKeyCredentialLookup credentialLookup,
        CustomerApiKeyAuthenticationService sut,
        string publicKeyId,
        string secret,
        CancellationToken cancellationToken)
    {
        A.CallTo(() => credentialLookup.GetApiKeyCredentialAsync(publicKeyId, cancellationToken))
            .Returns(new ApiKeyAuthenticationCredential("customer", "identity", ApiKeySecret.ComputeVerifier(secret), null, false, true));

        var result = await sut.AuthenticateAsync(publicKeyId, secret, cancellationToken);

        result.IsAuthenticated.ShouldBeFalse();
    }

    [Theory]
    [AutoFakeItEasyData]
    public async Task Reject_key_when_customer_is_deleted(
        [Frozen]
        IApiKeyCredentialLookup credentialLookup,
        CustomerApiKeyAuthenticationService sut,
        string publicKeyId,
        string secret,
        CancellationToken cancellationToken)
    {
        A.CallTo(() => credentialLookup.GetApiKeyCredentialAsync(publicKeyId, cancellationToken))
            .Returns(new ApiKeyAuthenticationCredential("customer", "identity", ApiKeySecret.ComputeVerifier(secret), null, true));

        var result = await sut.AuthenticateAsync(publicKeyId, secret, cancellationToken);

        result.IsAuthenticated.ShouldBeFalse();
    }

    [Theory]
    [AutoFakeItEasyData]
    public async Task Reject_secret_that_does_not_match_the_stored_verifier(
        [Frozen]
        IApiKeyCredentialLookup credentialLookup,
        CustomerApiKeyAuthenticationService sut,
        string publicKeyId,
        string secret,
        string otherSecret,
        CancellationToken cancellationToken)
    {
        A.CallTo(() => credentialLookup.GetApiKeyCredentialAsync(publicKeyId, cancellationToken))
            .Returns(new ApiKeyAuthenticationCredential("customer", "identity", ApiKeySecret.ComputeVerifier(otherSecret), null, false));

        var result = await sut.AuthenticateAsync(publicKeyId, secret, cancellationToken);

        result.IsAuthenticated.ShouldBeFalse();
    }
}
