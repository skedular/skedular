using HotChocolate;

namespace Team.Api.GraphQL.Invitation;

[GraphQLName("InviteCustomersToJoinTeamPayload")]
[GraphQLDescription("Result of sending invitations for customers to join a team.")]
public class InviteCustomersToJoinTeamPayload
{
    [GraphQLName("clientMutationId")]
    [GraphQLDescription("Client-provided identifier echoed from the mutation input.")]
    public string? ClientMutationId { get; set; }

    [GraphQLName("invitesCustomersToJoinTeam")]
    [GraphQLDescription("Invitations created for the supplied email addresses.")]
    public IEnumerable<InviteCustomerToJoinTeamDetails> InvitesCustomersToJoinTeam { get; set; } = [];
}
