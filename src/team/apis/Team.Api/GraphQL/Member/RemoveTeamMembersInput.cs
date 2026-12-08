using HotChocolate;

namespace Team.Api.GraphQL.Member;

[GraphQLName("RemoveTeamMembersInput")]
[GraphQLDescription("Identifies the team memberships to remove in one operation.")]
public class RemoveTeamMembersInput
{
    [GraphQLName("clientMutationId")]
    [GraphQLDescription("Optional client-provided identifier echoed in the mutation payload.")]
    public string? ClientMutationId { get; set; }

    [GraphQLName("ids")]
    [GraphQLDescription("Identifiers of the team memberships to update.")]
    public IEnumerable<string> Ids { get; set; } = [];
}
