using Booking.Shared.Models;
using HotChocolate;

namespace Booking.Api.GraphQL;

[GraphQLName("MarketplaceAutomaticPaymentStatusDetails")]
[GraphQLDescription("Marketplace automatic payment status value and display label.")]
public sealed class MarketplaceAutomaticPaymentStatusDetails
{
    [GraphQLDescription("Configured for the marketplace automatic payment status.")]
    public bool Configured { get; init; }

    [GraphQLDescription("Current lifecycle status of the marketplace automatic payment status.")]
    public MarketplaceAutomaticPaymentStatusType Status { get; init; }

    [GraphQLDescription("Current period ends at for the marketplace automatic payment status.")]
    public DateTimeOffset? CurrentPeriodEndsAt { get; init; }

    [GraphQLDescription("Cancel at period end for the marketplace automatic payment status.")]
    public bool CancelAtPeriodEnd { get; init; }

    public static MarketplaceAutomaticPaymentStatusDetails From(MarketplaceAutomaticPaymentStatus source) => new()
    {
        Configured = source.Configured,
        Status = source.Status,
        CurrentPeriodEndsAt = source.CurrentPeriodEndsAt,
        CancelAtPeriodEnd = source.CancelAtPeriodEnd,
    };
}
