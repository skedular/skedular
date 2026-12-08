using HotChocolate;
using HotChocolate.Types;
using Organization.Api.Mappers;
using Organization.Api.Services;

namespace Organization.Api.GraphQL.Invitation;

[MutationType]
[GraphQLDescription("Organization GraphQL mutation operations.")]
public class RootMutation(IGraphQlMapper graphQlMapper)
{
    [UseResolverScope]
    [GraphQLDescription("Sends an invitation to customers to join organization and returns the updated result with any validation errors.")]
    public async Task<InvitationsToJoinOrganizationPayload> InviteCustomersToJoinOrganizationAsync(
        [GraphQLDescription("Input values for the inviteCustomersToJoinOrganization operation.")]
        InviteCustomersToJoinOrganizationInput input,
        [Service]
        IInvitationService invitationService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            InvitesCustomersToJoinOrganization =
            [
                .. graphQlMapper.MapTo(
                    await invitationService.InviteMembersByEmailsAsync(
                        input.OrganizationId,
                        input.OrganizationCustomDomain,
                        [.. input.Emails],
                        cancellationToken)),
            ],
        };

    [UseResolverScope]
    [GraphQLDescription("Accepts invitation to join organization and returns the updated result with any validation errors.")]
    public async Task<InvitationToJoinOrganizationPayload> AcceptInvitationToJoinOrganizationAsync(
        [GraphQLDescription("Input values for the acceptInvitationToJoinOrganization operation.")]
        AcceptInvitationToJoinOrganizationInput input,
        [Service]
        IInvitationService invitationService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            InviteCustomerToJoinOrganization =
                graphQlMapper.MapTo(await invitationService.AcceptInvitationToJoinAsync(input.Id, cancellationToken)),
        };

    [UseResolverScope]
    [GraphQLDescription("Rejects invitation to join organization and returns the updated result with any validation errors.")]
    public async Task<InvitationToJoinOrganizationPayload> RejectInvitationToJoinOrganizationAsync(
        [GraphQLDescription("Input values for the rejectInvitationToJoinOrganization operation.")]
        RejectInvitationToJoinOrganizationInput input,
        [Service]
        IInvitationService invitationService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            InviteCustomerToJoinOrganization =
                graphQlMapper.MapTo(await invitationService.RejectInvitationToJoinAsync(input.Id, cancellationToken)),
        };

    [UseResolverScope]
    [GraphQLDescription("Cancels invitation to join organization and returns the updated result with any validation errors.")]
    public async Task<InvitationToJoinOrganizationPayload> CancelInvitationToJoinOrganizationAsync(
        [GraphQLDescription("Input values for the cancelInvitationToJoinOrganization operation.")]
        CancelInvitationToJoinOrganizationInput input,
        [Service]
        IInvitationService invitationService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            InviteCustomerToJoinOrganization =
                graphQlMapper.MapTo(await invitationService.CancelInvitationToJoinAsync(input.Id, cancellationToken)),
        };
}
