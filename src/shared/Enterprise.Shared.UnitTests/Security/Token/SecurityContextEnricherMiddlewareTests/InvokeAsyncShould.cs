using Enterprise.Shared.Context;
using Enterprise.Shared.Security.ApiKey;
using Enterprise.Shared.Security.Token;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Enterprise.Shared.UnitTests.Security.Token.SecurityContextEnricherMiddlewareTests;

[Trait(CategoryNames.Key, CategoryNames.Unit)]
public class InvokeAsyncShould
{
    [Theory]
    [AutoFakeItEasyData]
    public async Task Call_next_when_no_bearer_token(IContext context, ITokenService tokenService, ILogger<SecurityContextEnricherMiddleware> logger)
    {
        var httpContext = new DefaultHttpContext();
        var nextCalled = false;
        var sut = new SecurityContextEnricherMiddleware(
            _ =>
            {
                nextCalled = true;
                return Task.CompletedTask;
            },
            [tokenService],
            logger);

        await sut.InvokeAsync(httpContext, context);

        nextCalled.ShouldBeTrue();
        A.CallTo(() => tokenService.VerifyTokenAsync(A<string>._, A<CancellationToken>._)).MustNotHaveHappened();
    }

    [Theory]
    [AutoFakeItEasyData]
    public async Task Verify_token_when_bearer_present(
        IContext context,
        ITokenService tokenService,
        IApiKeyAuthenticationService apiKeyAuthenticationService,
        string token,
        ILogger<SecurityContextEnricherMiddleware> logger)
    {
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Headers.Authorization = $"Bearer {token}";
        var nextCalled = false;

        A.CallTo(() => tokenService.VerifyTokenAsync(token, A<CancellationToken>._)).Returns(Task.CompletedTask);

        var sut = new SecurityContextEnricherMiddleware(
            _ =>
            {
                nextCalled = true;
                return Task.CompletedTask;
            },
            [tokenService],
            logger);
        httpContext.RequestServices = new ServiceCollection()
            .AddScoped(_ => apiKeyAuthenticationService)
            .BuildServiceProvider();

        await sut.InvokeAsync(httpContext, context);

        nextCalled.ShouldBeTrue();
        A.CallTo(() => tokenService.VerifyTokenAsync(token, A<CancellationToken>._)).MustHaveHappenedOnceExactly();
        A.CallTo(() => apiKeyAuthenticationService.AuthenticateAsync(A<string>._, A<string>._, A<CancellationToken>._))
            .MustNotHaveHappened();
    }

    [Theory]
    [AutoFakeItEasyData]
    public async Task Authenticate_api_key_and_set_trusted_context(
        IContext context,
        IApiKeyAuthenticationService apiKeyAuthenticationService,
        ILogger<SecurityContextEnricherMiddleware> logger)
    {
        var generated = ApiKeySecret.Generate();
        var customerId = Guid.NewGuid().ToString();
        var identityId = Guid.NewGuid().ToString();
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Headers.Authorization = $"ApiKey {generated.AuthorizationCredential}";
        var nextCalled = false;
        A.CallTo(() => apiKeyAuthenticationService.AuthenticateAsync(generated.PublicKeyId, generated.Secret, A<CancellationToken>._))
            .Returns(new ApiKeyAuthenticationResult(true, customerId, identityId));

        var sut = new SecurityContextEnricherMiddleware(
            _ =>
            {
                nextCalled = true;
                return Task.CompletedTask;
            },
            [],
            logger);
        httpContext.RequestServices = new ServiceCollection()
            .AddScoped(_ => apiKeyAuthenticationService)
            .BuildServiceProvider();

        await sut.InvokeAsync(httpContext, context);

        nextCalled.ShouldBeTrue();
        A.CallTo(() => context.SetApiKeyAuthentication(customerId, identityId)).MustHaveHappenedOnceExactly();
    }

    [Theory]
    [AutoFakeItEasyData]
    public async Task Reject_malformed_api_key_without_calling_next(
        IContext context,
        ILogger<SecurityContextEnricherMiddleware> logger)
    {
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Headers.Authorization = "ApiKey malformed";
        var nextCalled = false;
        var sut = new SecurityContextEnricherMiddleware(
            _ =>
            {
                nextCalled = true;
                return Task.CompletedTask;
            },
            [],
            logger);

        await sut.InvokeAsync(httpContext, context);

        nextCalled.ShouldBeFalse();
        httpContext.Response.StatusCode.ShouldBe(StatusCodes.Status401Unauthorized);
    }
}
