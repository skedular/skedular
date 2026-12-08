using HotChocolate;
using HotChocolate.Types.Pagination;

namespace Marketplace.Api.GraphQL.Product;

[GraphQLName("ProductEdge")]
[GraphQLDescription("A cursor-bearing edge containing a product.")]
public class ProductEdge(ProductDetails node, string cursor) : Edge<ProductDetails>(node, cursor);
