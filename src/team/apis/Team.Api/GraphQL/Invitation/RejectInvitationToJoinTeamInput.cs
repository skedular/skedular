using HotChocolate;

namespace Team.Api.GraphQL.Invitation;

[GraphQLName("RejectInvitationToJoinTeamInput")]
[GraphQLDescription("Identifies the invitation the current customer wants to reject.")]
public class RejectInvitationToJoinTeamInput
{
    [GraphQLName("clientMutationId")]
    [GraphQLDescription("Optional client-provided identifier echoed in the mutation payload.")]
    public string? ClientMutationId { get; set; }

    [GraphQLName("id")]
    [GraphQLDescription("Identifier of the team or invitation affected by this operation.")]
    public string Id { get; set; } = string.Empty;
}
