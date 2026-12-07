using Enterprise.Shared.Context;
using Enterprise.Shared.Http;
using Enterprise.Shared.Security.ApiKey;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Enterprise.Shared.Security.Token;

public class SecurityContextEnricherMiddleware(
    RequestDelegate next,
    IEnumerable<ITokenService> tokenServices,
    ILogger<SecurityContextEnricherMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext httpContext, IContext context)
    {
        var cancellationToken = httpContext.GetCancellationToken();
        var authorizationValues = httpContext.Request.Headers.Authorization;
        var authorization = authorizationValues.Count == 1 ? authorizationValues[0] : null;
        var splitToken = authorization?.Split(' ');
        logger.LogDebug("Processing security context enrichment. HasAuthorization={HasAuthorization}", authorizationValues.Count != 0);

        if (splitToken is ["Bearer", _])
        {
            var token = splitToken[1];
            logger.LogDebug("Dispatching bearer token verification to token services. ServiceCount={ServiceCount}", tokenServices.Count());
            await Task.WhenAll(tokenServices.Select(tokenService => tokenService.VerifyTokenAsync(token, cancellationToken)));
            context.SetBearerAuthentication();
            logger.LogInformation("Completed bearer token verification across configured token services");
        }
        else if (splitToken is ["ApiKey", var credential] && ApiKeySecret.TryParse(credential, out var publicKeyId, out var secret))
        {
            var services = httpContext.RequestServices.GetServices<IApiKeyAuthenticationService>().ToArray();
            if (services.Length != 1)
            {
                logger.LogWarning("API key authentication is unavailable or ambiguously configured. ServiceCount={ServiceCount}", services.Length);
                httpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return;
            }

            var result = await services[0].AuthenticateAsync(publicKeyId, secret, cancellationToken);
            if (!result.IsAuthenticated)
            {
                logger.LogInformation("API key authentication was rejected");
                httpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return;
            }

            context.SetApiKeyAuthentication(result.CustomerId, result.IdentityId);
        }
        else if (authorizationValues.Count != 0)
        {
            logger.LogInformation("Authorization header did not contain one supported credential scheme");
            httpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return;
        }

        await next(httpContext);
    }
}
