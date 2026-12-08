using Api.Shared.Services.Models;
using Enterprise.Shared.GraphQL.Types;
using HotChocolate;
using HotChocolate.Types.Composite;

namespace Marketplace.Api.GraphQL.Product;

[GraphQLName("ProductDetails")]
[GraphQLDescription("A Marketplace product with its organization, pricing options, and listing information.")]
[EntityKey("id")]
[Shareable]
public class ProductDetails : Node
{
    [GraphQLName("inactive")]
    [GraphQLDescription("Whether the product is inactive and unavailable for new purchases.")]
    public bool Inactive { get; set; }

    [GraphQLName("type")]
    [GraphQLDescription("Product fulfillment category.")]
    public ProductTypeDetails Type { get; set; } = new();

    [GraphQLName("currency")]
    [GraphQLDescription("Currency used by the product pricing.")]
    public CurrencyDetails Currency { get; set; } = new();

    [GraphQLName("productTags")]
    [GraphQLDescription("Tags that categorize this product.")]
    public IEnumerable<OrganizationTagDetails> ProductTags { get; set; } = [];

    [GraphQLName("amenities")]
    [GraphQLDescription("Amenities associated with this product.")]
    public IEnumerable<OrganizationTagDetails> Amenities { get; set; } = [];

    [GraphQLName("organization")]
    [GraphQLDescription("Organization offering the product.")]
    public OrganizationDetails Organization { get; set; } = new();

    [GraphQLName("featureImages")]
    [GraphQLDescription("Images displayed on the product listing.")]
    public IEnumerable<CdnImageFile> FeatureImages { get; set; } = [];

    [GraphQLName("pricingOptions")]
    [GraphQLDescription("Pricing options available for the product.")]
    public IEnumerable<ProductPricing> PricingOptions { get; set; } = [];

    [GraphQLName("listingMetadata")]
    [GraphQLDescription("Customer-facing text and features for the product listing.")]
    public ListingMetadata ListingMetadata { get; set; } = ListingMetadata.Empty;

    [GraphQLName("latestProductVersionId")]
    [GraphQLDescription("Identifier of the latest product version.")]
    public string LatestProductVersionId { get; set; } = string.Empty;
}
