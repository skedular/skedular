using HotChocolate;
using HotChocolate.Types.Pagination;

namespace Customer.Api.GraphQL.Customer;

[GraphQLName("CustomerEdge")]
[GraphQLDescription("A customer record paired with its pagination cursor.")]
public class CustomerEdge(CustomerDetails node, string cursor) : Edge<CustomerDetails>(node, cursor);
