using HotChocolate;

namespace Team.Api.GraphQL.Invitation;

[GraphQLName("InviteCustomersToJoinTeamInput")]
[GraphQLDescription("Team identifier and email addresses for invitations to send.")]
public class InviteCustomersToJoinTeamInput
{
    [GraphQLName("clientMutationId")]
    [GraphQLDescription("Optional client-provided identifier echoed in the mutation payload.")]
    public string? ClientMutationId { get; set; }

    [GraphQLName("teamId")]
    [GraphQLDescription("Identifier of the team associated with the invitation.")]
    public string TeamId { get; set; } = string.Empty;

    [GraphQLName("emails")]
    [GraphQLDescription("Email addresses to invite to join the team.")]
    public IEnumerable<string> Emails { get; set; } = [];
}
