using HotChocolate;

namespace Organization.Api.GraphQL.Invitation;

[GraphQLName("InvitationToJoinOrganizationPayload")]
[GraphQLDescription("Result returned by invitation to join organization mutations, including any operation errors.")]
public class InvitationToJoinOrganizationPayload
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Invite customer to join organization for the invitation to join organization payload.")]
    [GraphQLName("inviteCustomerToJoinOrganization")]
    public InviteCustomerToJoinOrganizationDetails InviteCustomerToJoinOrganization { get; set; } = new();
}
