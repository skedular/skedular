using HotChocolate;

// ReSharper disable ClassNeverInstantiated.Global

namespace Team.Api.GraphQL.Invitation;

[GraphQLName("AcceptInvitationToJoinTeamInput")]
[GraphQLDescription("Identifies the invitation the current customer wants to accept.")]
public class AcceptInvitationToJoinTeamInput
{
    [GraphQLName("clientMutationId")]
    [GraphQLDescription("Optional client-provided identifier echoed in the mutation payload.")]
    public string? ClientMutationId { get; set; }

    [GraphQLName("id")]
    [GraphQLDescription("Identifier of the team or invitation affected by this operation.")]
    public string Id { get; set; } = string.Empty;
}
