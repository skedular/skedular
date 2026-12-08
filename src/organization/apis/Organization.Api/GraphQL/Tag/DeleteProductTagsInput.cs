using HotChocolate;

namespace Organization.Api.GraphQL.Tag;

[GraphQLName("DeleteProductTagsInput")]
[GraphQLDescription("Input values for delete product tags operations.")]
public class DeleteProductTagsInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Identifiers of the records to include in the operation.")]
    [GraphQLName("ids")]
    public IEnumerable<string> Ids { get; set; } = [];
}
