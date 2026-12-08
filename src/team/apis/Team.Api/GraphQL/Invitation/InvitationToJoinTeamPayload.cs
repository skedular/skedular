using HotChocolate;

namespace Team.Api.GraphQL.Invitation;

[GraphQLName("InvitationToJoinTeamPayload")]
[GraphQLDescription("Result of accepting, rejecting, or canceling an invitation to join a team.")]
public class InvitationToJoinTeamPayload
{
    [GraphQLName("clientMutationId")]
    [GraphQLDescription("Client-provided identifier echoed from the mutation input.")]
    public string? ClientMutationId { get; set; }

    [GraphQLName("inviteCustomerToJoinTeam")]
    [GraphQLDescription("The invitation affected by the mutation.")]
    public InviteCustomerToJoinTeamDetails InviteCustomerToJoinTeam { get; set; } = new();
}
