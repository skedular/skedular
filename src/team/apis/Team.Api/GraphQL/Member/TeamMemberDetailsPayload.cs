using HotChocolate;

namespace Team.Api.GraphQL.Member;

[GraphQLName("TeamMemberDetailsPayload")]
[GraphQLDescription("Result of updating a team member's role.")]
public class TeamMemberDetailsPayload
{
    [GraphQLName("clientMutationId")]
    [GraphQLDescription("Client-provided identifier echoed from the mutation input.")]
    public string? ClientMutationId { get; set; }

    [GraphQLName("member")]
    [GraphQLDescription("The team member after the role change.")]
    public TeamMemberDetails? Member { get; set; }
}
