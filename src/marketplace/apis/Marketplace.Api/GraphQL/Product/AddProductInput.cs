using Api.Shared.Services.Models;
using HotChocolate;

namespace Marketplace.Api.GraphQL.Product;

[GraphQLName("AddProductInput")]
[GraphQLDescription("Organization, product details, and pricing used to create a product.")]
public class AddProductInput
{
    [GraphQLName("clientMutationId")]
    [GraphQLDescription("Client-provided identifier echoed from the mutation payload.")]
    public string? ClientMutationId { get; set; }

    [GraphQLName("id")]
    [GraphQLDescription("Identifier of the product or pricing option.")]
    public string? Id { get; set; }

    [GraphQLName("organizationId")]
    [GraphQLDescription("Identifier of the organization offering the product.")]
    public string? OrganizationId { get; set; }

    [GraphQLName("organizationCustomDomain")]
    [GraphQLDescription("Custom domain of the organization offering the product.")]
    public string? OrganizationCustomDomain { get; set; }

    [GraphQLName("type")]
    [GraphQLDescription("Product type for the product or pricing option.")]
    public ProductType Type { get; set; }

    [GraphQLName("currency")]
    [GraphQLDescription("Currency used to price the product.")]
    public Currency Currency { get; set; }

    [GraphQLName("tagIds")]
    [GraphQLDescription("Organization tag identifiers assigned to the product.")]
    public IEnumerable<string> TagIds { get; set; } = [];

    [GraphQLName("featureImages")]
    [GraphQLDescription("Images displayed on the product listing.")]
    public IEnumerable<CdnImageFile>? FeatureImages { get; set; } = [];

    [GraphQLName("pricingOptions")]
    [GraphQLDescription("Pricing options to create or replace.")]
    public IEnumerable<ProductPricing> PricingOptions { get; set; } = [];

    [GraphQLName("listingMetadata")]
    [GraphQLDescription("Customer-facing text and features for the product listing.")]
    public ListingMetadata? ListingMetadata { get; set; } = ListingMetadata.Empty;
}
