using Booking.Shared.Models;
using HotChocolate;

namespace Booking.Api.GraphQL.Booking;

[GraphQLName("MarketplaceRefundKindDetails")]
[GraphQLDescription("Detailed information about marketplace refund kind.")]
public class MarketplaceRefundKindDetails
{
    [GraphQLDescription("Classification used to distinguish this marketplace refund kind.")]
    public MarketplaceRefundKind Type { get; set; }

    [GraphQLDescription("Display name shown for the marketplace refund kind.")]
    public string Name { get; set; } = string.Empty;
}
