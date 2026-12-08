using Booking.Shared.Models;
using HotChocolate;

namespace Booking.Api.GraphQL.Booking;

[GraphQLName("BookingPayload")]
[GraphQLDescription("Result returned by booking mutations, including any operation errors.")]
public class BookingPayload
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Booking for the booking payload.")]
    [GraphQLName("booking")]
    public BookingDetails? Booking { get; set; }


    [GraphQLDescription("Quota error for the booking payload.")]
    [GraphQLName("quotaError")]
    public BookingSpacesQuotaErrorDetails? QuotaError { get; set; }


    [GraphQLDescription("Access denial details for the booking payload.")]
    [GraphQLName("accessError")]
    public SpacesAccessErrorDetails? AccessError { get; set; }


    [GraphQLDescription("Availability error for the booking payload.")]
    [GraphQLName("availabilityError")]
    public BookingAvailabilityErrorDetails? AvailabilityError { get; set; }


    [GraphQLDescription("Failure for the booking payload.")]
    [GraphQLName("failure")]
    public MarketplaceBookingFailureDetails? Failure { get; set; }


    [GraphQLDescription("Cancellation error for the booking payload.")]
    [GraphQLName("cancellationError")]
    public CancellationErrorDetails? CancellationError { get; set; }
}

[GraphQLName("CancellationErrorDetails")]
[GraphQLDescription("Detailed information about cancellation error.")]
public class CancellationErrorDetails
{
    [GraphQLDescription("Stable code used to identify the cancellation error.")]
    [GraphQLName("code")]
    public CancellationErrorCode Code { get; set; }


    [GraphQLDescription("Human-readable message describing the cancellation error result.")]
    [GraphQLName("message")]
    public string Message { get; set; } = string.Empty;
}

[GraphQLName("BookingAvailabilityErrorDetails")]
[GraphQLDescription("Detailed information about booking availability error.")]
public class BookingAvailabilityErrorDetails
{
    [GraphQLDescription("Human-readable message describing the booking availability error result.")]
    [GraphQLName("message")]
    public string Message { get; set; } = string.Empty;


    [GraphQLDescription("Identifiers for the related unavailable resource record.")]
    [GraphQLName("unavailableResourceIds")]
    public IReadOnlyCollection<string> UnavailableResourceIds { get; set; } = [];
}

[GraphQLName("BookingSpacesQuotaErrorDetails")]
[GraphQLDescription("Detailed information about booking spaces quota error.")]
public class BookingSpacesQuotaErrorDetails
{
    [GraphQLDescription("Error code for the booking spaces quota error.")]
    [GraphQLName("errorCode")]
    public string ErrorCode { get; set; } = string.Empty;


    [GraphQLDescription("Coded reason for the booking spaces quota error decision.")]
    [GraphQLName("reasonCode")]
    public SpacesQuotaReasonCodeDetails? ReasonCode { get; set; }


    [GraphQLDescription("Current usage for the booking spaces quota error.")]
    [GraphQLName("currentUsage")]
    public int CurrentUsage { get; set; }


    [GraphQLDescription("Quota limit for the booking spaces quota error.")]
    [GraphQLName("quotaLimit")]
    public int QuotaLimit { get; set; }


    [GraphQLDescription("Attempted current period count for the booking spaces quota error.")]
    [GraphQLName("attemptedCurrentPeriodCount")]
    public int AttemptedCurrentPeriodCount { get; set; }


    [GraphQLDescription("Excluded out of period count for the booking spaces quota error.")]
    [GraphQLName("excludedOutOfPeriodCount")]
    public int ExcludedOutOfPeriodCount { get; set; }


    [GraphQLDescription("Total attempted instance count for the booking spaces quota error.")]
    [GraphQLName("totalAttemptedInstanceCount")]
    public int TotalAttemptedInstanceCount { get; set; }


    [GraphQLDescription("Remaining quota for the booking spaces quota error.")]
    [GraphQLName("remainingQuota")]
    public int RemainingQuota { get; set; }


    [GraphQLDescription("Upgrade plans for the booking spaces quota error.")]
    [GraphQLName("upgradePlans")]
    public IReadOnlyCollection<UpgradePlanDetails> UpgradePlans { get; set; } = [];
}
