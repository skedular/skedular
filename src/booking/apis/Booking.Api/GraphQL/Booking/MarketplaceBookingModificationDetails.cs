using Booking.Shared.Models;
using HotChocolate;

namespace Booking.Api.GraphQL.Booking;

[GraphQLName("MarketplaceBookingModificationDetails")]
[GraphQLDescription("Detailed information about marketplace booking modification.")]
public sealed class MarketplaceBookingModificationDetails
{
    [GraphQLDescription("Stable identifier for this operation.")]
    [GraphQLName("id")]
    public string Id { get; set; } = string.Empty;


    [GraphQLDescription("Identifiers for the related booking record.")]
    [GraphQLName("bookingId")]
    public string BookingId { get; set; } = string.Empty;


    [GraphQLDescription("Occurred at for the marketplace booking modification.")]
    [GraphQLName("occurredAt")]
    public DateTimeOffset OccurredAt { get; set; }


    [GraphQLDescription("Actor kind for the marketplace booking modification.")]
    [GraphQLName("actorKind")]
    public MarketplaceBookingModificationActorKind ActorKind { get; set; }


    [GraphQLDescription("Reason recorded for the marketplace booking modification decision.")]
    [GraphQLName("reason")]
    public string? Reason { get; set; }


    [GraphQLDescription("Original from for the marketplace booking modification.")]
    [GraphQLName("originalFrom")]
    public DateTimeOffset OriginalFrom { get; set; }


    [GraphQLDescription("Original until for the marketplace booking modification.")]
    [GraphQLName("originalUntil")]
    public DateTimeOffset OriginalUntil { get; set; }


    [GraphQLDescription("Result from for the marketplace booking modification.")]
    [GraphQLName("resultFrom")]
    public DateTimeOffset ResultFrom { get; set; }


    [GraphQLDescription("Result until for the marketplace booking modification.")]
    [GraphQLName("resultUntil")]
    public DateTimeOffset ResultUntil { get; set; }


    [GraphQLDescription("Identifiers for the related original resource record.")]
    [GraphQLName("originalResourceIds")]
    public IReadOnlyCollection<string> OriginalResourceIds { get; set; } = [];


    [GraphQLDescription("Identifiers for the related result resource record.")]
    [GraphQLName("resultResourceIds")]
    public IReadOnlyCollection<string> ResultResourceIds { get; set; } = [];


    [GraphQLDescription("Original resource names for the marketplace booking modification.")]
    [GraphQLName("originalResourceNames")]
    public IReadOnlyCollection<string> OriginalResourceNames { get; set; } = [];


    [GraphQLDescription("Result resource names for the marketplace booking modification.")]
    [GraphQLName("resultResourceNames")]
    public IReadOnlyCollection<string> ResultResourceNames { get; set; } = [];


    [GraphQLDescription("Subscription occurrence override for the marketplace booking modification.")]
    [GraphQLName("subscriptionOccurrenceOverride")]
    public bool SubscriptionOccurrenceOverride { get; set; }
}

[GraphQLName("MarketplaceBookingModificationEligibilityErrorDetails")]
[GraphQLDescription("Detailed information about marketplace booking modification eligibility error.")]
public sealed class MarketplaceBookingModificationEligibilityErrorDetails
{
    [GraphQLDescription("Stable code used to identify the marketplace booking modification eligibility error.")]
    [GraphQLName("code")]
    public MarketplaceBookingModificationErrorCode Code { get; set; }


    [GraphQLDescription("Human-readable message describing the marketplace booking modification eligibility error result.")]
    [GraphQLName("message")]
    public string Message { get; set; } = string.Empty;
}

[GraphQLName("MarketplaceBookingResourceSelectionDetails")]
[GraphQLDescription("Detailed information about marketplace booking resource selection.")]
public sealed class MarketplaceBookingResourceSelectionDetails
{
    [GraphQLDescription("Can select resources for the marketplace booking resource selection.")]
    [GraphQLName("canSelectResources")]
    public bool CanSelectResources { get; set; }


    [GraphQLDescription("Maximum resource count for the marketplace booking resource selection.")]
    [GraphQLName("maximumResourceCount")]
    public int MaximumResourceCount { get; set; }


    [GraphQLDescription("Eligible resources for the marketplace booking resource selection.")]
    [GraphQLName("eligibleResources")]
    public IReadOnlyList<BookingResourceDetails> EligibleResources { get; set; } = [];


    [GraphQLDescription("Identifiers for the related available resource record.")]
    [GraphQLName("availableResourceIds")]
    public IReadOnlyList<string> AvailableResourceIds { get; set; } = [];


    [GraphQLDescription("Eligible locations for the marketplace booking resource selection.")]
    [GraphQLName("eligibleLocations")]
    public IReadOnlyList<LocationDetails> EligibleLocations { get; set; } = [];
}

[GraphQLName("MarketplaceBookingModificationConflictErrorDetails")]
[GraphQLDescription("Detailed information about marketplace booking modification conflict error.")]
public sealed class MarketplaceBookingModificationConflictErrorDetails
{
    [GraphQLDescription("Stable code used to identify the marketplace booking modification conflict error.")]
    [GraphQLName("code")]
    public MarketplaceBookingModificationErrorCode Code { get; set; }


    [GraphQLDescription("Human-readable message describing the marketplace booking modification conflict error result.")]
    [GraphQLName("message")]
    public string Message { get; set; } = string.Empty;


    [GraphQLDescription("Current booking for the marketplace booking modification conflict error.")]
    [GraphQLName("currentBooking")]
    public BookingDetails? CurrentBooking { get; set; }
}

[GraphQLName("ModifyMarketplaceBookingPayload")]
[GraphQLDescription("Result returned by modify marketplace booking mutations, including any operation errors.")]
public sealed class ModifyMarketplaceBookingPayload
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Booking for the modify marketplace booking payload.")]
    [GraphQLName("booking")]
    public BookingDetails? Booking { get; set; }


    [GraphQLDescription("Modification for the modify marketplace booking payload.")]
    [GraphQLName("modification")]
    public MarketplaceBookingModificationDetails? Modification { get; set; }


    [GraphQLDescription("Eligibility error for the modify marketplace booking payload.")]
    [GraphQLName("eligibilityError")]
    public MarketplaceBookingModificationEligibilityErrorDetails? EligibilityError { get; set; }


    [GraphQLDescription("Availability error for the modify marketplace booking payload.")]
    [GraphQLName("availabilityError")]
    public BookingAvailabilityErrorDetails? AvailabilityError { get; set; }


    [GraphQLDescription("Conflict error for the modify marketplace booking payload.")]
    [GraphQLName("conflictError")]
    public MarketplaceBookingModificationConflictErrorDetails? ConflictError { get; set; }


    [GraphQLDescription("Access denial details for the modify marketplace booking payload.")]
    [GraphQLName("accessError")]
    public SpacesAccessErrorDetails? AccessError { get; set; }
}
