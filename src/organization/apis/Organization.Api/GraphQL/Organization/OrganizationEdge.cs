using HotChocolate;
using HotChocolate.Types.Pagination;

namespace Organization.Api.GraphQL.Organization;

[GraphQLName("OrganizationEdge")]
[GraphQLDescription("Paginated organization item with its cursor.")]
public class OrganizationEdge(OrganizationDetails node, string cursor) : Edge<OrganizationDetails>(node, cursor);
