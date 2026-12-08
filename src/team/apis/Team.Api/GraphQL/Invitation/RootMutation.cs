using HotChocolate;
using HotChocolate.Types;
using Team.Api.Mappers;
using Team.Api.Services;

namespace Team.Api.GraphQL.Invitation;

[MutationType]
[GraphQLDescription("Operations that manage teams, team membership, and invitations.")]
public class RootMutation(IGraphQlMapper graphQlMapper, ILogger<RootMutation> logger)
{
    [GraphQLDescription("Sends invitations for the supplied email addresses to join a team.")]
    [UseResolverScope]
    public async Task<InviteCustomersToJoinTeamPayload> InviteCustomersToJoinTeamAsync(
        [GraphQLDescription("Team and email addresses for the invitations to create.")]
        InviteCustomersToJoinTeamInput input,
        [Service]
        IInvitationService invitationService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            InvitesCustomersToJoinTeam =
            [
                .. graphQlMapper.MapTo(
                    await invitationService.InviteMembersByEmailsAsync(input.TeamId, [.. input.Emails], cancellationToken)),
            ],
        };

    [GraphQLDescription("Accepts an invitation for the current customer to join a team.")]
    [UseResolverScope]
    public async Task<InvitationToJoinTeamPayload> AcceptInvitationToJoinTeamAsync(
        [GraphQLDescription("Identifier of the invitation to accept.")]
        AcceptInvitationToJoinTeamInput input,
        [Service]
        IInvitationService invitationService,
        CancellationToken cancellationToken)
    {
        logger.LogInformation("Starting {OperationName}", nameof(AcceptInvitationToJoinTeamAsync));
        var invitation = await invitationService.AcceptInvitationToJoinAsync(input.Id, cancellationToken);
        logger.LogInformation("Completed {OperationName}", nameof(AcceptInvitationToJoinTeamAsync));

        return new InvitationToJoinTeamPayload
        {
            ClientMutationId = input.ClientMutationId,
            InviteCustomerToJoinTeam = graphQlMapper.MapTo(invitation),
        };
    }

    [GraphQLDescription("Rejects an invitation for the current customer to join a team.")]
    [UseResolverScope]
    public async Task<InvitationToJoinTeamPayload> RejectInvitationToJoinTeamAsync(
        [GraphQLDescription("Identifier of the invitation to reject.")]
        RejectInvitationToJoinTeamInput input,
        [Service]
        IInvitationService invitationService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            InviteCustomerToJoinTeam = graphQlMapper.MapTo(await invitationService.RejectInvitationToJoinAsync(input.Id, cancellationToken)),
        };

    [GraphQLDescription("Cancels a pending invitation to join a team.")]
    [UseResolverScope]
    public async Task<InvitationToJoinTeamPayload> CancelInvitationToJoinTeamAsync(
        [GraphQLDescription("Identifier of the pending invitation to cancel.")]
        CancelInvitationToJoinTeamInput input,
        [Service]
        IInvitationService invitationService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            InviteCustomerToJoinTeam = graphQlMapper.MapTo(await invitationService.CancelInvitationToJoinAsync(input.Id, cancellationToken)),
        };
}
