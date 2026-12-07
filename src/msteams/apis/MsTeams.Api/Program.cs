using Api.Shared.Services;
using Api.Shared.Services.Security.ApiKey;
using Enterprise.Shared;
using Enterprise.Shared.Cache;
using Enterprise.Shared.Database.PostgreSql;
using Enterprise.Shared.GraphQL;
using Enterprise.Shared.Messaging.Kafka;
using Enterprise.Shared.Security;
using Enterprise.Shared.Security.Sso;
using Enterprise.Shared.Temporal;
using MsTeams.Api.Grpc;
using MsTeams.Shared;
using MsTeams.Shared.Database;
using MsTeams.Shared.Services.Cache;

namespace MsTeams.Api;

public class Program
{
    public static async Task Main(string[] args) => await CreateHostBuilder(args).RunWithGraphQLCommandsAsync(args);

    public static WebApplication CreateHostBuilder(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args).AddDefaultServices<Program>();
        var services = builder.Services;
        var configuration = builder.Configuration;
        var environment = builder.Environment;
        _ = services.AddKafka(configuration, "kafka");

        services
            .AddRedis(configuration, "redis")
            .AddSso()
            .AddSecurity()
            .AddGraphql(configuration, "msteams-api", requestExecutorBuilder => { requestExecutorBuilder.AddApiTypes(); })
            .WithPooledPostgreSqlDbContextFactory<MsTeamsDbContext>(configuration, environment, "msteamsdb", true)
            .AddDomainSharedConfigurations(configuration)
            .AddRootLevelSharedServices()
            .AddDomainSharedServices()
            .AddCustomerApiKeyAuthentication<ICachedCustomerService>()
            .AddDomainSharedMappers()
            .AddMappers()
            .AddRepositoryFactory()
            .AddPublishers()
            .AddOutboxPublishers()
            .AddJobs()
            .AddServices()
            .AddGrpcServices(configuration)
            .AddTemporalClient(configuration, "temporal")
            .AddGrpc();


        var app = builder
            .Build()
            .UseWebApplicationDefaults<Program>()
            .UseSecurity()
            .UseSso();

        app.MapGrpcService<MsTeamsGrpcService>();
        app.MapGrpcService<MsTeamsGraphqlGrpcService>();

        return app;
    }
}
