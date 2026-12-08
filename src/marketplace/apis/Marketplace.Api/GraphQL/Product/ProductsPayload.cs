using HotChocolate;

namespace Marketplace.Api.GraphQL.Product;

[GraphQLName("ProductsPayload")]
[GraphQLDescription("Result containing products affected by a bulk mutation.")]
public class ProductsPayload
{
    [GraphQLName("clientMutationId")]
    [GraphQLDescription("Client-provided identifier echoed from the mutation payload.")]
    public string? ClientMutationId { get; set; }

    [GraphQLName("products")]
    [GraphQLDescription("Products affected by the bulk mutation.")]
    public IEnumerable<ProductDetails> Products { get; set; } = [];
}
