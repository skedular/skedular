using HotChocolate;

namespace Organization.Api.GraphQL.Tag;

[GraphQLName("DeleteCustomTagsInput")]
[GraphQLDescription("Input values for delete custom tags operations.")]
public class DeleteCustomTagsInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Identifiers of the records to include in the operation.")]
    [GraphQLName("ids")]
    public IEnumerable<string> Ids { get; set; } = [];
}
