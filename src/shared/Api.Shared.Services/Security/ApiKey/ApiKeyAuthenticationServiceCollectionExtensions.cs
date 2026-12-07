using Enterprise.Shared.Security.ApiKey;
using Microsoft.Extensions.DependencyInjection;

namespace Api.Shared.Services.Security.ApiKey;

public static class ApiKeyAuthenticationServiceCollectionExtensions
{
    public static IServiceCollection AddCustomerApiKeyAuthentication<TCredentialLookup>(this IServiceCollection services)
        where TCredentialLookup : class, IApiKeyCredentialLookup
    {
        services.AddScoped<IApiKeyCredentialLookup>(serviceProvider => serviceProvider.GetRequiredService<TCredentialLookup>());
        services.AddScoped<IApiKeyAuthenticationService, CustomerApiKeyAuthenticationService>();
        return services;
    }
}
