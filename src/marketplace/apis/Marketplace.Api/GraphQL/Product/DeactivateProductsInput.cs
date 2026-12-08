using HotChocolate;

namespace Marketplace.Api.GraphQL.Product;

[GraphQLName("DeactivateProductsInput")]
[GraphQLDescription("Product identifiers to deactivate.")]
public class DeactivateProductsInput
{
    [GraphQLName("clientMutationId")]
    [GraphQLDescription("Client-provided identifier echoed from the mutation payload.")]
    public string? ClientMutationId { get; set; }

    [GraphQLName("ids")]
    [GraphQLDescription("Product identifiers to apply the operation to.")]
    public IEnumerable<string> Ids { get; set; } = [];
}
