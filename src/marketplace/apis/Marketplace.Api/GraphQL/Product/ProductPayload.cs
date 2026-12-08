using HotChocolate;

namespace Marketplace.Api.GraphQL.Product;

[GraphQLName("ProductPayload")]
[GraphQLDescription("Result containing the product created, updated, duplicated, or deleted.")]
public class ProductPayload
{
    [GraphQLName("clientMutationId")]
    [GraphQLDescription("Client-provided identifier echoed from the mutation payload.")]
    public string? ClientMutationId { get; set; }

    [GraphQLName("product")]
    [GraphQLDescription("Product affected by the mutation.")]
    public ProductDetails Product { get; set; } = new();
}
