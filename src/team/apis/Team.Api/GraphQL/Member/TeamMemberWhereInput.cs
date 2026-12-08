using HotChocolate;

namespace Team.Api.GraphQL.Member;

[GraphQLName("TeamMemberWhereInput")]
[GraphQLDescription("Filters for members of a team.")]
public class TeamMemberWhereInput
{
    [GraphQLName("nameContains")]
    [GraphQLDescription("Optional text used to match team or member names.")]
    public string? NameContains { get; set; }
}
