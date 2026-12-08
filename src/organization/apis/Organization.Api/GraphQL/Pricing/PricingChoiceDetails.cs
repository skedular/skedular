using Api.Shared.Services.Offering;
using HotChocolate;
using Organization.Shared.Models.PricingCatalog;

namespace Organization.Api.GraphQL.Pricing;

[GraphQLName("PricingCatalogProductOfferingDetails")]
[GraphQLDescription("Detailed information about pricing catalog product offering.")]
public class PricingCatalogProductOfferingDetails
{
    [GraphQLDescription("Classification used to distinguish this pricing catalog product offering.")]
    [GraphQLName("type")]
    public PricingCatalogProductOfferingCode Type { get; set; }


    [GraphQLDescription("Display name shown for the pricing catalog product offering.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;
}

[GraphQLName("PricingCatalogSubscriptionPlanDetails")]
[GraphQLDescription("Detailed information about pricing catalog subscription plan.")]
public class PricingCatalogSubscriptionPlanDetails
{
    [GraphQLDescription("Classification used to distinguish this pricing catalog subscription plan.")]
    [GraphQLName("type")]
    public PricingCatalogSubscriptionPlanCode Type { get; set; }


    [GraphQLDescription("Display name shown for the pricing catalog subscription plan.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;
}

[GraphQLName("PricingCatalogPlanAvailabilityDetails")]
[GraphQLDescription("Detailed information about pricing catalog plan availability.")]
public class PricingCatalogPlanAvailabilityDetails
{
    [GraphQLDescription("Classification used to distinguish this pricing catalog plan availability.")]
    [GraphQLName("type")]
    public PricingCatalogPlanAvailability Type { get; set; }


    [GraphQLDescription("Display name shown for the pricing catalog plan availability.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;
}

[GraphQLName("OrganizationOfferingPlanStatusDetails")]
[GraphQLDescription("Organization offering plan status value and display label.")]
public class OrganizationOfferingPlanStatusDetails
{
    [GraphQLDescription("Classification used to distinguish this organization offering plan status.")]
    [GraphQLName("type")]
    public OrganizationOfferingPlanStatus Type { get; set; }


    [GraphQLDescription("Display name shown for the organization offering plan status.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;
}

[GraphQLName("PricingEntitlementReasonCodeDetails")]
[GraphQLDescription("Pricing entitlement reason code value and display label.")]
public class PricingEntitlementReasonCodeDetails
{
    [GraphQLDescription("Classification used to distinguish this pricing entitlement reason code.")]
    [GraphQLName("type")]
    public EntitlementReasonCode Type { get; set; }


    [GraphQLDescription("Display name shown for the pricing entitlement reason code.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;
}
