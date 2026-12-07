using Api.Shared.Services;
using Api.Shared.Services.Security.ApiKey;
using Enterprise.Shared;
using Enterprise.Shared.Cache;
using Enterprise.Shared.Context;
using Enterprise.Shared.Database.PostgreSql;
using Enterprise.Shared.GraphQL;
using Enterprise.Shared.Messaging.Kafka;
using Enterprise.Shared.Security;
using Enterprise.Shared.Security.Sso;
using Enterprise.Shared.Security.Token;
using Enterprise.Shared.Temporal;
using Team.Api.Grpc;
using Team.Api.Services;
using Team.Shared;
using Team.Shared.Database;
using Team.Shared.Services.Cache;

namespace Team.Api;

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
            .WithPooledPostgreSqlDbContextFactory<TeamDbContext>(configuration, environment, "teamdb", true)
            .AddGraphql(configuration, "team-api", requestExecutorBuilder => { requestExecutorBuilder.AddApiTypes(); })
            .AddDomainSharedConfigurations(configuration)
            .AddRootLevelSharedServices()
            .AddDomainSharedServices()
            .AddCustomerApiKeyAuthentication<ICachedCustomerService>()
            .AddDomainSharedMappers()
            .AddMappers()
            .AddRepositoryFactory()
            .AddPublishers()
            .AddOutboxPublishers()
            .AddMappers()
            .AddJobs()
            .AddServices()
            .AddGrpcServices(configuration)
            .AddSharedCrossDomainClients(configuration)
            .AddTemporalClient(configuration, "temporal")
            .AddGrpc();

        if (DomainAppHostEnvironmentVariables.IsFakeDependenciesEnabled())
        {
            services.AddSingleton<IEnumerable<ITokenService>>(sp =>
                [new FakeTokenService(sp.GetRequiredService<IContext>())]);
        }


        var app = builder
            .Build()
            .UseWebApplicationDefaults<Program>()
            .UseSecurity()
            .UseSso();

        app.MapGrpcService<TeamGrpcService>();
        app.MapGrpcService<TeamGraphqlGrpcService>();

        return app;
    }
}
