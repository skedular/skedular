using Api.Shared.Services.Models;
using HotChocolate;

namespace Marketplace.Api.GraphQL.Product;

[GraphQLName("ProductPricingCancellationTypeDetails")]
[GraphQLDescription("A cancellation policy type and its display label.")]
public class ProductPricingCancellationTypeDetails
{
    [GraphQLName("type")]
    [GraphQLDescription("Cancellation policy identifier.")]
    public ProductPricingCancellationPolicyType Type { get; set; }

    [GraphQLName("name")]
    [GraphQLDescription("Human-readable cancellation policy label.")]
    public string Name { get; set; } = string.Empty;
}
