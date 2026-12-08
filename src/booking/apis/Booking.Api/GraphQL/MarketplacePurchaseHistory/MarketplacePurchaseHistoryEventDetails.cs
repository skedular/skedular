using Api.Shared.Services.Models;
using Booking.Shared.Models;
using HotChocolate;

namespace Booking.Api.GraphQL.MarketplacePurchaseHistory;

[GraphQLName("MarketplacePurchaseHistoryEventDetails")]
[GraphQLDescription("Detailed information about marketplace purchase history event.")]
public sealed class MarketplacePurchaseHistoryEventDetails
{
    [GraphQLDescription("Stable identifier for this operation.")]
    public required string Id { get; init; }

    [GraphQLDescription("Identifiers for the related source record.")]
    public required string SourceId { get; init; }

    [GraphQLDescription("Source type for the marketplace purchase history event.")]
    public required MarketplacePurchaseHistoryEligibleSourceType SourceType { get; init; }

    [GraphQLDescription("Classification used to distinguish this marketplace purchase history event.")]
    public required MarketplacePurchaseHistoryEventType Type { get; init; }

    [GraphQLDescription("Display name shown for the marketplace purchase history event.")]
    public required string Name { get; init; }

    [GraphQLDescription("Occurred at for the marketplace purchase history event.")]
    public required DateTimeOffset OccurredAt { get; init; }

    [GraphQLDescription("Recorded at for the marketplace purchase history event.")]
    public required DateTimeOffset RecordedAt { get; init; }

    [GraphQLDescription("Cancellation requested at for the marketplace purchase history event.")]
    public DateTimeOffset? CancellationRequestedAt { get; init; }

    [GraphQLDescription("Cancellation effective at for the marketplace purchase history event.")]
    public DateTimeOffset? CancellationEffectiveAt { get; init; }

    [GraphQLDescription("Previous payment status for the marketplace purchase history event.")]
    public PaymentStatus? PreviousPaymentStatus { get; init; }

    [GraphQLDescription("Payment state of the marketplace purchase history event.")]
    public PaymentStatus? PaymentStatus { get; init; }

    [GraphQLDescription("Identifiers for the related refund record.")]
    public string? RefundId { get; init; }

    [GraphQLDescription("Previous refund status for the marketplace purchase history event.")]
    public MarketplaceRefundStatus? PreviousRefundStatus { get; init; }

    [GraphQLDescription("Refund status for the marketplace purchase history event.")]
    public MarketplaceRefundStatus? RefundStatus { get; init; }

    [GraphQLDescription("Number of credits recorded for the marketplace purchase history event.")]
    public int? CreditQuantity { get; init; }

    [GraphQLDescription("Remaining credit quantity for the marketplace purchase history event.")]
    public int? RemainingCreditQuantity { get; init; }

    [GraphQLDescription("Monetary amount associated with the marketplace purchase history event.")]
    public decimal? Amount { get; init; }

    [GraphQLDescription("Currency used for the marketplace purchase history event amount.")]
    public Currency? Currency { get; init; }

    [GraphQLDescription("Reason recorded for the marketplace purchase history event decision.")]
    public string? Reason { get; init; }

    // Kept for resolver-local projections that do not have a mapper service in scope.
    // The canonical service-layer mapping is GraphQlMapper.MapTo.
    public static MarketplacePurchaseHistoryEventDetails From(MarketplacePurchaseHistoryEventModel source) => new()
    {
        Id = source.Id,
        SourceId = source.SourceId,
        SourceType = source.SourceType,
        Type = source.Type,
        Name = source.Type switch
        {
            MarketplacePurchaseHistoryEventType.PurchaseCreated => "Purchase created",
            MarketplacePurchaseHistoryEventType.SubscriptionStarted => "Subscription started",
            MarketplacePurchaseHistoryEventType.SubscriptionRenewed => "Subscription renewed",
            MarketplacePurchaseHistoryEventType.CancellationScheduled => "Cancellation scheduled",
            MarketplacePurchaseHistoryEventType.CancellationCompleted => "Cancellation completed",
            MarketplacePurchaseHistoryEventType.EntitlementCreated => "Entitlement created",
            MarketplacePurchaseHistoryEventType.EntitlementExpired => "Entitlement expired",
            MarketplacePurchaseHistoryEventType.CreditsConsumed => "Credits consumed",
            MarketplacePurchaseHistoryEventType.PaymentStateChanged => "Payment state changed",
            MarketplacePurchaseHistoryEventType.RefundStateChanged => "Refund state changed",
            _ => throw new ArgumentOutOfRangeException(nameof(source.Type)),
        },
        OccurredAt = source.OccurredAt,
        RecordedAt = source.RecordedAt,
        CancellationRequestedAt = source.CancellationRequestedAt,
        CancellationEffectiveAt = source.CancellationEffectiveAt,
        PreviousPaymentStatus = source.PreviousPaymentStatus,
        PaymentStatus = source.PaymentStatus,
        RefundId = source.RefundId,
        PreviousRefundStatus = source.PreviousRefundStatus,
        RefundStatus = source.RefundStatus,
        CreditQuantity = source.CreditQuantity,
        RemainingCreditQuantity = source.RemainingCreditQuantity,
        Amount = source.Amount,
        Currency = source.Currency,
        Reason = source.Reason,
    };
}
