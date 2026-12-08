using HotChocolate;
using HotChocolate.Types.Pagination;

namespace Organization.Api.GraphQL.Stripe;

[GraphQLName("OrganizationStripeConnectAccountEdge")]
[GraphQLDescription("Paginated organization stripe connect account item with its cursor.")]
public class OrganizationStripeConnectAccountEdge(OrganizationStripeConnectAccountDetails node, string cursor)
    : Edge<OrganizationStripeConnectAccountDetails>(node, cursor);
