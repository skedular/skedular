using Api.Shared.Services.Models;
using HotChocolate;

namespace Marketplace.Api.GraphQL.Product;

[GraphQLName("ProductPricingBillingModeDetails")]
[GraphQLDescription("A product pricing billing mode and its display label.")]
public class ProductPricingBillingModeDetails
{
    [GraphQLName("type")]
    [GraphQLDescription("Billing mode identifier.")]
    public ProductPricingBillingMode Type { get; set; }

    [GraphQLName("name")]
    [GraphQLDescription("Human-readable billing mode label.")]
    public string Name { get; set; } = string.Empty;
}
