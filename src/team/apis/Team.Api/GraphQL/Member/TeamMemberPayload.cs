using HotChocolate;

namespace Team.Api.GraphQL.Member;

[GraphQLName("TeamMemberPayload")]
[GraphQLDescription("Result containing the team member added or removed by the mutation.")]
public class TeamMemberPayload
{
    [GraphQLName("clientMutationId")]
    [GraphQLDescription("Client-provided identifier echoed from the mutation input.")]
    public string? ClientMutationId { get; set; }

    [GraphQLName("teamMember")]
    [GraphQLDescription("Team membership affected by the mutation.")]
    public TeamMemberDetails TeamMember { get; set; } = new();
}
