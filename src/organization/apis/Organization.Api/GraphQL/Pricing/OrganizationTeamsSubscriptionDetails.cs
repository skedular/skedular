using Api.Shared.Services.Models;
using HotChocolate;
using Organization.Shared.Models.PricingCatalog;

namespace Organization.Api.GraphQL.Pricing;

[GraphQLName("OrganizationTeamsSubscriptionDetails")]
[GraphQLDescription("Detailed information about organization teams subscription.")]
public class OrganizationTeamsSubscriptionDetails
{
    [GraphQLDescription("Stable identifier for this record.")]
    [GraphQLName("id")]
    public string Id { get; set; } = string.Empty;


    [GraphQLDescription("Organization id for the organization teams subscription.")]
    [GraphQLName("organizationId")]
    public string OrganizationId { get; set; } = string.Empty;


    [GraphQLDescription("Product offering code for the organization teams subscription.")]
    [GraphQLName("productOfferingCode")]
    public PricingCatalogProductOfferingCode ProductOfferingCode { get; set; }


    [GraphQLDescription("Pricing plan code selected for the organization teams subscription.")]
    [GraphQLName("planCode")]
    public PricingCatalogSubscriptionPlanCode PlanCode { get; set; }


    [GraphQLDescription("Unit price for the organization teams subscription.")]
    [GraphQLName("unitPrice")]
    public int? UnitPrice { get; set; }


    [GraphQLDescription("Fixed price for the organization teams subscription.")]
    [GraphQLName("fixedPrice")]
    public int? FixedPrice { get; set; }


    [GraphQLDescription("Currency used for the organization teams subscription amount.")]
    [GraphQLName("currency")]
    public Currency Currency { get; set; }


    [GraphQLDescription("Purchased user capacity for the organization teams subscription.")]
    [GraphQLName("purchasedUserCapacity")]
    public int? PurchasedUserCapacity { get; set; }


    [GraphQLDescription("Purchased location capacity for the organization teams subscription.")]
    [GraphQLName("purchasedLocationCapacity")]
    public int? PurchasedLocationCapacity { get; set; }


    [GraphQLDescription("Purchased team capacity for the organization teams subscription.")]
    [GraphQLName("purchasedTeamCapacity")]
    public int? PurchasedTeamCapacity { get; set; }


    [GraphQLDescription("Catalog version code for the organization teams subscription.")]
    [GraphQLName("catalogVersionCode")]
    public string CatalogVersionCode { get; set; } = string.Empty;


    [GraphQLDescription("Current lifecycle status of the organization teams subscription.")]
    [GraphQLName("status")]
    public OrganizationOfferingPlanStatus Status { get; set; }


    [GraphQLDescription("Effective from for the organization teams subscription.")]
    [GraphQLName("effectiveFrom")]
    public DateTimeOffset EffectiveFrom { get; set; }


    [GraphQLDescription("Effective until for the organization teams subscription.")]
    [GraphQLName("effectiveUntil")]
    public DateTimeOffset? EffectiveUntil { get; set; }


    [GraphQLDescription("Whether the organization teams subscription renews automatically.")]
    [GraphQLName("autoRenew")]
    public bool AutoRenew { get; set; }
}
