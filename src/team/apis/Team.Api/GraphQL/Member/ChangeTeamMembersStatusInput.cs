using Api.Shared.Services.Models;
using HotChocolate;

namespace Team.Api.GraphQL.Member;

[GraphQLName("ChangeTeamMembersStatusInput")]
[GraphQLDescription("Identifies the team memberships and status to apply.")]
public class ChangeTeamMembersStatusInput
{
    [GraphQLName("clientMutationId")]
    [GraphQLDescription("Optional client-provided identifier echoed in the mutation payload.")]
    public string? ClientMutationId { get; set; }

    [GraphQLName("ids")]
    [GraphQLDescription("Identifiers of the team memberships to update.")]
    public IEnumerable<string> Ids { get; set; } = [];

    [GraphQLName("status")]
    [GraphQLDescription("Membership or invitation status to apply or filter by.")]
    public TeamMemberStatus Status { get; set; }
}
