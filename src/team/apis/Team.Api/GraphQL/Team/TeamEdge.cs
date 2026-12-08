using HotChocolate;
using HotChocolate.Types.Pagination;

namespace Team.Api.GraphQL.Team;

[GraphQLName("TeamEdge")]
[GraphQLDescription("A cursor-bearing edge containing a team.")]
public class TeamEdge(TeamDetails node, string cursor) : Edge<TeamDetails>(node, cursor);
