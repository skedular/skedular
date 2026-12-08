using Api.Shared.Services.Models;
using Enterprise.Shared.GraphQL.Types;
using HotChocolate;
using HotChocolate.Types.Composite;

namespace Marketplace.Api.GraphQL.Product;

[GraphQLName("ProductVersionDetails")]
[GraphQLDescription("A versioned snapshot of product details and pricing.")]
[EntityKey("id")]
[Shareable]
public class ProductVersionDetails : Node
{
    [GraphQLName("inactive")]
    [GraphQLDescription("Whether the version is inactive and unavailable for new purchases.")]
    public bool Inactive { get; set; }

    [GraphQLName("listingMetadata")]
    [GraphQLDescription("Customer-facing text and features for the product listing.")]
    public ListingMetadata ListingMetadata { get; set; } = ListingMetadata.Empty;

    [GraphQLName("type")]
    [GraphQLDescription("Product type for this version.")]
    public ProductTypeDetails Type { get; set; } = new();

    [GraphQLName("currency")]
    [GraphQLDescription("Currency used by this version's pricing.")]
    public CurrencyDetails Currency { get; set; } = new();

    [GraphQLName("productTags")]
    [GraphQLDescription("Tags that categorize this version.")]
    public IEnumerable<OrganizationTagDetails> ProductTags { get; set; } = [];

    [GraphQLName("featureImages")]
    [GraphQLDescription("Images displayed on the product listing.")]
    public IEnumerable<CdnImageFile> FeatureImages { get; set; } = [];

    [GraphQLName("pricingOptions")]
    [GraphQLDescription("Pricing options to create or replace.")]
    public IEnumerable<ProductPricing> PricingOptions { get; set; } = [];

    [GraphQLName("organization")]
    [GraphQLDescription("Organization offering this version.")]
    public OrganizationDetails Organization { get; set; } = new();
}
