using HotChocolate;

namespace Booking.Shared.Models;

[GraphQLDescription("Values that describe marketplace automatic payment status in the Booking API.")]
public enum MarketplaceAutomaticPaymentStatusType
{
    [GraphQLDescription("Indicates that the item is unknown.")]
    Unknown,

    [GraphQLDescription("Pending.")]
    Pending,

    [GraphQLDescription("Indicates that the item is active.")]
    Active,

    [GraphQLDescription("Indicates that the item is paused.")]
    Paused,

    [GraphQLDescription("Past due.")]
    PastDue,

    [GraphQLDescription("Action required.")]
    ActionRequired,

    [GraphQLDescription("Indicates that the item is finalization failed.")]
    FinalizationFailed,

    [GraphQLDescription("Indicates that the item is incomplete.")]
    Incomplete,

    [GraphQLDescription("Canceled.")]
    Canceled,

    [GraphQLDescription("Disconnected.")]
    Disconnected,

    [GraphQLDescription("Indicates that the item is failed.")]
    Failed,
}

public sealed record MarketplaceAutomaticPaymentStatus(
    bool Configured,
    MarketplaceAutomaticPaymentStatusType Status,
    DateTimeOffset? CurrentPeriodEndsAt,
    bool CancelAtPeriodEnd);
