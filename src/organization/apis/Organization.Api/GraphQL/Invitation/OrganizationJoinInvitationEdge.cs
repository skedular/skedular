using HotChocolate;
using HotChocolate.Types.Pagination;

namespace Organization.Api.GraphQL.Invitation;

[GraphQLName("OrganizationJoinInvitationEdge")]
[GraphQLDescription("Paginated organization join invitation item with its cursor.")]
public class OrganizationJoinInvitationEdge(InviteCustomerToJoinOrganizationDetails node, string cursor)
    : Edge<InviteCustomerToJoinOrganizationDetails>(node, cursor);
