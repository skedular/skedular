using Enterprise.Shared.GraphQL.Types;
using HotChocolate;
using HotChocolate.Types.Composite;

namespace Location.Api.GraphQL.Location;

[GraphQLName("ProductDetails")]
[EntityKey("id")]
[GraphQLDescription("Product information associated with a Marketplace location.")]
public class ProductDetails(string id) : Node(id);
