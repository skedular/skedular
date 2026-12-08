using HotChocolate;

namespace Location.Api.GraphQL.Resource;

[GraphQLName("DeactivateResourcesInput")]
[GraphQLDescription("Input values for deactivate resources operations.")]
public class DeactivateResourcesInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Identifiers of the records to include in the operation.")]
    [GraphQLName("ids")]
    public IEnumerable<string> Ids { get; set; } = [];
}
