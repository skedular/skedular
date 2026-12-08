using HotChocolate;

namespace Organization.Api.GraphQL.Invitation;

[GraphQLName("InvitationsToJoinOrganizationPayload")]
[GraphQLDescription("Result returned by invitations to join organization mutations, including any operation errors.")]
public class InvitationsToJoinOrganizationPayload
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Invites customers to join organization for the invitations to join organization payload.")]
    [GraphQLName("invitesCustomersToJoinOrganization")]
    public IEnumerable<InviteCustomerToJoinOrganizationDetails> InvitesCustomersToJoinOrganization { get; set; } = [];
}
