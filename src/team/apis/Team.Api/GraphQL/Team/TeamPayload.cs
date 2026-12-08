using HotChocolate;

namespace Team.Api.GraphQL.Team;

[GraphQLName("TeamPayload")]
[GraphQLDescription("Result containing the team created, updated, or deleted by the mutation.")]
public class TeamPayload
{
    [GraphQLName("clientMutationId")]
    [GraphQLDescription("Client-provided identifier echoed from the mutation input.")]
    public string? ClientMutationId { get; set; }

    [GraphQLName("team")]
    [GraphQLDescription("Team affected by the mutation.")]
    public TeamDetails Team { get; set; } = new();
}
