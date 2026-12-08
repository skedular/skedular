using HotChocolate;

namespace Team.Api.GraphQL.Member;

[GraphQLName("TeamMembersDetailsPayload")]
[GraphQLDescription("Result containing the team memberships affected by a bulk mutation.")]
public class TeamMembersDetailsPayload
{
    [GraphQLName("clientMutationId")]
    [GraphQLDescription("Client-provided identifier echoed from the mutation input.")]
    public string? ClientMutationId { get; set; }

    [GraphQLName("members")]
    [GraphQLDescription("Team members affected by the mutation.")]
    public IEnumerable<TeamMemberDetails> Members { get; set; } = [];
}
