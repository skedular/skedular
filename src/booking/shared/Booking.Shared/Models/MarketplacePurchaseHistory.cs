using Api.Shared.Services.Models;
using Booking.Shared.Models.Entitlements;
using Enterprise.Shared.Pagination;
using HotChocolate;

namespace Booking.Shared.Models;

public static class MarketplacePurchaseHistorySourceTypeConstants
{
    public const string MarketplaceBooking = "MarketplaceBooking";
    public const string MarketplaceBookingSubscription = "MarketplaceBookingSubscription";
    public const string EntitlementPurchase = "EntitlementPurchase";
}

public static class MarketplacePurchaseHistoryEventTypeConstants
{
    public const string PurchaseCreated = "PURCHASE_CREATED";
    public const string SubscriptionStarted = "SUBSCRIPTION_STARTED";
    public const string SubscriptionRenewed = "SUBSCRIPTION_RENEWED";
    public const string CancellationScheduled = "CANCELLATION_SCHEDULED";
    public const string CancellationCompleted = "CANCELLATION_COMPLETED";
    public const string EntitlementCreated = "ENTITLEMENT_CREATED";
    public const string EntitlementExpired = "ENTITLEMENT_EXPIRED";
    public const string CreditsConsumed = "CREDITS_CONSUMED";
    public const string PaymentStateChanged = "PAYMENT_STATE_CHANGED";
    public const string RefundStateChanged = "REFUND_STATE_CHANGED";
}

[GraphQLDescription("Values that describe marketplace purchase history in the Booking API.")]
public enum MarketplacePurchaseHistoryEventType
{
    [GraphQLDescription("Represents the purchase created event in the aggregate history.")]
    PurchaseCreated,

    [GraphQLDescription("Represents the subscription started event in the aggregate history.")]
    SubscriptionStarted,

    [GraphQLDescription("Represents the subscription renewed event in the aggregate history.")]
    SubscriptionRenewed,

    [GraphQLDescription("Represents the cancellation scheduled event in the aggregate history.")]
    CancellationScheduled,

    [GraphQLDescription("Represents the cancellation completed event in the aggregate history.")]
    CancellationCompleted,

    [GraphQLDescription("Represents the entitlement created event in the aggregate history.")]
    EntitlementCreated,

    [GraphQLDescription("Represents the entitlement expired event in the aggregate history.")]
    EntitlementExpired,

    [GraphQLDescription("Represents the credits consumed event in the aggregate history.")]
    CreditsConsumed,

    [GraphQLDescription("Represents the payment state changed event in the aggregate history.")]
    PaymentStateChanged,

    [GraphQLDescription("Represents the refund state changed event in the aggregate history.")]
    RefundStateChanged,
}

[GraphQLDescription("Values that describe marketplace purchase history eligible in the Booking API.")]
public enum MarketplacePurchaseHistoryEligibleSourceType
{
    [GraphQLDescription("Identifies subscription as the item's origin.")]
    Subscription,

    [GraphQLDescription("Entitlement.")]
    Entitlement,
}

public static class MarketplacePurchaseHistoryEventMappings
{
    public static MarketplacePurchaseHistoryEventType ToEventType(this string value) => value switch
    {
        MarketplacePurchaseHistoryEventTypeConstants.PurchaseCreated => MarketplacePurchaseHistoryEventType.PurchaseCreated,
        MarketplacePurchaseHistoryEventTypeConstants.SubscriptionStarted => MarketplacePurchaseHistoryEventType.SubscriptionStarted,
        MarketplacePurchaseHistoryEventTypeConstants.SubscriptionRenewed => MarketplacePurchaseHistoryEventType.SubscriptionRenewed,
        MarketplacePurchaseHistoryEventTypeConstants.CancellationScheduled => MarketplacePurchaseHistoryEventType.CancellationScheduled,
        MarketplacePurchaseHistoryEventTypeConstants.CancellationCompleted => MarketplacePurchaseHistoryEventType.CancellationCompleted,
        MarketplacePurchaseHistoryEventTypeConstants.EntitlementCreated => MarketplacePurchaseHistoryEventType.EntitlementCreated,
        MarketplacePurchaseHistoryEventTypeConstants.EntitlementExpired => MarketplacePurchaseHistoryEventType.EntitlementExpired,
        MarketplacePurchaseHistoryEventTypeConstants.CreditsConsumed => MarketplacePurchaseHistoryEventType.CreditsConsumed,
        MarketplacePurchaseHistoryEventTypeConstants.PaymentStateChanged => MarketplacePurchaseHistoryEventType.PaymentStateChanged,
        MarketplacePurchaseHistoryEventTypeConstants.RefundStateChanged => MarketplacePurchaseHistoryEventType.RefundStateChanged,
        _ => throw new ArgumentOutOfRangeException(nameof(value), value, "Unknown marketplace purchase history event type."),
    };

