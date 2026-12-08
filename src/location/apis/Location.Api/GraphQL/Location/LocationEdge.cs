using HotChocolate;
using HotChocolate.Types.Pagination;

namespace Location.Api.GraphQL.Location;

[GraphQLName("LocationEdge")]
[GraphQLDescription("A cursor-bearing edge containing a location.")]
public class LocationEdge(LocationDetails node, string cursor) : Edge<LocationDetails>(node, cursor);
