using System.Text;
using Api.Shared.Services.Configurations.Grpc;
using Customer.Api.Configurations;
using Customer.Api.Mappers;
using Customer.Api.Services;
using Customer.Api.Services.Authorization;
using Customer.Shared.Services;
using Customer.Shared.Services.Cache;
using Enterprise.Shared.Security;

namespace Customer.Api;

public static class Extensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddMappers() =>
            services
                .AddSingleton<IGrpcMapper, GrpcMapper>()
                .AddSingleton<IGraphQlMapper, GraphQlMapper>();

        public IServiceCollection AddServices() =>
            services
                .AddScoped<IOrganizationAuthorizationService, OrganizationAuthorizationService>()
                .AddScoped<IOrganizationSsoAuthorizationService, OrganizationSsoAuthorizationService>()
                .AddScoped<IWorkaroundService, WorkaroundService>()
                .AddScoped<ICustomerHelper>(sp => sp.GetRequiredService<ICachedCustomerService>())
                .AddScoped<ICustomerHelperService, CustomerHelperService>()
                .AddScoped<ICustomerService, CustomerService>()
                .AddScoped<ICustomerSettingsService, CustomerSettingsService>()
                .AddScoped<ICustomerOrganizationSettingsService, CustomerOrganizationSettingsService>()
                .AddScoped<ICustomerLocationSettingsService, CustomerLocationSettingsService>()
                .AddScoped<ICustomerResourceSettingsService, CustomerResourceSettingsService>()
                .AddScoped<ICustomerFeedbackService, CustomerFeedbackService>()
                .AddScoped<ICustomerDetailsService, CustomerDetailsService>()
                .AddScoped<ILocationAuthorizationService, LocationAuthorizationService>()
                .AddScoped<ICustomerOrganizationTagSettingsService, CustomerOrganizationTagSettingsService>()
                .AddScoped<IPaymentService, PaymentService>()
                .AddScoped<IStripeCustomerService, StripeCustomerService>()
                .AddScoped<IBillingService, BillingService>()
                .AddScoped<ICustomerReadinessAccessService, CustomerReadinessAccessService>()
                .AddScoped<ICustomerApiKeyService, CustomerApiKeyService>();

        public IServiceCollection AddApiKeyConfiguration(IConfiguration configuration)
        {
            services.AddOptions<ApiKeyConfiguration>()
                .Bind(configuration.GetSection(ApiKeyConfiguration.Key))
                .Validate(
                    options => options.EncryptionKey is { } encryptionKey &&
                               !string.IsNullOrWhiteSpace(encryptionKey.Key) &&
                               !string.IsNullOrWhiteSpace(encryptionKey.Iv) &&
                               Encoding.UTF8.GetByteCount(encryptionKey.Key) == 32 &&
                               Encoding.UTF8.GetByteCount(encryptionKey.Iv) == 16,
                    "ApiKeys:EncryptionKey must contain a 32-byte key and a 16-byte IV.")
                .ValidateOnStart();

            return services.AddSingleton<IApiKeyEncryptionService, ApiKeyEncryptionService>();
        }

        public IServiceCollection AddJobs() =>
            services;

        public IServiceCollection AddGrpcServices(IConfiguration configuration)
        {
            var customerConfiguration = configuration.GetSection(CustomerConfiguration.Key).Get<CustomerConfiguration>();
            ArgumentNullException.ThrowIfNull(customerConfiguration);
            ArgumentException.ThrowIfNullOrWhiteSpace(customerConfiguration.ApiKey);

            return services
                .AddSingleton(customerConfiguration);
        }
    }
}
