using Booking.Shared.Models;
using HotChocolate;

namespace Booking.Api.GraphQL.Booking;

[GraphQLName("MarketplaceBookingFailureChoiceDetails")]
[GraphQLDescription("Marketplace booking failure choice value and display label.")]
public class MarketplaceBookingFailureChoiceDetails
{
    [GraphQLDescription("Classification used to distinguish this marketplace booking failure choice.")]
    [GraphQLName("type")]
    public string Type { get; set; } = string.Empty;


    [GraphQLDescription("Display name shown for the marketplace booking failure choice.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;
}

[GraphQLName("MarketplaceBookingFailureDeliveryDetails")]
public class MarketplaceBookingFailureDeliveryDetails
{
    [GraphQLName("audience")]
    public MarketplaceBookingFailureChoiceDetails Audience { get; set; } = new();

    [GraphQLName("channel")]
    public MarketplaceBookingFailureChoiceDetails Channel { get; set; } = new();

    [GraphQLName("status")]
    public MarketplaceBookingFailureChoiceDetails Status { get; set; } = new();

    [GraphQLName("sentAt")]
    public DateTimeOffset? SentAt { get; set; }
}

[GraphQLName("MarketplaceBookingFailureDetails")]
[GraphQLDescription("Detailed information about marketplace booking failure.")]
public class MarketplaceBookingFailureDetails
{
    [GraphQLDescription("Stable identifier for this operation.")]
    [GraphQLName("id")]
    public string Id { get; set; } = string.Empty;


    [GraphQLDescription("Category assigned to the marketplace booking failure.")]
    [GraphQLName("category")]
    public MarketplaceBookingFailureChoiceDetails Category { get; set; } = new();


    [GraphQLDescription("Scope for the marketplace booking failure.")]
    [GraphQLName("scope")]
    public MarketplaceBookingFailureChoiceDetails Scope { get; set; } = new();


    [GraphQLDescription("Finalized at for the marketplace booking failure.")]
    [GraphQLName("finalizedAt")]
    public DateTimeOffset FinalizedAt { get; set; }


    [GraphQLDescription("Requested from for the marketplace booking failure.")]
    [GraphQLName("requestedFrom")]
    public DateTimeOffset? RequestedFrom { get; set; }


    [GraphQLDescription("Requested until for the marketplace booking failure.")]
    [GraphQLName("requestedUntil")]
    public DateTimeOffset? RequestedUntil { get; set; }


    [GraphQLDescription("Customer action for the marketplace booking failure.")]
    [GraphQLName("customerAction")]
    public MarketplaceBookingFailureChoiceDetails CustomerAction { get; set; } = new();


    [GraphQLDescription("Resolution deadline at for the marketplace booking failure.")]
    [GraphQLName("resolutionDeadlineAt")]
    public DateTimeOffset? ResolutionDeadlineAt { get; set; }


    [GraphQLDescription("Resolution decided at for the marketplace booking failure.")]
    [GraphQLName("resolutionDecidedAt")]
    public DateTimeOffset? ResolutionDecidedAt { get; set; }


    [GraphQLDescription("Resolution decision for the marketplace booking failure.")]
    [GraphQLName("resolutionDecision")]
    public string? ResolutionDecision { get; set; }


    [GraphQLDescription("Allocated refund amount for the marketplace booking failure.")]
    [GraphQLName("allocatedRefundAmount")]
    public decimal? AllocatedRefundAmount { get; set; }


    [GraphQLDescription("Resource release status for the marketplace booking failure.")]
    [GraphQLName("resourceReleaseStatus")]
    public MarketplaceBookingFailureResourceReleaseStatusDetails ResourceReleaseStatus { get; set; } = new();


    [GraphQLDescription("Accounting cleanup status for the marketplace booking failure.")]
    [GraphQLName("accountingCleanupStatus")]
    public MarketplaceBookingFailureAccountingCleanupStatusDetails AccountingCleanupStatus { get; set; } = new();
}

[GraphQLName("MarketplaceBookingFailureResourceReleaseStatusDetails")]
[GraphQLDescription("Marketplace booking failure resource release status value and display label.")]
public class MarketplaceBookingFailureResourceReleaseStatusDetails
{
    [GraphQLDescription("Classification used to distinguish this marketplace booking failure resource release status.")]
    public MarketplaceBookingFailureResourceReleaseStatus Type { get; set; }

    [GraphQLDescription("Display name shown for the marketplace booking failure resource release status.")]
    public string Name { get; set; } = string.Empty;
}

[GraphQLName("MarketplaceBookingFailureAccountingCleanupStatusDetails")]
[GraphQLDescription("Marketplace booking failure accounting cleanup status value and display label.")]
public class MarketplaceBookingFailureAccountingCleanupStatusDetails
{
    [GraphQLDescription("Classification used to distinguish this marketplace booking failure accounting cleanup status.")]
    public MarketplaceBookingFailureAccountingCleanupStatus Type { get; set; }

    [GraphQLDescription("Display name shown for the marketplace booking failure accounting cleanup status.")]
    public string Name { get; set; } = string.Empty;
}
