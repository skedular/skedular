using HotChocolate;
using HotChocolate.Types.Pagination;

namespace Team.Api.GraphQL.Invitation;

[GraphQLName("TeamJoinInvitationEdge")]
[GraphQLDescription("A cursor-bearing edge containing an invitation to join a team.")]
public class TeamJoinInvitationEdge(InviteCustomerToJoinTeamDetails node, string cursor) : Edge<InviteCustomerToJoinTeamDetails>(node, cursor);
