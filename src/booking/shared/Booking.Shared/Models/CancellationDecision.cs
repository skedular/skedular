using Api.Shared.Services.Models;
using HotChocolate;

namespace Booking.Shared.Models;

[GraphQLDescription("Values that describe cancellation in the Booking API.")]
public enum CancellationErrorCode
{
    [GraphQLDescription("Indicates an error caused by policy restriction.")]
    PolicyRestriction,

    [GraphQLDescription("Override reason required.")]
    OverrideReasonRequired,

    [GraphQLDescription("Indicates an error caused by insufficient management permission.")]
    InsufficientManagementPermission,

    [GraphQLDescription("Indicates an error caused by invalid terminal state.")]
    InvalidTerminalState,
}

public enum CancellationActorCategory
{
    Customer,
    Owner,
    Administrator,
}

public sealed record CancellationActor(CancellationActorCategory Category, string CustomerId, string? OrganizationId = null);

public sealed record CancellationDecision(CancellationActor Actor, bool CanOverridePolicy, string? OverrideReason)
{
    public bool HasOverrideReason => !string.IsNullOrWhiteSpace(OverrideReason);
}

public sealed record CancellationRequest(
    string TargetId,
    MarketplaceBookingSubscriptionCancellationMode? SubscriptionCancellationMode,
    CancellationDecision Decision);
