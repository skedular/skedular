using HotChocolate;

namespace Booking.Api.GraphQL.Booking;

[GraphQLName("MarketplaceRefundPreviewDetails")]
[GraphQLDescription("Detailed information about marketplace refund preview.")]
public class MarketplaceRefundPreviewDetails
{
    [GraphQLDescription("Local entity type for the marketplace refund preview.")]
    [GraphQLName("localEntityType")]
    public string LocalEntityType { get; set; } = string.Empty;


    [GraphQLDescription("Identifiers for the related local entity record.")]
    [GraphQLName("localEntityId")]
    public string LocalEntityId { get; set; } = string.Empty;


    [GraphQLDescription("Requested at for the marketplace refund preview.")]
    [GraphQLName("requestedAt")]
    public DateTimeOffset RequestedAt { get; set; }


    [GraphQLDescription("Reference time for the marketplace refund preview.")]
    [GraphQLName("referenceTime")]
    public DateTimeOffset ReferenceTime { get; set; }


    [GraphQLDescription("Is refundable for the marketplace refund preview.")]
    [GraphQLName("isRefundable")]
    public bool IsRefundable { get; set; }


    [GraphQLDescription("Refund percentage for the marketplace refund preview.")]
    [GraphQLName("refundPercentage")]
    public int RefundPercentage { get; set; }


    [GraphQLDescription("Applied rule minutes before for the marketplace refund preview.")]
    [GraphQLName("appliedRuleMinutesBefore")]
    public int? AppliedRuleMinutesBefore { get; set; }


    [GraphQLDescription("Base amount for the marketplace refund preview.")]
    [GraphQLName("baseAmount")]
    public decimal? BaseAmount { get; set; }


    [GraphQLDescription("Refund amount for the marketplace refund preview.")]
    [GraphQLName("refundAmount")]
    public decimal? RefundAmount { get; set; }


    [GraphQLDescription("Currency used for the marketplace refund preview amount.")]
    [GraphQLName("currency")]
    public CurrencyDetails? Currency { get; set; }


    [GraphQLDescription("Currency displayed for the marketplace refund preview price.")]
    [GraphQLName("currencyToDisplay")]
    public string CurrencyToDisplay { get; set; } = string.Empty;
}
