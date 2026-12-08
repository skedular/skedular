using HotChocolate;

namespace Marketplace.Api.GraphQL.Product;

[GraphQLName("ActivateProductsInput")]
[GraphQLDescription("Product identifiers to activate.")]
public class ActivateProductsInput
{
    [GraphQLName("clientMutationId")]
    [GraphQLDescription("Client-provided identifier echoed from the mutation payload.")]
    public string? ClientMutationId { get; set; }

    [GraphQLName("ids")]
    [GraphQLDescription("Product identifiers to apply the operation to.")]
    public IEnumerable<string> Ids { get; set; } = [];
}
