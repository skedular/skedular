using Enterprise.Shared.Context;
using Microsoft.AspNetCore.Http;

namespace Enterprise.Shared.UnitTests.Context.ContextTests;

[Trait(CategoryNames.Key, CategoryNames.Unit)]
public class SetGetAuthenticationContextShould
{
    [Theory]
    [AutoFakeItEasyData]
    public void Set_api_key_identity_without_storing_secret([Frozen] IHttpContextAccessor accessor, Shared.Context.Context sut, string customerId,
        string identityId)
    {
        A.CallTo(() => accessor.HttpContext).Returns(new DefaultHttpContext());

        sut.SetApiKeyAuthentication(customerId, identityId);

        sut.GetAuthenticationMethod().ShouldBe(RequestAuthenticationMethod.ApiKey);
        sut.GetAuthenticatedCustomerId().ShouldBe(customerId);
        sut.GetAuthenticatedIdentityId().ShouldBe(identityId);
    }

    [Theory]
    [AutoFakeItEasyData]
    public void Distinguish_bearer_authentication_from_api_key_authentication([Frozen] IHttpContextAccessor accessor, Shared.Context.Context sut)
    {
        A.CallTo(() => accessor.HttpContext).Returns(new DefaultHttpContext());

        sut.SetBearerAuthentication();

        sut.GetAuthenticationMethod().ShouldBe(RequestAuthenticationMethod.Bearer);
        sut.GetAuthenticatedCustomerId().ShouldBe(string.Empty);
        sut.GetAuthenticatedIdentityId().ShouldBe(string.Empty);
    }
}
