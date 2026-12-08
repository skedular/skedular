using HotChocolate;

namespace Booking.Api.GraphQL.Booking;

[GraphQLName("MarketplaceCancellationAvailabilityDetails")]
[GraphQLDescription("Detailed information about marketplace cancellation availability.")]
public sealed class MarketplaceCancellationAvailabilityDetails
{
    [GraphQLDescription("Can cancel for the marketplace cancellation availability.")]
    [GraphQLName("canCancel")]
    public bool CanCancel { get; set; }


    [GraphQLDescription("Requires reason for the marketplace cancellation availability.")]
    [GraphQLName("requiresReason")]
    public bool RequiresReason { get; set; }


    [GraphQLDescription("Is policy override for the marketplace cancellation availability.")]
    [GraphQLName("isPolicyOverride")]
    public bool IsPolicyOverride { get; set; }


    [GraphQLDescription("Unavailable reason for the marketplace cancellation availability.")]
    [GraphQLName("unavailableReason")]
    public string? UnavailableReason { get; set; }


    [GraphQLDescription("Is credit funded for the marketplace cancellation availability.")]
    public bool IsCreditFunded { get; set; }

    [GraphQLDescription("Credit outcome for the marketplace cancellation availability.")]
    public string? CreditOutcome { get; set; }
}

[GraphQLName("MarketplaceSubscriptionCancellationAvailabilityDetails")]
[GraphQLDescription("Detailed information about marketplace subscription cancellation availability.")]
public sealed class MarketplaceSubscriptionCancellationAvailabilityDetails
{
    [GraphQLDescription("Immediate for the marketplace subscription cancellation availability.")]
    [GraphQLName("immediate")]
    public required MarketplaceCancellationAvailabilityDetails Immediate { get; set; }


    [GraphQLDescription("At period end for the marketplace subscription cancellation availability.")]
    [GraphQLName("atPeriodEnd")]
    public required MarketplaceCancellationAvailabilityDetails AtPeriodEnd { get; set; }
}
