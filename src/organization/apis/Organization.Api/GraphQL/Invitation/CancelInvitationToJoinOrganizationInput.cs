using HotChocolate;

namespace Organization.Api.GraphQL.Invitation;

[GraphQLName("CancelInvitationToJoinOrganizationInput")]
[GraphQLDescription("Input values for cancel invitation to join organization operations.")]
public class CancelInvitationToJoinOrganizationInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Stable identifier for this record.")]
    [GraphQLName("id")]
    public string Id { get; set; } = string.Empty;
}
