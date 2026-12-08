using Api.Shared.Services.Models;
using HotChocolate;

namespace Marketplace.Api.GraphQL.Product;

[GraphQLName("ProductPricingFulfillmentTypeDetails")]
[GraphQLDescription("A pricing fulfillment type and its display label.")]
public sealed class ProductPricingFulfillmentTypeDetails
{
    [GraphQLName("type")]
    [GraphQLDescription("Fulfillment type identifier.")]
    public ProductPricingFulfillmentType Type { get; set; }

    [GraphQLName("name")]
    [GraphQLDescription("Human-readable fulfillment type label.")]
    public string Name { get; set; } = string.Empty;
}
