using HotChocolate;

namespace Marketplace.Api.GraphQL.Product;

[GraphQLName("DuplicateProductInput")]
public class DuplicateProductInput
{
    public string? ClientMutationId { get; set; }
    public string Id { get; set; } = string.Empty;
}
