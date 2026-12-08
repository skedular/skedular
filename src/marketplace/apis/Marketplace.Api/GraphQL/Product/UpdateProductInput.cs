using Api.Shared.Services.Models;
using HotChocolate;
using Marketplace.Api.Models;

namespace Marketplace.Api.GraphQL.Product;

[GraphQLName("UpdateProductInput")]
[GraphQLDescription("Product identifier, fields to update, and replacement values.")]
public class UpdateProductInput
{
    [GraphQLName("clientMutationId")]
    [GraphQLDescription("Client-provided identifier echoed from the mutation payload.")]
    public string? ClientMutationId { get; set; }

    [GraphQLName("id")]
    [GraphQLDescription("Identifier of the product or pricing option.")]
    public string Id { get; set; } = string.Empty;

    [GraphQLName("expectedProductVersionId")]
    [GraphQLDescription("Expected latest version identifier used to reject updates based on stale product data.")]
    public string? ExpectedProductVersionId { get; set; }

    [GraphQLName("fieldsToUpdate")]
    [GraphQLDescription("Fields to update on the product.")]
    public HashSet<ProductPatchField> FieldsToUpdate { get; set; } = [];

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
