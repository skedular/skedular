using HotChocolate;
using HotChocolate.Types.Pagination;

namespace Booking.Api.GraphQL.MarketplacePurchaseHistory;

[GraphQLName("MarketplacePurchaseHistoryEdge")]
[GraphQLDescription("Paginated marketplace purchase history item with its cursor.")]
public sealed class MarketplacePurchaseHistoryEdge(MarketplacePurchaseHistoryDetails node, string cursor)
    : Edge<MarketplacePurchaseHistoryDetails>(node, cursor);
