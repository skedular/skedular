using Booking.Shared.Models;
using HotChocolate;

namespace Booking.Api.GraphQL.Booking;

[GraphQLName("MarketplaceRefundEventTypeDetails")]
[GraphQLDescription("Marketplace refund event type value and display label.")]
public class MarketplaceRefundEventTypeDetails
{
    [GraphQLDescription("Classification used to distinguish this marketplace refund event type.")]
    [GraphQLName("type")]
    public MarketplaceRefundEventType Type { get; set; }


    [GraphQLDescription("Display name shown for the marketplace refund event type.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;
}

[GraphQLName("MarketplaceRefundEventDetails")]
[GraphQLDescription("Detailed information about marketplace refund event.")]
public class MarketplaceRefundEventDetails
{
    [GraphQLDescription("Stable identifier for this operation.")]
    [GraphQLName("id")]
    public string Id { get; set; } = string.Empty;


    [GraphQLDescription("Event type for the marketplace refund event.")]
    [GraphQLName("eventType")]
    public MarketplaceRefundEventTypeDetails EventType { get; set; } = new();


    [GraphQLDescription("Occurred at for the marketplace refund event.")]
    [GraphQLName("occurredAt")]
    public DateTimeOffset OccurredAt { get; set; }


    [GraphQLDescription("Refund amount for the marketplace refund event.")]
    [GraphQLName("refundAmount")]
    public decimal? RefundAmount { get; set; }


    [GraphQLDescription("Currency displayed for the marketplace refund event price.")]
    [GraphQLName("currencyToDisplay")]
    public string CurrencyToDisplay { get; set; } = string.Empty;


    [GraphQLDescription("Reason recorded for the marketplace refund event decision.")]
    [GraphQLName("reason")]
    public string? Reason { get; set; }


    [GraphQLDescription("Accounting provider for the marketplace refund event.")]
    [GraphQLName("accountingProvider")]
    public string? AccountingProvider { get; set; }


    [GraphQLDescription("Identifiers for the related external refund record.")]
    [GraphQLName("externalRefundId")]
    public string? ExternalRefundId { get; set; }


    [GraphQLDescription("External refund number for the marketplace refund event.")]
    [GraphQLName("externalRefundNumber")]
    public string? ExternalRefundNumber { get; set; }


    [GraphQLDescription("Last error for the marketplace refund event.")]
    [GraphQLName("lastError")]
    public string? LastError { get; set; }


    [GraphQLDescription("Identifiers for the related actor customer record.")]
    [GraphQLName("actorCustomerId")]
    public string? ActorCustomerId { get; set; }


    [GraphQLDescription("Actor name for the marketplace refund event.")]
    [GraphQLName("actorName")]
    public string? ActorName { get; set; }


    [GraphQLDescription("Previous status for the marketplace refund event.")]
    public string? PreviousStatus { get; set; }

    [GraphQLDescription("New status for the marketplace refund event.")]
    public string? NewStatus { get; set; }

    [GraphQLDescription("Identifiers for the related correlation record.")]
    public string? CorrelationId { get; set; }
}
