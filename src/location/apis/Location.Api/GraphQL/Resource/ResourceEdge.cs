using HotChocolate;
using HotChocolate.Types.Pagination;

namespace Location.Api.GraphQL.Resource;

[GraphQLName("ResourceEdge")]
[GraphQLDescription("A cursor-bearing edge containing a resource.")]
public class ResourceEdge(ResourceDetails node, string cursor) : Edge<ResourceDetails>(node, cursor);
