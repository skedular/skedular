using HotChocolate;
using HotChocolate.Types.Pagination;

namespace Organization.Api.GraphQL.Member;

[GraphQLName("OrganizationMemberEdge")]
[GraphQLDescription("Paginated organization member item with its cursor.")]
public class OrganizationMemberEdge(OrganizationMemberDetails node, string cursor) : Edge<OrganizationMemberDetails>(node, cursor);
