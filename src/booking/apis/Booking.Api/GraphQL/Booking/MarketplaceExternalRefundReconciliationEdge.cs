using HotChocolate;
using HotChocolate.Types.Pagination;

namespace Booking.Api.GraphQL.Booking;

[GraphQLName("MarketplaceExternalRefundReconciliationEdge")]
[GraphQLDescription("Paginated marketplace external refund reconciliation item with its cursor.")]
public class MarketplaceExternalRefundReconciliationEdge(
    MarketplaceExternalRefundReconciliationDetails node,
    string cursor) : Edge<MarketplaceExternalRefundReconciliationDetails>(node, cursor);
