using HotChocolate;
using HotChocolate.Types.Pagination;

namespace Booking.Api.GraphQL.MarketplaceBookingSubscription;

[GraphQLName("MarketplaceBookingSubscriptionEdge")]
[GraphQLDescription("Paginated marketplace booking subscription item with its cursor.")]
public class MarketplaceBookingSubscriptionEdge(MarketplaceBookingSubscriptionDetails node, string cursor)
    : Edge<MarketplaceBookingSubscriptionDetails>(node, cursor);
