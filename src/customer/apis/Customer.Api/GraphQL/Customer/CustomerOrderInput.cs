using Customer.Shared.Models;
using Enterprise.Shared.Pagination;
using HotChocolate;

namespace Customer.Api.GraphQL.Customer;

[GraphQLName("CustomerOrderInput")]
[GraphQLDescription("A customer field and direction to use when ordering search results.")]
public class CustomerOrderInput
{
    [GraphQLName("direction")]
    [GraphQLDescription("The sort direction for the selected customer field.")]
    public OrderDirection Direction { get; set; }

    [GraphQLName("field")]
    [GraphQLDescription("The customer field to use for sorting.")]
    public CustomerOrderField Field { get; set; }
}
