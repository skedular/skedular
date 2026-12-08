using HotChocolate;

namespace Marketplace.Api.GraphQL.Product;

[GraphQLName("DuplicateProductInput")]
[GraphQLDescription("Identifier of the product to duplicate and details for the new copy.")]
public class DuplicateProductInput
{
    [GraphQLDescription("Client-provided identifier echoed from the mutation payload.")]
    public string? ClientMutationId { get; set; }

    [GraphQLDescription("Identifier of the product to duplicate.")]
    public string Id { get; set; } = string.Empty;
}
