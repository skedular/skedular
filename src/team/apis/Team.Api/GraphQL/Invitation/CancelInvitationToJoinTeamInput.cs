using HotChocolate;

namespace Team.Api.GraphQL.Invitation;

[GraphQLName("CancelInvitationToJoinTeamInput")]
[GraphQLDescription("Identifies the pending team invitation to cancel.")]
public class CancelInvitationToJoinTeamInput
{
    [GraphQLName("clientMutationId")]
    [GraphQLDescription("Optional client-provided identifier echoed in the mutation payload.")]
    public string? ClientMutationId { get; set; }

    [GraphQLName("id")]
    [GraphQLDescription("Identifier of the team or invitation affected by this operation.")]
    public string Id { get; set; } = string.Empty;
}
