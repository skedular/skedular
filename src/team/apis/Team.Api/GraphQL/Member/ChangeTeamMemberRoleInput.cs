using Api.Shared.Services.Models;
using HotChocolate;

namespace Team.Api.GraphQL.Member;

[GraphQLName("ChangeTeamMemberRoleInput")]
[GraphQLDescription("Identifies the team member and the role to assign.")]
public class ChangeTeamMemberRoleInput
{
    [GraphQLName("clientMutationId")]
    [GraphQLDescription("Optional client-provided identifier echoed in the mutation payload.")]
    public string? ClientMutationId { get; set; }

    [GraphQLName("id")]
    [GraphQLDescription("Identifier of the team or invitation affected by this operation.")]
    public string Id { get; set; } = string.Empty;

    [GraphQLName("role")]
    [GraphQLDescription("Role assigned to the team member.")]
    public TeamMemberRole Role { get; set; }
}
