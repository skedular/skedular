using Api.Shared.Services;
using Api.Shared.Services.UrlAlignment;
using Core.Shared;
using Core.Shared.Database;
using Core.Shared.Repositories;
using Enterprise.Shared;
using Enterprise.Shared.Cache;
using Enterprise.Shared.Database.PostgreSql;
using Enterprise.Shared.FileStorage;
using Enterprise.Shared.Messaging.Kafka;
using Enterprise.Shared.Outbox.Kafka;
using Enterprise.Shared.Outbox.Temporal;

namespace Core.Jobs;

public class Program
{
    public static async Task Main(string[] args) => await CreateHostBuilder(args).RunAsync();

    public static WebApplication CreateHostBuilder(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args).AddDefaultServices<Program>();
        var services = builder.Services;
        var configuration = builder.Configuration;
        var environment = builder.Environment;
        _ = services.AddKafka(configuration, "kafka");

        services.AddSingleton<UrlAlignmentRepository>();
        services.AddHostedService<UrlAlignmentBackgroundService<UrlAlignmentRepository>>();

        services
            .AddRedis(configuration, "redis")
            .AddFileStorage(configuration, CoreApiHelper.GetPublicCdnFileEndpoint(), CoreApiHelper.GetPrivateFileEndpoint())
            .WithPooledPostgreSqlDbContextFactory<CoreDbContext>(configuration, environment, "coredb", true)
            .AddKafkaOutboxBackgroundService<CoreDbContext>()
            .AddTemporalOutboxBackgroundService<CoreDbContext>()
            .AddDomainSharedConfigurations(configuration)
            .AddRootLevelSharedServices()
            .AddDomainSharedServices()
            .AddDomainSharedMappers()
            .AddMappers()
            .AddRepositoryFactory()
            .AddPublishers()
            .AddOutboxPublishers()
            .AddJobs()
            .AddServices();

        return builder.Build().UseWebApplicationDefaults<Program>();
    }
}
