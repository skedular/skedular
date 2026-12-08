using Api.Shared.Services.Offering;
using HotChocolate;

namespace Booking.Api.GraphQL.Booking;

[GraphQLName("BookingSpacesQuotaStatusDetails")]
[GraphQLDescription("Booking spaces quota status value and display label.")]
public class BookingSpacesQuotaStatusDetails
{
    [GraphQLDescription("Identifiers for the related organization record.")]
    [GraphQLName("organizationId")]
    public string OrganizationId { get; set; } = string.Empty;


    [GraphQLDescription("Current period start utc for the booking spaces quota status.")]
    [GraphQLName("currentPeriodStartUtc")]
    public DateTimeOffset CurrentPeriodStartUtc { get; set; }


    [GraphQLDescription("Current period end utc for the booking spaces quota status.")]
    [GraphQLName("currentPeriodEndUtc")]
    public DateTimeOffset CurrentPeriodEndUtc { get; set; }


    [GraphQLDescription("Pricing plan code selected for the booking spaces quota status.")]
    [GraphQLName("planCode")]
    public int? PlanCode { get; set; }


    [GraphQLDescription("Quota limit for the booking spaces quota status.")]
    [GraphQLName("quotaLimit")]
    public int? QuotaLimit { get; set; }


    [GraphQLDescription("Current usage for the booking spaces quota status.")]
    [GraphQLName("currentUsage")]
    public int CurrentUsage { get; set; }


    [GraphQLDescription("Attempted current period count for the booking spaces quota status.")]
    [GraphQLName("attemptedCurrentPeriodCount")]
    public int AttemptedCurrentPeriodCount { get; set; }


    [GraphQLDescription("Excluded out of period count for the booking spaces quota status.")]
    [GraphQLName("excludedOutOfPeriodCount")]
    public int ExcludedOutOfPeriodCount { get; set; }


    [GraphQLDescription("Total attempted instance count for the booking spaces quota status.")]
    [GraphQLName("totalAttemptedInstanceCount")]
    public int TotalAttemptedInstanceCount { get; set; }


    [GraphQLDescription("Remaining quota for the booking spaces quota status.")]
    [GraphQLName("remainingQuota")]
    public int? RemainingQuota { get; set; }


    [GraphQLDescription("Quota exceeded for the booking spaces quota status.")]
    [GraphQLName("quotaExceeded")]
    public bool QuotaExceeded { get; set; }


    [GraphQLDescription("Coded reason for the booking spaces quota status decision.")]
    [GraphQLName("reasonCode")]
    public SpacesQuotaReasonCodeDetails? ReasonCode { get; set; }


    [GraphQLDescription("Upgrade plans for the booking spaces quota status.")]
    [GraphQLName("upgradePlans")]
    public IReadOnlyCollection<UpgradePlanDetails> UpgradePlans { get; set; } = [];
}

[GraphQLName("SpacesQuotaReasonCodeDetails")]
[GraphQLDescription("Spaces quota reason code value and display label.")]
public class SpacesQuotaReasonCodeDetails
{
    [GraphQLDescription("Display name shown for the spaces quota reason code.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;


    [GraphQLDescription("Classification used to distinguish this spaces quota reason code.")]
    [GraphQLName("type")]
    public SpacesQuotaReasonCode Type { get; set; }
}

[GraphQLName("UpgradePlanDetails")]
[GraphQLDescription("Detailed information about upgrade plan.")]
public class UpgradePlanDetails
{
    [GraphQLDescription("Pricing plan code selected for the upgrade plan.")]
    [GraphQLName("planCode")]
    public int PlanCode { get; set; }


    [GraphQLDescription("Display name shown for the upgrade plan.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;


    [GraphQLDescription("Availability for the upgrade plan.")]
    [GraphQLName("availability")]
    public string Availability { get; set; } = string.Empty;


    [GraphQLDescription("Price description for the upgrade plan.")]
    [GraphQLName("priceDescription")]
    public string? PriceDescription { get; set; }
}
