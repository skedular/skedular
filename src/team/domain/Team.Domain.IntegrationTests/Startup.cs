using Api.Shared.Clients.OpenApi.Skedular.Team.Core.V1;
using Api.Shared.Clients.OpenApi.Skedular.Team.Graphql.V1;
using Api.Shared.Clients.OpenApi.Skedular.Team.Workaround.V1;
using Api.Shared.Grpc.Skedular.Team.Core.V1;
using Api.Shared.Services;
using Api.Shared.Services.Configurations.Grpc;
using Aspire.Hosting.Testing;
using Enterprise.Shared;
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
using Projects;
using Team.Shared;
using Team.Shared.Database;

namespace Team.Domain.IntegrationTests;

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
        var builder = DistributedApplicationTestingBuilder.CreateAsync<Team_Domain_AppHost>().Result;
        var distributedApp = builder.AddDefaultServices().StartAsync(TestContext.Current.CancellationToken).Result;

        var kafkaConnectionString = distributedApp.GetConnectionStringAsync("kafka").Result;
        var teamDbConnectionString = distributedApp.GetConnectionStringAsync("teamdb").Result;
#pragma warning restore CA2012
#pragma warning restore VSTHRD002
#pragma warning restore VSTHRD104

        ArgumentException.ThrowIfNullOrWhiteSpace(teamDbConnectionString);

        var teamApiGrpcEndpoint = distributedApp.GetEndpoint("teamapi", "Grpc").ToString();
        ArgumentException.ThrowIfNullOrWhiteSpace(teamApiGrpcEndpoint);

        var teamApiClient = distributedApp.CreateHttpClient("teamapi");
        ArgumentNullException.ThrowIfNull(teamApiClient.BaseAddress);

        var configuration = new ConfigurationBuilder().BuildConfig<Startup>(environment.EnvironmentName);
        configuration["OpenTelemetry:MeterProviderName"] = "skedular.team-integration-tests";
        services.ConfigureOpenTelemetry(configuration, "Team.Domain.IntegrationTests");
        var teamApiGrpcChannel = GrpcChannelFactory.Create(teamApiGrpcEndpoint);

        services.TryAddSingleton(TimeProvider.System);
        services
            .AddKeyedSingleton("team-api-grpc-channel", teamApiGrpcChannel)
            .AddTestingSharedIntegrationTests()
            .AddSingleton(_ => new TeamService.TeamServiceClient(teamApiGrpcChannel));

        var teamConfiguration = configuration.GetSection(TeamConfiguration.Key).Get<TeamConfiguration>() ?? new TeamConfiguration
        {
            ApiKey = "XXX",
        };
        services.AddSingleton(teamConfiguration);

        services.AddKafkaWithConnectionString(configuration, kafkaConnectionString);

        services
            .WithPooledPostgreSqlDbContextFactoryWithConnectionString<TeamDbContext>(
                configuration,
                environment,
                teamDbConnectionString,
                true,
                "teamdb")
            .AddDomainSharedConfigurations(configuration)
            .AddRootLevelSharedServices()
            .AddDomainSharedServices()
            .AddDomainSharedMappers()
            .AddRepositoryFactory()
            .AddPublishers()
            .AddOutboxPublishers()
            .AddSingleton<ITeamCoreClient>(_ => new TeamCoreClient(teamApiClient))
            .AddSingleton<ITeamGraphqlClient>(_ => new TeamGraphqlClient(teamApiClient))
            .AddSingleton<ITeamWorkaroundClient>(_ => new TeamWorkaroundClient(teamApiClient));

        services.AddTransient<TestBearerTokenHandler>();

        services
            .AddSkedularGraphQLV1()
            .ConfigureHttpClient(
                httpClient => httpClient.BaseAddress = teamApiClient.BaseAddress.AppendPathSegment("/api/v1/graphql").ToUri(),
                clientBuilder => clientBuilder.AddHttpMessageHandler<TestBearerTokenHandler>());
    }
}
