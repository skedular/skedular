using System.Text;
using Enterprise.Shared.Context;
using Enterprise.Shared.Security.Sso;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Enterprise.Shared.UnitTests.Security.Sso.SsoContextEnricherMiddlewareTests;

[Trait(CategoryNames.Key, CategoryNames.Unit)]
public class InvokeAsyncShould
{
    [Theory]
    [AutoFakeItEasyData]
    public async Task Continue_without_processing_sso_for_api_key_authentication(
        IContext context,
        ISamlAssertionConsumerService samlAssertionConsumerService,
        ILogger<SsoContextEnricherMiddleware> logger)
    {
        A.CallTo(() => context.GetAuthenticationMethod()).Returns(RequestAuthenticationMethod.ApiKey);
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Headers[Constants.OrganizationSsoCookieHeader] = Convert.ToBase64String(
            Encoding.UTF8.GetBytes("[{\"name\":\"organization-sso-org-1\",\"value\":\"sso-cookie\"}]"));
        var nextCalled = false;
        var sut = new SsoContextEnricherMiddleware(
            _ =>
            {
                nextCalled = true;
                return Task.CompletedTask;
            },
            samlAssertionConsumerService,
            logger);

        await sut.InvokeAsync(httpContext, context);

        nextCalled.ShouldBeTrue();
        A.CallTo(() => samlAssertionConsumerService.RetrieveSamlResponseFromCookie(A<string>._)).MustNotHaveHappened();
    }
}
