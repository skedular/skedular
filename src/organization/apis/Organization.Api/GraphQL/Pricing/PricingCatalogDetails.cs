using Api.Shared.Services.Models;
using HotChocolate;
using Organization.Shared.Models.PricingCatalog;

namespace Organization.Api.GraphQL.Pricing;

[GraphQLName("PricingCatalogDetails")]
[GraphQLDescription("Detailed information about pricing catalog.")]
public class PricingCatalogDetails
{
    [GraphQLDescription("Stable identifier for this record.")]
    [GraphQLName("id")]
    public string Id { get; set; } = string.Empty;


    [GraphQLDescription("Active version for the pricing catalog.")]
    [GraphQLName("activeVersion")]
    public PricingCatalogVersionDetails ActiveVersion { get; set; } = new();


    [GraphQLDescription("Product offerings for the pricing catalog.")]
    [GraphQLName("productOfferings")]
    public IEnumerable<PricingProductOfferingDetails> ProductOfferings { get; set; } = [];


    [GraphQLDescription("Generated at for the pricing catalog.")]
    [GraphQLName("generatedAt")]
    public DateTimeOffset GeneratedAt { get; set; }
}

[GraphQLName("PricingProductOfferingDetails")]
[GraphQLDescription("Detailed information about pricing product offering.")]
public class PricingProductOfferingDetails
{
    [GraphQLDescription("Stable code used to identify the pricing product offering.")]
    [GraphQLName("code")]
    public PricingCatalogProductOfferingCode Code { get; set; }


    [GraphQLDescription("Display name shown for the pricing product offering.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;


    [GraphQLDescription("Description of the pricing product offering.")]
    [GraphQLName("description")]
    public string Description { get; set; } = string.Empty;


    [GraphQLDescription("Visibility for the pricing product offering.")]
    [GraphQLName("visibility")]
    public PricingCatalogVisibility Visibility { get; set; }


    [GraphQLDescription("Plans for the pricing product offering.")]
    [GraphQLName("plans")]
    public IEnumerable<PricingSubscriptionPlanDetails> Plans { get; set; } = [];
}

[GraphQLName("PricingSubscriptionPlanDetails")]
[GraphQLDescription("Detailed information about pricing subscription plan.")]
public class PricingSubscriptionPlanDetails
{
    [GraphQLDescription("Stable code used to identify the pricing subscription plan.")]
    [GraphQLName("code")]
    public PricingCatalogSubscriptionPlanCode Code { get; set; }


    [GraphQLDescription("Display name shown for the pricing subscription plan.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;


    [GraphQLDescription("Description of the pricing subscription plan.")]
    [GraphQLName("description")]
    public string Description { get; set; } = string.Empty;


    [GraphQLDescription("Commercial model for the pricing subscription plan.")]
    [GraphQLName("commercialModel")]
    public PricingCatalogCommercialModel CommercialModel { get; set; }


    [GraphQLDescription("Features for the pricing subscription plan.")]
    [GraphQLName("features")]
    public IEnumerable<PricingPlanFeatureDetails> Features { get; set; } = [];


    [GraphQLDescription("Limits for the pricing subscription plan.")]
    [GraphQLName("limits")]
    public IEnumerable<PricingPlanLimitDetails> Limits { get; set; } = [];


    [GraphQLDescription("Prices for the pricing subscription plan.")]
    [GraphQLName("prices")]
    public IEnumerable<PricingPlanPriceDetails> Prices { get; set; } = [];


    [GraphQLDescription("Capacity options for the pricing subscription plan.")]
    [GraphQLName("capacityOptions")]
    public IEnumerable<PricingCapacityOptionDetails> CapacityOptions { get; set; } = [];


    [GraphQLDescription("Availability for the pricing subscription plan.")]
    [GraphQLName("availability")]
    public PricingCatalogPlanAvailability Availability { get; set; }


    [GraphQLDescription("Recommended for the pricing subscription plan.")]
    [GraphQLName("recommended")]
    public bool Recommended { get; set; }


    [GraphQLDescription("Display order for the pricing subscription plan.")]
    [GraphQLName("displayOrder")]
    public int DisplayOrder { get; set; }
}

[GraphQLName("PricingCapacityOptionDetails")]
[GraphQLDescription("Detailed information about pricing capacity option.")]
public class PricingCapacityOptionDetails
{
    [GraphQLDescription("Stable code used to identify the pricing capacity option.")]
    [GraphQLName("code")]
    public string Code { get; set; } = string.Empty;


    [GraphQLDescription("User capacity for the pricing capacity option.")]
    [GraphQLName("userCapacity")]
    public int? UserCapacity { get; set; }


    [GraphQLDescription("Label for the pricing capacity option.")]
    [GraphQLName("label")]
    public string Label { get; set; } = string.Empty;


    [GraphQLDescription("Price for the pricing capacity option.")]
    [GraphQLName("price")]
    public PricingPlanPriceDetails? Price { get; set; }


    [GraphQLDescription("Availability for the pricing capacity option.")]
    [GraphQLName("availability")]
    public PricingCatalogPlanAvailability Availability { get; set; }


    [GraphQLDescription("Display order for the pricing capacity option.")]
    [GraphQLName("displayOrder")]
    public int DisplayOrder { get; set; }
}

[GraphQLName("PricingPlanFeatureDetails")]
[GraphQLDescription("Detailed information about pricing plan feature.")]
public class PricingPlanFeatureDetails
{
    [GraphQLDescription("Stable code used to identify the pricing plan feature.")]
    [GraphQLName("code")]
    public string Code { get; set; } = string.Empty;


    [GraphQLDescription("Display name shown for the pricing plan feature.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;


    [GraphQLDescription("Display order for the pricing plan feature.")]
    [GraphQLName("displayOrder")]
    public int DisplayOrder { get; set; }
}

[GraphQLName("PricingPlanLimitDetails")]
[GraphQLDescription("Detailed information about pricing plan limit.")]
public class PricingPlanLimitDetails
{
    [GraphQLDescription("Stable code used to identify the pricing plan limit.")]
    [GraphQLName("code")]
    public string Code { get; set; } = string.Empty;


    [GraphQLDescription("Display name shown for the pricing plan limit.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;


    [GraphQLDescription("Limit for the pricing plan limit.")]
    [GraphQLName("limit")]
    public int? Limit { get; set; }


    [GraphQLDescription("Unlimited for the pricing plan limit.")]
    [GraphQLName("unlimited")]
    public bool Unlimited { get; set; }
}

[GraphQLName("PricingPlanPriceDetails")]
[GraphQLDescription("Detailed information about pricing plan price.")]
public class PricingPlanPriceDetails
{
    [GraphQLDescription("Currency used for the pricing plan price amount.")]
    [GraphQLName("currency")]
    public Currency Currency { get; set; }


    [GraphQLDescription("Monetary amount associated with the pricing plan price.")]
    [GraphQLName("amount")]
    public decimal Amount { get; set; }


    [GraphQLDescription("Cadence for the pricing plan price.")]
    [GraphQLName("cadence")]
    public string Cadence { get; set; } = string.Empty;


    [GraphQLDescription("Tax inclusive for the pricing plan price.")]
    [GraphQLName("taxInclusive")]
    public bool TaxInclusive { get; set; }
}
