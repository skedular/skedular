using Api.Shared.Clients.OpenApi.Skedular.Organization.Core.V1;
using Api.Shared.Clients.OpenApi.Skedular.Organization.Graphql.V1;
using Api.Shared.Clients.OpenApi.Skedular.Organization.Workaround.V1;
using Api.Shared.Grpc.Skedular.Organization.Billing.V1;
using Api.Shared.Grpc.Skedular.Organization.Core.V1;
using Api.Shared.Grpc.Skedular.Organization.Tags.V1;
using Api.Shared.Grpc.Skedular.Organization.Zones.V1;
using Api.Shared.Services;
using Api.Shared.Services.Configurations.Grpc;
using Aspire.Hosting.Testing;
using Enterprise.Shared;
using Enterprise.Shared.Accounting;
using Enterprise.Shared.Configurations;
using Enterprise.Shared.Database.PostgreSql;
using Enterprise.Shared.IntegrationTesting;
using Enterprise.Shared.IntegrationTesting.Aspire;
using Enterprise.Shared.Messaging.Kafka;
using Enterprise.Shared.Telemetry;
using Flurl;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Hosting.Internal;
using Organization.Shared;
using Organization.Shared.Database;
using Projects;

namespace Organization.Domain.IntegrationTests;

public class Startup
{
    public void ConfigureServices(IServiceCollection services)
    {
        var environment = new HostingEnvironment
        {
            EnvironmentName = Environments.Production,
        };

#pragma warning disable VSTHRD104
#pragma warning disable VSTHRD002
#pragma warning disable CA2012
        DomainAppHostEnvironmentVariables.SetFakeDependencies(true);
        var builder = DistributedApplicationTestingBuilder.CreateAsync<Organization_Domain_AppHost>().Result;
        var distributedApp = builder.AddDefaultServices().StartAsync(TestContext.Current.CancellationToken).Result;

        var kafkaConnectionString = distributedApp.GetConnectionStringAsync("kafka").Result;
        var organizationDbConnectionString = distributedApp.GetConnectionStringAsync("organizationdb").Result;
#pragma warning restore CA2012
#pragma warning restore VSTHRD002
#pragma warning restore VSTHRD104

        ArgumentException.ThrowIfNullOrWhiteSpace(organizationDbConnectionString);

        var organizationApiGrpcEndpoint = distributedApp.GetEndpoint("organizationapi", "Grpc").ToString();
        ArgumentException.ThrowIfNullOrWhiteSpace(organizationApiGrpcEndpoint);

        var organizationApiClient = distributedApp.CreateHttpClient("organizationapi");
        ArgumentNullException.ThrowIfNull(organizationApiClient.BaseAddress);

        var configuration = new ConfigurationBuilder().BuildConfig<Startup>(environment.EnvironmentName);
        configuration["OpenTelemetry:MeterProviderName"] = "skedular.organization-integration-tests";
        services.ConfigureOpenTelemetry(configuration, "Organization.Domain.IntegrationTests");
        var organizationConfiguration = configuration.GetSection(OrganizationConfiguration.Key).Get<OrganizationConfiguration>();
        ArgumentNullException.ThrowIfNull(organizationConfiguration);
        var organizationApiGrpcChannel = GrpcChannelFactory.Create(organizationApiGrpcEndpoint);

        services.TryAddSingleton(TimeProvider.System);
        services
            .AddSingleton(organizationConfiguration)
            .AddKeyedSingleton("organization-api-grpc-channel", organizationApiGrpcChannel)
            .AddTestingSharedIntegrationTests()
            .AddSingleton(_ => new OrganizationService.OrganizationServiceClient(organizationApiGrpcChannel))
            .AddSingleton(_ => new OrganizationBillingService.OrganizationBillingServiceClient(organizationApiGrpcChannel))
            .AddSingleton(_ => new OrganizationTagsService.OrganizationTagsServiceClient(organizationApiGrpcChannel))
            .AddSingleton(_ => new OrganizationZonesService.OrganizationZonesServiceClient(organizationApiGrpcChannel));

        services.AddKafkaWithConnectionString(configuration, kafkaConnectionString);

        services
            .WithPooledPostgreSqlDbContextFactoryWithConnectionString<OrganizationDbContext>(
                configuration,
                environment,
                organizationDbConnectionString,
                true,
                "organizationdb")
            .AddDomainSharedConfigurations(configuration)
            .AddRootLevelSharedServices()
            .AddXeroServices(configuration)
            .AddDomainSharedServices()
            .AddDomainSharedMappers()
            .AddRepositoryFactory()
            .AddPublishers()
            .AddOutboxPublishers()
            .AddSingleton<IOrganizationCoreClient>(_ => new OrganizationCoreClient(organizationApiClient))
            .AddSingleton<IOrganizationGraphqlClient>(_ => new OrganizationGraphqlClient(organizationApiClient))
            .AddSingleton<IOrganizationWorkaroundClient>(_ => new OrganizationWorkaroundClient(organizationApiClient));

        services.AddTransient<TestBearerTokenHandler>();

        services
            .AddSkedularGraphQLV1()
            .ConfigureHttpClient(
                httpClient => httpClient.BaseAddress = organizationApiClient.BaseAddress.AppendPathSegment("/api/v1/graphql").ToUri(),
                clientBuilder => clientBuilder.AddHttpMessageHandler<TestBearerTokenHandler>());

        OrganizationIntegrationTestServices.Provider = services.BuildServiceProvider();
    }
}
