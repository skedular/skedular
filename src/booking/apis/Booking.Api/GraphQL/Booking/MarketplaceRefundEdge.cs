using HotChocolate;
using HotChocolate.Types.Pagination;

namespace Booking.Api.GraphQL.Booking;

[GraphQLName("MarketplaceRefundEdge")]
[GraphQLDescription("Paginated marketplace refund item with its cursor.")]
public sealed class MarketplaceRefundEdge(MarketplaceRefundDetails node, string cursor)
    : Edge<MarketplaceRefundDetails>(node, cursor);
