using HotChocolate;

namespace Booking.Api.GraphQL.Booking;

[GraphQLName("MarketplaceExternalRefundReconciliationDetails")]
[GraphQLDescription("Detailed information about marketplace external refund reconciliation.")]
public class MarketplaceExternalRefundReconciliationDetails
{
    [GraphQLDescription("Stable identifier for this operation.")]
    [GraphQLName("id")]
    public string Id { get; set; } = string.Empty;


    [GraphQLDescription("Provider for the marketplace external refund reconciliation.")]
    [GraphQLName("provider")]
    public string Provider { get; set; } = string.Empty;


    [GraphQLDescription("Identifiers for the related external refund record.")]
    [GraphQLName("externalRefundId")]
    public string ExternalRefundId { get; set; } = string.Empty;


    [GraphQLDescription("Monetary amount associated with the marketplace external refund reconciliation.")]
    [GraphQLName("amount")]
    public decimal? Amount { get; set; }


    [GraphQLDescription("Currency used for the marketplace external refund reconciliation amount.")]
    [GraphQLName("currency")]
    public string? Currency { get; set; }


    [GraphQLDescription("Current lifecycle status of the marketplace external refund reconciliation.")]
    [GraphQLName("status")]
    public string Status { get; set; } = string.Empty;


    [GraphQLDescription("First seen at for the marketplace external refund reconciliation.")]
    [GraphQLName("firstSeenAt")]
    public DateTimeOffset FirstSeenAt { get; set; }


    [GraphQLDescription("Last seen at for the marketplace external refund reconciliation.")]
    [GraphQLName("lastSeenAt")]
    public DateTimeOffset LastSeenAt { get; set; }


    [GraphQLDescription("Resolution reason for the marketplace external refund reconciliation.")]
    [GraphQLName("resolutionReason")]
    public string? ResolutionReason { get; set; }


    [GraphQLDescription("Identifiers for the related resolution actor customer record.")]
    [GraphQLName("resolutionActorCustomerId")]
    public string? ResolutionActorCustomerId { get; set; }


    [GraphQLDescription("Identifiers for the related resolution correlation record.")]
    [GraphQLName("resolutionCorrelationId")]
    public string? ResolutionCorrelationId { get; set; }
}
