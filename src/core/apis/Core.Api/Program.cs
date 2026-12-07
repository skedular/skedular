using Api.Shared.Services;
using Api.Shared.Services.Security.ApiKey;
using Core.Api.Grpc;
using Core.Shared;
using Core.Shared.Database;
using Core.Shared.Services.Cache;
using Enterprise.Shared;
using Enterprise.Shared.Cache;
using Enterprise.Shared.Database.PostgreSql;
using Enterprise.Shared.FileStorage;
using Enterprise.Shared.GraphQL;
using Enterprise.Shared.Messaging.Kafka;
using Enterprise.Shared.Security;
using Enterprise.Shared.Security.Sso;

namespace Core.Api;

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
            .AddFileStorage(configuration, CoreApiHelper.GetPublicCdnFileEndpoint(), CoreApiHelper.GetPrivateFileEndpoint())
            .AddSso()
            .AddSecurity()
            .WithPooledPostgreSqlDbContextFactory<CoreDbContext>(configuration, environment, "coredb", true)
            .AddGraphql(configuration, "core-api", requestExecutorBuilder => { requestExecutorBuilder.AddApiTypes(); })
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
            .AddGrpc();


        var app = builder
            .Build()
            .UseWebApplicationDefaults<Program>()
            .UseSecurity()
            .UseSso();

        app.MapGrpcService<CoreGrpcService>();
        app.MapGrpcService<CoreGraphqlGrpcService>();

        return app;
    }
}
