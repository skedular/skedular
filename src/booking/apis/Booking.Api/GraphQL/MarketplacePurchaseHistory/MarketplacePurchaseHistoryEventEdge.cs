using HotChocolate;
using HotChocolate.Types.Pagination;

namespace Booking.Api.GraphQL.MarketplacePurchaseHistory;

[GraphQLName("MarketplacePurchaseHistoryEventEdge")]
[GraphQLDescription("Paginated marketplace purchase history event item with its cursor.")]
public sealed class MarketplacePurchaseHistoryEventEdge(
    MarketplacePurchaseHistoryEventDetails node,
    string cursor) : Edge<MarketplacePurchaseHistoryEventDetails>(node, cursor);
