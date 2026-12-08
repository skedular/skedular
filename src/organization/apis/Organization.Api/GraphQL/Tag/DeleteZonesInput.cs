using HotChocolate;

namespace Organization.Api.GraphQL.Tag;

[GraphQLName("DeleteZonesInput")]
[GraphQLDescription("Input values for delete zones operations.")]
public class DeleteZonesInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Identifiers of the records to include in the operation.")]
    [GraphQLName("ids")]
    public IEnumerable<string> Ids { get; set; } = [];
}
