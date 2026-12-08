using HotChocolate;

namespace Marketplace.Api.GraphQL.Product;

[GraphQLName("DeleteProductsInput")]
[GraphQLDescription("Product identifiers to delete.")]
public class DeleteProductsInput
{
    [GraphQLName("clientMutationId")]
    [GraphQLDescription("Client-provided identifier echoed from the mutation payload.")]
    public string? ClientMutationId { get; set; }

    [GraphQLName("ids")]
    [GraphQLDescription("Product identifiers to apply the operation to.")]
    public IEnumerable<string> Ids { get; set; } = [];
}
