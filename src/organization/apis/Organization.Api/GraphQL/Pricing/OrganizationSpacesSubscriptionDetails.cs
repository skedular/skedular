using Api.Shared.Services.Offering;
using HotChocolate;
using Organization.Shared.Models.PricingCatalog;

namespace Organization.Api.GraphQL.Pricing;

[GraphQLName("OrganizationSpacesSubscriptionDetails")]
[GraphQLDescription("Detailed information about organization spaces subscription.")]
public class OrganizationSpacesSubscriptionDetails
{
    [GraphQLDescription("Stable identifier for this record.")]
    [GraphQLName("id")]
    public string Id { get; set; } = string.Empty;


    [GraphQLDescription("Organization id for the organization spaces subscription.")]
    [GraphQLName("organizationId")]
    public string OrganizationId { get; set; } = string.Empty;


    [GraphQLDescription("Pricing plan code selected for the organization spaces subscription.")]
    [GraphQLName("planCode")]
    public PricingCatalogSubscriptionPlanCode PlanCode { get; set; }


    [GraphQLDescription("Commercial model for the organization spaces subscription.")]
    [GraphQLName("commercialModel")]
    public PricingCatalogCommercialModel CommercialModel { get; set; }


    [GraphQLDescription("Current period start utc for the organization spaces subscription.")]
    [GraphQLName("currentPeriodStartUtc")]
    public DateTimeOffset CurrentPeriodStartUtc { get; set; }


    [GraphQLDescription("Current period end utc for the organization spaces subscription.")]
    [GraphQLName("currentPeriodEndUtc")]
    public DateTimeOffset CurrentPeriodEndUtc { get; set; }


    [GraphQLDescription("Usage limit for the organization spaces subscription.")]
    [GraphQLName("usageLimit")]
    public int? UsageLimit { get; set; }


    [GraphQLDescription("Rollover date for the organization spaces subscription.")]
    [GraphQLName("rolloverDate")]
    public DateTimeOffset? RolloverDate { get; set; }


    [GraphQLDescription("Custom capacity for the organization spaces subscription.")]
    [GraphQLName("customCapacity")]
    public int? CustomCapacity { get; set; }


    [GraphQLDescription("Catalog version code for the organization spaces subscription.")]
    [GraphQLName("catalogVersionCode")]
    public string CatalogVersionCode { get; set; } = string.Empty;


    [GraphQLDescription("Current lifecycle status of the organization spaces subscription.")]
    [GraphQLName("status")]
    public OrganizationOfferingPlanStatus Status { get; set; }


    [GraphQLDescription("Subscription status for the organization spaces subscription.")]
    [GraphQLName("subscriptionStatus")]
    public SpacesSubscriptionStatus SubscriptionStatus { get; set; }


    [GraphQLDescription("Access reason for the organization spaces subscription.")]
    [GraphQLName("accessReason")]
    public SpacesAccessReasonCode AccessReason { get; set; }


    [GraphQLDescription("Trial started at for the organization spaces subscription.")]
    [GraphQLName("trialStartedAt")]
    public DateTimeOffset? TrialStartedAt { get; set; }


    [GraphQLDescription("Trial ends at for the organization spaces subscription.")]
    [GraphQLName("trialEndsAt")]
    public DateTimeOffset? TrialEndsAt { get; set; }


    [GraphQLDescription("Remaining trial days for the organization spaces subscription.")]
    [GraphQLName("remainingTrialDays")]
    public int RemainingTrialDays { get; set; }


    [GraphQLDescription("Can use product for the organization spaces subscription.")]
    [GraphQLName("canUseProduct")]
    public bool CanUseProduct { get; set; }


    [GraphQLDescription("Can accept bookings for the organization spaces subscription.")]
    [GraphQLName("canAcceptBookings")]
    public bool CanAcceptBookings { get; set; }


    [GraphQLDescription("Can protect existing commitments for the organization spaces subscription.")]
    [GraphQLName("canProtectExistingCommitments")]
    public bool CanProtectExistingCommitments { get; set; }


    [GraphQLDescription("Upgrade required for the organization spaces subscription.")]
    [GraphQLName("upgradeRequired")]
    public bool UpgradeRequired { get; set; }


    [GraphQLDescription("Is complimentary bridge for the organization spaces subscription.")]
    [GraphQLName("isComplimentaryBridge")]
    public bool IsComplimentaryBridge { get; set; }


    [GraphQLDescription("Next billing at for the organization spaces subscription.")]
    [GraphQLName("nextBillingAt")]
    public DateTimeOffset? NextBillingAt { get; set; }


    [GraphQLDescription("Time when the organization spaces subscription was created.")]
    [GraphQLName("createdAt")]
    public DateTimeOffset CreatedAt { get; set; }


    [GraphQLDescription("Updated at for the organization spaces subscription.")]
    [GraphQLName("updatedAt")]
    public DateTimeOffset UpdatedAt { get; set; }
}