    public static MarketplacePurchaseHistoryEligibleSourceType ToEligibleSourceType(this string value) => value switch
    {
        MarketplacePurchaseHistorySourceTypeConstants.MarketplaceBookingSubscription => MarketplacePurchaseHistoryEligibleSourceType.Subscription,
        MarketplacePurchaseHistorySourceTypeConstants.EntitlementPurchase => MarketplacePurchaseHistoryEligibleSourceType.Entitlement,
        _ => throw new ArgumentOutOfRangeException(nameof(value), value, "Marketplace purchase history source is not eligible for event history."),
    };
}

public sealed record MarketplacePurchaseHistoryEventModel(
    string Id,
    string SourceId,
    MarketplacePurchaseHistoryEligibleSourceType SourceType,
    MarketplacePurchaseHistoryEventType Type,
    DateTimeOffset OccurredAt,
    DateTimeOffset RecordedAt,
    PaymentStatus? PreviousPaymentStatus,
    PaymentStatus? PaymentStatus,
    MarketplaceRefundStatus? PreviousRefundStatus,
    MarketplaceRefundStatus? RefundStatus,
    string? RefundId,
    int? CreditQuantity,
    int? RemainingCreditQuantity,
    decimal? Amount,
    Currency? Currency,
    DateTimeOffset? CancellationRequestedAt,
    DateTimeOffset? CancellationEffectiveAt,
    DateTimeOffset? RenewalAt,
    string? Reason,
    MarketplaceBookingSubscriptionStatus? SubscriptionStatus = null,
    EntitlementStatus? EntitlementStatus = null,
    bool? AutoRenew = null,
    bool? CancelAtPeriodEnd = null,
    bool? IsDeleted = null,
    string? CorrelationId = null);

public sealed record MarketplacePurchaseHistoryCurrentState(
    DateTimeOffset? PurchasedAt,
    DateTimeOffset? ActivityAt,
    PaymentStatus? PaymentStatus,
    MarketplaceRefundStatus? RefundStatus,
    string? RefundId,
    int? CreditQuantity,
    int? RemainingCreditQuantity,
    DateTimeOffset? CancellationRequestedAt,
    DateTimeOffset? CancellationEffectiveAt,
    DateTimeOffset? RenewalAt,
    MarketplaceBookingSubscriptionStatus? SubscriptionStatus,
    EntitlementStatus? EntitlementStatus,
    bool? AutoRenew,
    bool? CancelAtPeriodEnd,
    bool? IsDeleted);

