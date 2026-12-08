using Api.Shared.Services.Models;
using Booking.Shared.Models;
using HotChocolate;

namespace Booking.Api.GraphQL.MarketplacePurchaseHistory;

[GraphQLName("MarketplacePurchaseHistoryWhereInput")]
[GraphQLDescription("Input values for marketplace purchase history where operations.")]
public sealed class MarketplacePurchaseHistoryWhereInput
{
    [GraphQLDescription("Organization custom domain used to scope the request.")]
    public string? OrganizationCustomDomain { get; set; }

    [GraphQLDescription("Source types value to set on the marketplace purchase history where request.")]
    public MarketplacePurchaseSourceType[]? SourceTypes { get; set; }

    [GraphQLDescription("Lifecycle states value to set on the marketplace purchase history where request.")]
    public MarketplacePurchaseLifecycleState[]? LifecycleStates { get; set; }

    [GraphQLDescription("Payment statuses value to set on the marketplace purchase history where request.")]
    public PaymentStatus[]? PaymentStatuses { get; set; }

    [GraphQLDescription("Identifiers for the related customer record.")]
    public string? CustomerId { get; set; }

    [GraphQLDescription("Identifiers for the related product version record.")]
    public string? ProductVersionId { get; set; }

    [GraphQLDescription("Activity from value to set on the marketplace purchase history where request.")]
    public DateTimeOffset? ActivityFrom { get; set; }

    [GraphQLDescription("Activity until value to set on the marketplace purchase history where request.")]
    public DateTimeOffset? ActivityUntil { get; set; }

    [GraphQLDescription("Booking from value to set on the marketplace purchase history where request.")]
    public DateTimeOffset? BookingFrom { get; set; }

    [GraphQLDescription("Booking until value to set on the marketplace purchase history where request.")]
    public DateTimeOffset? BookingUntil { get; set; }

    [GraphQLDescription("Whether to limit results to records belonging to the current customer.")]
    public bool? IncludeMineOnly { get; set; }
}
