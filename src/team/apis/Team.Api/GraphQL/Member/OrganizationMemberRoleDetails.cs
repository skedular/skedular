using Api.Shared.Services.Models;
using HotChocolate;

namespace Team.Api.GraphQL.Member;

[GraphQLName("TeamMemberRoleDetails")]
[GraphQLDescription("A team member role and its display label.")]
public class TeamMemberRoleDetails
{
    [GraphQLName("type")]
    [GraphQLDescription("Role value used when assigning team permissions.")]
    public TeamMemberRole Type { get; set; }

    [GraphQLName("name")]
    [GraphQLDescription("Human-readable label for the role.")]
    public string Name { get; set; } = string.Empty;
}
