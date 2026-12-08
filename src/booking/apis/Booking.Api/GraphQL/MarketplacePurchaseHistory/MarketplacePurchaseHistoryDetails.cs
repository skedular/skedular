using Api.Shared.Services.Models;
using Booking.Api.GraphQL.Booking;
using Booking.Api.Mappers;
using Booking.Api.Services;
using Booking.Shared.Models;
using Booking.Shared.Models.Entitlements;
using HotChocolate;
using HotChocolate.Types;

namespace Booking.Api.GraphQL.MarketplacePurchaseHistory;

[GraphQLName("MarketplacePurchaseHistoryDetails")]
[GraphQLDescription("Detailed information about marketplace purchase history.")]
public sealed class MarketplacePurchaseHistoryDetails
{
    [GraphQLDescription("Stable identifier for this operation.")]
    public required string Id { get; set; }

    [GraphQLDescription("Identifiers for the related source record.")]
    public required string SourceId { get; set; }

    [GraphQLDescription("Source type for the marketplace purchase history.")]
    public required MarketplacePurchaseSourceType SourceType { get; set; }

    [GraphQLDescription("Source type name for the marketplace purchase history.")]
    public required string SourceTypeName { get; set; }

    [GraphQLDescription("Lifecycle state for the marketplace purchase history.")]
    public required MarketplacePurchaseLifecycleState LifecycleState { get; set; }

    [GraphQLDescription("Lifecycle state name for the marketplace purchase history.")]
    public required string LifecycleStateName { get; set; }

    [GraphQLDescription("Renewal state for the marketplace purchase history.")]
    public required MarketplacePurchaseRenewalState RenewalState { get; set; }

    [GraphQLDescription("Renewal state name for the marketplace purchase history.")]
    public required string RenewalStateName { get; set; }

    [GraphQLDescription("Purchased at for the marketplace purchase history.")]
    public required DateTimeOffset PurchasedAt { get; set; }

    [GraphQLDescription("Activity at for the marketplace purchase history.")]
    public required DateTimeOffset ActivityAt { get; set; }

    [GraphQLDescription("Booking from for the marketplace purchase history.")]
    public DateTimeOffset? BookingFrom { get; set; }

    [GraphQLDescription("Booking until for the marketplace purchase history.")]
    public DateTimeOffset? BookingUntil { get; set; }

    [GraphQLDescription("Payment state of the marketplace purchase history.")]
    public required PaymentStatus PaymentStatus { get; set; }

    [GraphQLDescription("Payment method used for the marketplace purchase history.")]
    public string? PaymentMethod { get; set; }

    [GraphQLDescription("Identifiers for the related product version record.")]
    public string? ProductVersionId { get; set; }

    [GraphQLDescription("Product title for the marketplace purchase history.")]
    public string? ProductTitle { get; set; }

    [GraphQLDescription("Total monetary amount for the marketplace purchase history.")]
    public decimal? TotalAmount { get; set; }

    [GraphQLDescription("Currency used for the marketplace purchase history amount.")]
    public Currency? Currency { get; set; }

    [GraphQLDescription("Identifiers for the related customer record.")]
    public string? CustomerId { get; set; }

    [GraphQLDescription("Identifiers for the related deleted by customer record.")]
    public string? DeletedByCustomerId { get; set; }

    [GraphQLDescription("Cancellation reason for the marketplace purchase history.")]
    public string? CancellationReason { get; set; }

    [GraphQLDescription("Identifiers for the related refund record.")]
    public string? RefundId { get; set; }

    [GraphQLDescription("Identifiers for the related booking record.")]
    public string? BookingId { get; set; }

    [GraphQLDescription("Entitlement status for the marketplace purchase history.")]
    public EntitlementStatus? EntitlementStatus { get; set; }

    [GraphQLDescription("Number of credits recorded for the marketplace purchase history.")]
    public int CreditQuantity { get; set; }

    [GraphQLDescription("Granted quantity for the marketplace purchase history.")]
    public int GrantedQuantity { get; set; }

    [GraphQLDescription("Available quantity for the marketplace purchase history.")]
    public int AvailableQuantity { get; set; }

    [GraphQLDescription("Is deleted for the marketplace purchase history.")]
    public required bool IsDeleted { get; set; }

    [GraphQLDescription("Returns customer for this MarketplacePurchaseHistory.")]
    public CustomerDetails? GetCustomer() => string.IsNullOrWhiteSpace(CustomerId) ? null : new CustomerDetails(CustomerId);

    [GraphQLDescription("Returns refund for this MarketplacePurchaseHistory.")]
    [UseResolverScope]
    public async Task<MarketplaceRefundDetails?> GetRefund(
        [Service]
        IMarketplaceRefundReadService marketplaceRefundReadService,
        [Service]
        IGraphQlMapper graphQlMapper,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(RefundId))
        {
            return null;
        }

        try
        {
            var refund = await marketplaceRefundReadService.GetByIdAsync(RefundId, cancellationToken);
            return refund is null ? null : graphQlMapper.MapTo(refund);
        }
        catch (UnauthorizedAccessException)
        {
            // A history row remains useful when its refund projection is no longer
            // readable. Treat the nested field as partial data instead of failing
            // the entire purchase-history page.
            return null;
        }
    }
}
