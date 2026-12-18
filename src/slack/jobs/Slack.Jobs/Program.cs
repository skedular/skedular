using System.Reflection;
using Api.Shared.Services;
using Api.Shared.Services.UrlAlignment;
using Enterprise.Shared;
using Enterprise.Shared.Cache;
using Enterprise.Shared.Database.PostgreSql;
using Enterprise.Shared.Messaging.Kafka;
using Enterprise.Shared.Outbox.Kafka;
using Enterprise.Shared.Outbox.Temporal;
using Enterprise.Shared.Temporal;
using Slack.Shared;
using Slack.Shared.Activities;
using Slack.Shared.Database;
using Slack.Shared.Repositories;
using Slack.Shared.Workflows;
using Temporalio.Extensions.Hosting;

namespace Slack.Jobs;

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
            .WithPooledPostgreSqlDbContextFactory<SlackDbContext>(configuration, environment, "slackdb", true)
            .AddKafkaOutboxBackgroundService<SlackDbContext>()
            .AddTemporalOutboxBackgroundService<SlackDbContext>()
            .AddDomainSharedConfigurations(configuration)
            .AddRootLevelSharedServices()
            .AddDomainSharedServices()
            .AddDomainSharedMappers()
            .AddMappers()
            .AddRepositoryFactory()
            .AddPublishers()
            .AddOutboxPublishers()
            .AddJobs()
            .AddServices()
            .AddSlack(configuration, _ => { })
            .AddSharedCrossDomainClients(configuration)
            .AddTemporalWorker(
                configuration,
                typeof(Program).Assembly.GetName().Name!,
                (Attribute.GetCustomAttribute(typeof(Program).Assembly, typeof(AssemblyInformationalVersionAttribute)) as
                    AssemblyInformationalVersionAttribute)?.InformationalVersion ?? "0.0.0",
                "temporal")
            .AddWorkflow<NewSlackWorkspaceJoined>()
            .AddWorkflow<ReSyncSlackWorkspace>()
            .AddScopedActivities<EmailIntegrations>()
            .AddScopedActivities<SlackIntegrations>();

        return builder.Build().UseWebApplicationDefaults<Program>();
    }
}
