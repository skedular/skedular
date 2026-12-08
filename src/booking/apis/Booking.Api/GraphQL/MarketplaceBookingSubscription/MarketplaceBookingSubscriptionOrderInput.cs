using Booking.Shared.Models;
using Enterprise.Shared.Pagination;
using HotChocolate;

namespace Booking.Api.GraphQL.MarketplaceBookingSubscription;

[GraphQLName("MarketplaceBookingSubscriptionOrderInput")]
[GraphQLDescription("Input values for marketplace booking subscription order operations.")]
public class MarketplaceBookingSubscriptionOrderInput
{
    [GraphQLDescription("Direction in which to sort the results.")]
    [GraphQLName("direction")]
    public OrderDirection Direction { get; set; }


    [GraphQLDescription("Field by which to sort the results.")]
    [GraphQLName("field")]
    public MarketplaceBookingSubscriptionOrderField Field { get; set; }
}
