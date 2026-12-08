using HotChocolate;

namespace Location.Api.GraphQL.Resource;

[GraphQLName("ActivateResourcesInput")]
[GraphQLDescription("Input values for activate resources operations.")]
public class ActivateResourcesInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Identifiers of the records to include in the operation.")]
    [GraphQLName("ids")]
    public IEnumerable<string> Ids { get; set; } = [];
}
