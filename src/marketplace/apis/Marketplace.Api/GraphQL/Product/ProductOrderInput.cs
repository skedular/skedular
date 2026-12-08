using Enterprise.Shared.Pagination;
using HotChocolate;
using Marketplace.Shared.Models;

namespace Marketplace.Api.GraphQL.Product;

[GraphQLName("ProductOrderInput")]
[GraphQLDescription("Sort direction and field for product results.")]
public class ProductOrderInput
{
    [GraphQLName("direction")]
    [GraphQLDescription("Sort direction for the selected field.")]
    public OrderDirection Direction { get; set; }

    [GraphQLName("field")]
    [GraphQLDescription("Field by which to sort the results.")]
    public ProductOrderField Field { get; set; }
}
