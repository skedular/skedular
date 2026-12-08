using Enterprise.Shared.Pagination;
using HotChocolate;
using Organization.Shared.Models;

namespace Organization.Api.GraphQL.Stripe;

[GraphQLName("OrganizationStripeConnectAccountOrderInput")]
[GraphQLDescription("Input values for organization stripe connect account order operations.")]
public class OrganizationStripeConnectAccountOrderInput
{
    [GraphQLDescription("Direction in which to sort the results.")]
    [GraphQLName("direction")]
    public OrderDirection Direction { get; set; }


    [GraphQLDescription("Field by which to sort the results.")]
    [GraphQLName("field")]
    public OrganizationStripeConnectAccountOrderField Field { get; set; }
}
