using HotChocolate;

namespace Organization.Api.GraphQL.Member;

[GraphQLName("RemoveOrganizationMembersInput")]
[GraphQLDescription("Input values for remove organization members operations.")]
public class RemoveOrganizationMembersInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Identifiers of the records to include in the operation.")]
    [GraphQLName("ids")]
    public IEnumerable<string> Ids { get; set; } = [];
}
