using System.Reflection;
using Api.Shared.Services;
using Api.Shared.Services.UrlAlignment;
using Booking.Jobs.Services;
using Booking.Shared;
using Booking.Shared.Activities;
using Booking.Shared.Database;
using Booking.Shared.Repositories;
using Booking.Shared.Workflows;
using Enterprise.Shared;
using Enterprise.Shared.Accounting;
using Enterprise.Shared.Cache;
using Enterprise.Shared.Database.PostgreSql;
using Enterprise.Shared.Messaging.Kafka;
using Enterprise.Shared.Outbox.Kafka;
using Enterprise.Shared.Outbox.Temporal;
using Enterprise.Shared.Payment;
using Enterprise.Shared.Temporal;
using Temporalio.Extensions.Hosting;

namespace Booking.Jobs;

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
            .WithPooledPostgreSqlDbContextFactory<BookingDbContext>(configuration, environment, "bookingdb", true)
            .AddKafkaOutboxBackgroundService<BookingDbContext>()
            .AddTemporalOutboxBackgroundService<BookingDbContext>()
            .AddDomainSharedConfigurations(configuration)
            .AddRootLevelSharedServices()
            .AddXeroServices(configuration)
            .AddDomainSharedServices()
            .AddDomainSharedMappers()
            .AddMappers()
            .AddRepositoryFactory()
            .AddPublishers()
            .AddOutboxPublishers()
            .AddJobs()
            .AddServices()
            .AddSharedCrossDomainClients(configuration)
            .AddInDomainClients(configuration)
            .AddStripe(configuration)
            .AddTemporalWorker(
                configuration,
                typeof(Program).Assembly.GetName().Name!,
                (Attribute.GetCustomAttribute(typeof(Program).Assembly, typeof(AssemblyInformationalVersionAttribute)) as
                    AssemblyInformationalVersionAttribute)?.InformationalVersion ?? "0.0.0",
                "temporal")
            .AddWorkflow<BookMarketplaceBookingSubscriptionResources>()
            .AddWorkflow<BookPrivateRecurringResources>()
            .AddWorkflow<GenerateInitialArrearsBookingInvoice>()
            .AddWorkflow<GenerateInitialArrearsRecurringBookingInvoice>()
            .AddWorkflow<GenerateLocationResourcesSlots>()
            .AddWorkflow<GenerateResourcesSlots>()
            .AddWorkflow<PayBookingViaBankTransfer>()
            .AddWorkflow<PayBookingViaCard>()
            .AddWorkflow<PayRecurringBookingViaBankTransfer>()
            .AddWorkflow<PayRecurringBookingViaCard>()
            .AddWorkflow<RunOrganizationArrearsBilling>()
            .AddWorkflow<RolloverSpacesBookingUsage>()
            .AddWorkflow<ExpireEntitlements>()
            .AddWorkflow<CleanupUnbookedResourceBookingSlots>()
            .AddWorkflow<MaintainAccountingInvoiceState>()
            .AddWorkflow<MaintainOrganizationArrearsInvoiceAccountingState>()
            .AddWorkflow<NotifyMarketplaceBookingFailure>()
            .AddWorkflow<NotifyMarketplaceBookingModification>()
            .AddWorkflow<ResolvePartialMarketplaceBooking>()
            .AddWorkflow<ProcessMarketplaceRefund>()
            .AddWorkflow<MarketplaceBookingCleanup>()
            .AddWorkflow<ProvisionMarketplacePaidInvoice>()
            .AddWorkflow<MarketplaceStripeSubscriptionCancellation>()
            .AddScopedActivities<BookingIntegrations>()
            .AddScopedActivities<InvoiceIntegrations>()
            .AddScopedActivities<LocationResourceSlot>()
            .AddScopedActivities<MarketplaceBookingSubscriptionIntegrations>()
            .AddScopedActivities<MarketplaceBookingFailureNotificationIntegrations>()
            .AddScopedActivities<MarketplaceBookingModificationNotificationIntegrations>()
            .AddScopedActivities<MarketplaceBookingFailureResolutionIntegrations>()
            .AddScopedActivities<MarketplaceRefundIntegrations>()
            .AddScopedActivities<MarketplaceBookingCleanupIntegrations>()
            .AddScopedActivities<MarketplacePaidInvoiceIntegrations>()
            .AddScopedActivities<MarketplaceStripeSubscriptionCancellationIntegrations>()
            .AddScopedActivities<OrganizationArrearsBillingIntegrations>()
            .AddScopedActivities<PrivateRecurringBookingIntegrations>()
            .AddScopedActivities<SpacesBookingUsageRolloverIntegrations>()
            .AddScopedActivities<EntitlementExpiryIntegrations>()
            .AddScopedActivities<ResourceBookingSlotCleanupIntegrations>()
            .AddScopedActivities<StripeIntegrations>();

        services.AddHostedService<SpacesBookingUsageRolloverWorkflowHostedService>();
        services.AddHostedService<EntitlementExpiryWorkflowHostedService>();
        services.AddHostedService<ResourceBookingSlotCleanupWorkflowHostedService>();

        return builder.Build().UseWebApplicationDefaults<Program>();
    }
}
