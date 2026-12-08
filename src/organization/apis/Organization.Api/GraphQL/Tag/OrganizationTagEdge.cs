using HotChocolate;
using HotChocolate.Types.Pagination;

namespace Organization.Api.GraphQL.Tag;

[GraphQLName("OrganizationTagEdge")]
[GraphQLDescription("Paginated organization tag item with its cursor.")]
public class OrganizationTagEdge(OrganizationTagDetails node, string cursor) : Edge<OrganizationTagDetails>(node, cursor);
