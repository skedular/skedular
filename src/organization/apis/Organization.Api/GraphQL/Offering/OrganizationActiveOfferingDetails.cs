using Enterprise.Shared.GraphQL.Types;
using HotChocolate;

namespace Organization.Api.GraphQL.Offering;

[GraphQLName("OrganizationActiveOfferingDetails")]
[GraphQLDescription("Detailed information about organization active offering.")]
public class OrganizationActiveOfferingDetails : Node
{
    [GraphQLDescription("Stable code used to identify the organization active offering.")]
    [GraphQLName("code")]
    public string Code { get; set; } = string.Empty;


    [GraphQLDescription("Is enterprise for the organization active offering.")]
    [GraphQLName("isEnterprise")]
    public bool IsEnterprise { get; set; }


    [GraphQLDescription("Display name shown for the organization active offering.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;


    [GraphQLDescription("Start for the organization active offering.")]
    [GraphQLName("start")]
    public DateTimeOffset Start { get; set; }


    [GraphQLDescription("End for the organization active offering.")]
    [GraphQLName("end")]
    public DateTimeOffset End { get; set; }


    [GraphQLDescription("Unit price for the organization active offering.")]
    [GraphQLName("unitPrice")]
    public int? UnitPrice { get; set; }


    [GraphQLDescription("Fixed price for the organization active offering.")]
    [GraphQLName("fixedPrice")]
    public int? FixedPrice { get; set; }


    [GraphQLDescription("Discount percentage for the organization active offering.")]
    [GraphQLName("discountPercentage")]
    public int DiscountPercentage { get; set; }


    [GraphQLDescription("Currency used for the organization active offering amount.")]
    [GraphQLName("currency")]
    public CurrencyDetails Currency { get; set; } = new();


    [GraphQLDescription("Catalog version for the organization active offering.")]
    [GraphQLName("catalogVersion")]
    public CatalogVersionDetails? CatalogVersion { get; set; }


    [GraphQLDescription("Purchased user capacity for the organization active offering.")]
    [GraphQLName("purchasedUserCapacity")]
    public int? PurchasedUserCapacity { get; set; }


    [GraphQLDescription("Purchased location capacity for the organization active offering.")]
    [GraphQLName("purchasedLocationCapacity")]
    public int? PurchasedLocationCapacity { get; set; }


    [GraphQLDescription("Purchased team capacity for the organization active offering.")]
    [GraphQLName("purchasedTeamCapacity")]
    public int? PurchasedTeamCapacity { get; set; }


    [GraphQLDescription("Under price lines for the organization active offering.")]
    [GraphQLName("underPriceLines")]
    public IEnumerable<string> UnderPriceLines { get; set; } = [];


    [GraphQLDescription("Feature set for the organization active offering.")]
    [GraphQLName("featureSet")]
    public IEnumerable<string> FeatureSet { get; set; } = [];


    [GraphQLDescription("Free for the organization active offering.")]
    [GraphQLName("free")]
    public bool Free { get; set; }


    [GraphQLDescription("Early bird for the organization active offering.")]
    [GraphQLName("earlyBird")]
    public bool EarlyBird { get; set; }


    [GraphQLDescription("Can cancel for the organization active offering.")]
    [GraphQLName("canCancel")]
    public bool CanCancel { get; set; }
}