public static class MarketplacePurchaseHistoryReducer
{
    public static MarketplacePurchaseHistoryCurrentState Reduce(
        IEnumerable<MarketplacePurchaseHistoryEventModel> events)
    {
        ArgumentNullException.ThrowIfNull(events);
        var ordered = events.OrderBy(item => item.OccurredAt).ThenBy(item => item.RecordedAt).ThenBy(item => item.Id).ToList();
        DateTimeOffset? purchasedAt = null;
        DateTimeOffset? activityAt = null;
        PaymentStatus? paymentStatus = null;
        MarketplaceRefundStatus? refundStatus = null;
        string? refundId = null;
        int? creditQuantity = null;
        int? remainingCreditQuantity = null;
        DateTimeOffset? cancellationRequestedAt = null;
        DateTimeOffset? cancellationEffectiveAt = null;
        DateTimeOffset? renewalAt = null;
        MarketplaceBookingSubscriptionStatus? subscriptionStatus = null;
        EntitlementStatus? entitlementStatus = null;
        bool? autoRenew = null;
        bool? cancelAtPeriodEnd = null;
        bool? isDeleted = null;

        foreach (var item in ordered)
        {
            activityAt = item.OccurredAt;
            if (item.Type == MarketplacePurchaseHistoryEventType.PurchaseCreated)
            {
                purchasedAt ??= item.OccurredAt;
            }

            if (item.PaymentStatus is not null)
            {
                paymentStatus = item.PaymentStatus;
            }

            if (item.RefundStatus is not null)
            {
                refundStatus = item.RefundStatus;
                refundId = item.RefundId;
            }

            if (item.CreditQuantity is not null)
            {
                creditQuantity = item.CreditQuantity;
            }

            if (item.RemainingCreditQuantity is not null)
            {
                remainingCreditQuantity = item.RemainingCreditQuantity;
            }

            cancellationRequestedAt = item.CancellationRequestedAt ?? cancellationRequestedAt;
            cancellationEffectiveAt = item.CancellationEffectiveAt ?? cancellationEffectiveAt;
            renewalAt = item.RenewalAt ?? renewalAt;
            subscriptionStatus = item.SubscriptionStatus ?? subscriptionStatus;
            entitlementStatus = item.EntitlementStatus ?? entitlementStatus;
            autoRenew = item.AutoRenew ?? autoRenew;
            cancelAtPeriodEnd = item.CancelAtPeriodEnd ?? cancelAtPeriodEnd;
            isDeleted = item.IsDeleted ?? isDeleted;
        }

        return new MarketplacePurchaseHistoryCurrentState(purchasedAt, activityAt, paymentStatus, refundStatus, refundId, creditQuantity,
            remainingCreditQuantity,
            cancellationRequestedAt, cancellationEffectiveAt, renewalAt, subscriptionStatus, entitlementStatus, autoRenew,
            cancelAtPeriodEnd, isDeleted);
    }
}

[GraphQLDescription("Values that describe marketplace purchase in the Booking API.")]
public enum MarketplacePurchaseSourceType
{
    [GraphQLDescription("Identifies booking as the item's origin.")]
    Booking,

    [GraphQLDescription("Identifies subscription as the item's origin.")]
    Subscription,

    [GraphQLDescription("Identifies entitlement as the item's origin.")]
    Entitlement,
}

[GraphQLDescription("Values that describe marketplace purchase lifecycle in the Booking API.")]
public enum MarketplacePurchaseLifecycleState
{
    [GraphQLDescription("Indicates that the purchase lifecycle is active.")]
    Active,

    [GraphQLDescription("Cancelled.")]
    Cancelled,

    [GraphQLDescription("Indicates that the purchase lifecycle is deleted.")]
    Deleted,

    [GraphQLDescription("Expired.")]
    Expired,

    [GraphQLDescription("Payment failed.")]
    PaymentFailed,

    [GraphQLDescription("Indicates that the purchase lifecycle is pending.")]
    Pending,
}

[GraphQLDescription("Values that describe marketplace purchase renewal in the Booking API.")]
public enum MarketplacePurchaseRenewalState
{
    [GraphQLDescription("Indicates that the purchase lifecycle is not applicable.")]
    NotApplicable,

    [GraphQLDescription("Renews.")]
    Renews,

    [GraphQLDescription("Indicates that the purchase lifecycle is does not renew.")]
    DoesNotRenew,
}

[GraphQLDescription("Values that describe marketplace purchase history in the Booking API.")]
public enum MarketplacePurchaseHistoryOrderField
{
    [GraphQLDescription("Sort results by activity at.")]
    ActivityAt,

    [GraphQLDescription("Sort results by purchased at.")]
    PurchasedAt,

    [GraphQLDescription("Booking from.")]
    BookingFrom,

    [GraphQLDescription("Sort results by booking until.")]
    BookingUntil,
}

