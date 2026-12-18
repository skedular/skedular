using Api.Shared.Clients.OpenApi.Skedular.Marketplace.Core.V1;
using Api.Shared.Clients.OpenApi.Skedular.Marketplace.Graphql.V1;
using Api.Shared.Clients.OpenApi.Skedular.Marketplace.Workaround.V1;
using Api.Shared.Grpc.Skedular.Marketplace.Core.V1;
using Api.Shared.Services;
using Aspire.Hosting.Testing;
using Enterprise.Shared;
using Enterprise.Shared.Configurations;
using Enterprise.Shared.Database.PostgreSql;
using Enterprise.Shared.IntegrationTesting;
using Enterprise.Shared.IntegrationTesting.Aspire;
using Enterprise.Shared.Messaging.Kafka;
using Enterprise.Shared.Telemetry;
using Flurl;
using Marketplace.Shared;
using Marketplace.Shared.Database;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Hosting.Internal;
using Projects;

namespace Marketplace.Domain.IntegrationTests;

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
        var builder = DistributedApplicationTestingBuilder.CreateAsync<Marketplace_Domain_AppHost>().Result;
        var distributedApp = builder.AddDefaultServices().StartAsync(TestContext.Current.CancellationToken).Result;

        var kafkaConnectionString = distributedApp.GetConnectionStringAsync("kafka").Result;
        var marketplaceDbConnectionString = distributedApp.GetConnectionStringAsync("marketplacedb").Result;
#pragma warning restore CA2012
#pragma warning restore VSTHRD002
#pragma warning restore VSTHRD104

        ArgumentException.ThrowIfNullOrWhiteSpace(marketplaceDbConnectionString);

        var marketplaceApiGrpcEndpoint = distributedApp.GetEndpoint("marketplaceapi", "Grpc").ToString();
        ArgumentException.ThrowIfNullOrWhiteSpace(marketplaceApiGrpcEndpoint);

        var marketplaceApiClient = distributedApp.CreateHttpClient("marketplaceapi");
        ArgumentNullException.ThrowIfNull(marketplaceApiClient.BaseAddress);

        var configuration = new ConfigurationBuilder().BuildConfig<Startup>(environment.EnvironmentName);
        configuration["OpenTelemetry:MeterProviderName"] = "skedular.marketplace-integration-tests";
        services.ConfigureOpenTelemetry(configuration, "Marketplace.Domain.IntegrationTests");
        var marketplaceApiGrpcChannel = GrpcChannelFactory.Create(marketplaceApiGrpcEndpoint);

        services.TryAddSingleton(TimeProvider.System);
        services
            .AddKeyedSingleton("marketplace-api-grpc-channel", marketplaceApiGrpcChannel)
            .AddTestingSharedIntegrationTests()
            .AddSingleton(_ => new MarketplaceService.MarketplaceServiceClient(marketplaceApiGrpcChannel));

        services.AddKafkaWithConnectionString(configuration, kafkaConnectionString);

        services
            .WithPooledPostgreSqlDbContextFactoryWithConnectionString<MarketplaceDbContext>(
                configuration,
                environment,
                marketplaceDbConnectionString,
                true,
                "marketplacedb")
            .AddDomainSharedConfigurations(configuration)
            .AddRootLevelSharedServices()
            .AddDomainSharedServices()
            .AddDomainSharedMappers()
            .AddRepositoryFactory()
            .AddPublishers()
            .AddOutboxPublishers()
            .AddSingleton<IMarketplaceCoreClient>(_ => new MarketplaceCoreClient(marketplaceApiClient))
            .AddSingleton<IMarketplaceGraphqlClient>(_ => new MarketplaceGraphqlClient(marketplaceApiClient))
            .AddSingleton<IMarketplaceWorkaroundClient>(_ => new MarketplaceWorkaroundClient(marketplaceApiClient));

        services.AddTransient<TestBearerTokenHandler>();

        services
            .AddSkedularGraphQLV1()
            .ConfigureHttpClient(
                httpClient => httpClient.BaseAddress = marketplaceApiClient.BaseAddress.AppendPathSegment("/api/v1/graphql").ToUri(),
                clientBuilder => clientBuilder.AddHttpMessageHandler<TestBearerTokenHandler>());
    }
}
