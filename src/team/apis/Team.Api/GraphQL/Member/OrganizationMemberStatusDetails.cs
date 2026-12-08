using Api.Shared.Services.Models;
using HotChocolate;

namespace Team.Api.GraphQL.Member;

[GraphQLName("TeamMemberStatusDetails")]
[GraphQLDescription("A team membership status and its display label.")]
public class TeamMemberStatusDetails
{
    [GraphQLName("type")]
    [GraphQLDescription("Status value used to describe a team membership.")]
    public TeamMemberStatus Type { get; set; }

    [GraphQLName("name")]
    [GraphQLDescription("Human-readable label for the membership status.")]
    public string Name { get; set; } = string.Empty;
}
