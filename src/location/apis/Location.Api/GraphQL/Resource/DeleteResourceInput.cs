using HotChocolate;

namespace Location.Api.GraphQL.Resource;

[GraphQLName("DeleteResourceInput")]
[GraphQLDescription("Input values for delete resource operations.")]
public class DeleteResourceInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Stable identifier for this record.")]
    [GraphQLName("id")]
    public string Id { get; set; } = string.Empty;
}
