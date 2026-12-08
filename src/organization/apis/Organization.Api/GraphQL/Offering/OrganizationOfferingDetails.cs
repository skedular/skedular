using HotChocolate;

namespace Organization.Api.GraphQL.Offering;

[GraphQLName("OrganizationOfferingDetails")]
[GraphQLDescription("Detailed information about organization offering.")]
public class OrganizationOfferingDetails
{
    [GraphQLDescription("Stable code used to identify the organization offering.")]
    [GraphQLName("code")]
    public string Code { get; set; } = string.Empty;


    [GraphQLDescription("Is enterprise for the organization offering.")]
    [GraphQLName("isEnterprise")]
    public bool IsEnterprise { get; set; }


    [GraphQLDescription("Display name shown for the organization offering.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;


    [GraphQLDescription("Unit price for the organization offering.")]
    [GraphQLName("unitPrice")]
    public int? UnitPrice { get; set; }


    [GraphQLDescription("Fixed price for the organization offering.")]
    [GraphQLName("fixedPrice")]
    public int? FixedPrice { get; set; }


    [GraphQLDescription("Currency used for the organization offering amount.")]
    [GraphQLName("currency")]
    public CurrencyDetails Currency { get; set; } = new();


    [GraphQLDescription("Purchased user capacity for the organization offering.")]
    [GraphQLName("purchasedUserCapacity")]
    public int? PurchasedUserCapacity { get; set; }


    [GraphQLDescription("Purchased location capacity for the organization offering.")]
    [GraphQLName("purchasedLocationCapacity")]
    public int? PurchasedLocationCapacity { get; set; }


    [GraphQLDescription("Purchased team capacity for the organization offering.")]
    [GraphQLName("purchasedTeamCapacity")]
    public int? PurchasedTeamCapacity { get; set; }


    [GraphQLDescription("Under price lines for the organization offering.")]
    [GraphQLName("underPriceLines")]
    public IEnumerable<string> UnderPriceLines { get; set; } = [];


    [GraphQLDescription("Feature set for the organization offering.")]
    [GraphQLName("featureSet")]
    public IEnumerable<string> FeatureSet { get; set; } = [];


    [GraphQLDescription("Free for the organization offering.")]
    [GraphQLName("free")]
    public bool Free { get; set; }


    [GraphQLDescription("Early bird for the organization offering.")]
    [GraphQLName("earlyBird")]
    public bool EarlyBird { get; set; }


    [GraphQLDescription("Host commission percentage for the organization offering.")]
    [GraphQLName("hostCommissionPercentage")]
    public decimal HostCommissionPercentage { get; set; }
}