public record MarketplacePurchaseHistorySearchCriteria(
    string? OrganizationCustomDomain,
    string? CustomerId,
    string? ProductVersionId,
    IReadOnlyList<MarketplacePurchaseSourceType>? SourceTypes = null,
    IReadOnlyList<MarketplacePurchaseLifecycleState>? LifecycleStates = null,
    IReadOnlyList<PaymentStatus>? PaymentStatuses = null,
    DateTimeOffset? ActivityFrom = null,
    DateTimeOffset? ActivityUntil = null,
    DateTimeOffset? BookingFrom = null,
    DateTimeOffset? BookingUntil = null,
    bool IncludeMineOnly = false);

public record MarketplacePurchaseHistoryOrder(OrderDirection Direction, MarketplacePurchaseHistoryOrderField Field);

/// <summary>
///     Database projection used to page the unified purchase feed. It intentionally contains
///     only scalar data: displaying purchase history must not hydrate recurring bookings or
///     start any subscription/resource reconciliation work.
/// </summary>
public sealed record MarketplacePurchaseHistoryRow(
    string Id,
    MarketplacePurchaseSourceType SourceType,
    DateTimeOffset PurchasedAt,
    DateTimeOffset ActivityAt,
    DateTimeOffset? BookingFrom,
    DateTimeOffset? BookingUntil,
    PaymentStatus PaymentStatus,
    string? ProductVersionId,
    string? ProductTitle,
    decimal? TotalAmount,
    Currency? Currency,
    string? CustomerId,
    string OrganizationId,
    string? DeletedByCustomerId,
    string? CancellationReason,
    MarketplaceBookingSubscriptionStatus? SubscriptionStatus,
    bool AutoRenew,
    bool CancelAtPeriodEnd,
    bool IsDeleted,
    string? RefundId = null,
    EntitlementStatus? EntitlementStatus = null,
    int CreditQuantity = 0,
    int GrantedQuantity = 0,
    int AvailableQuantity = 0);

public sealed record MarketplacePurchaseHistoryEntry(
    string Id,
    MarketplacePurchaseSourceType SourceType,
    MarketplacePurchaseLifecycleState LifecycleState,
    MarketplacePurchaseRenewalState RenewalState,
    DateTimeOffset PurchasedAt,
    DateTimeOffset ActivityAt,
    DateTimeOffset? BookingFrom,
    DateTimeOffset? BookingUntil,
    PaymentStatus PaymentStatus,
    string? ProductVersionId,
    string? ProductTitle,
    decimal? TotalAmount,
    Currency? Currency,
    string? CustomerId,
    bool IsDeleted,
    string? DeletedByCustomerId = null,
    string? CancellationReason = null,
    string? RefundId = null,
    string? BookingId = null,
    MarketplaceBooking? MarketplaceBooking = null,
    MarketplaceBookingSubscription? MarketplaceBookingSubscription = null,
    EntitlementStatus? EntitlementStatus = null,
    int CreditQuantity = 0,
    int GrantedQuantity = 0,
    int AvailableQuantity = 0,
    string? PaymentMethod = null)
{
    public string SourceTypeName => SourceType switch
    {
        MarketplacePurchaseSourceType.Booking => "One-time booking",
        MarketplacePurchaseSourceType.Subscription => "Subscription",
        MarketplacePurchaseSourceType.Entitlement => "Credit entitlement",
        _ => "Marketplace purchase",
    };

    public string LifecycleStateName => LifecycleState switch
    {
        MarketplacePurchaseLifecycleState.Active => "Active",
        MarketplacePurchaseLifecycleState.Cancelled => "Canceled",
        MarketplacePurchaseLifecycleState.Deleted => "Deleted",
        MarketplacePurchaseLifecycleState.Expired => "Expired",
        MarketplacePurchaseLifecycleState.PaymentFailed => "Payment failed",
        MarketplacePurchaseLifecycleState.Pending => "Pending",
        _ => "Unknown",
    };

    public string RenewalStateName => RenewalState switch
    {
        MarketplacePurchaseRenewalState.Renews => "Renews",
        MarketplacePurchaseRenewalState.DoesNotRenew => "Does not renew",
        _ => "Not applicable",
    };
}
