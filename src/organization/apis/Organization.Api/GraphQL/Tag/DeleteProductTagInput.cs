using HotChocolate;

namespace Organization.Api.GraphQL.Tag;

[GraphQLName("DeleteProductTagInput")]
[GraphQLDescription("Input values for delete product tag operations.")]
public class DeleteProductTagInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Stable identifier for this record.")]
    [GraphQLName("id")]
    public string Id { get; set; } = string.Empty;
}
