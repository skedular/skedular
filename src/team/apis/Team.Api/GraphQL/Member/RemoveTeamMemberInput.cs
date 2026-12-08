using HotChocolate;

namespace Team.Api.GraphQL.Member;

[GraphQLName("RemoveTeamMemberInput")]
[GraphQLDescription("Identifies the team membership to remove.")]
public class RemoveTeamMemberInput
{
    [GraphQLName("clientMutationId")]
    [GraphQLDescription("Optional client-provided identifier echoed in the mutation payload.")]
    public string? ClientMutationId { get; set; }

    [GraphQLName("id")]
    [GraphQLDescription("Identifier of the team or invitation affected by this operation.")]
    public string Id { get; set; } = string.Empty;
}
