using HotChocolate;
using HotChocolate.Types.Pagination;

namespace Team.Api.GraphQL.Member;

[GraphQLName("TeamMemberEdge")]
[GraphQLDescription("A cursor-bearing edge containing a team member.")]
public class TeamMemberEdge(TeamMemberDetails node, string cursor) : Edge<TeamMemberDetails>(node, cursor);
