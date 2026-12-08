using Booking.Shared.Models;
using Enterprise.Shared.Pagination;
using HotChocolate;

namespace Booking.Api.GraphQL.MarketplacePurchaseHistory;

[GraphQLDescription("Input values for marketplace purchase history order operations.")]
public sealed class MarketplacePurchaseHistoryOrderInput
{
    [GraphQLDescription("Field by which to sort the results.")]
    public MarketplacePurchaseHistoryOrderField Field { get; set; } = MarketplacePurchaseHistoryOrderField.ActivityAt;

    [GraphQLDescription("Direction in which to sort the results.")]
    public OrderDirection Direction { get; set; } = OrderDirection.Descending;
}
