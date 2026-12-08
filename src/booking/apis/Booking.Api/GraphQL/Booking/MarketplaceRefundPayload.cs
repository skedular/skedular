using HotChocolate;

namespace Booking.Api.GraphQL.Booking;

[GraphQLName("MarketplaceRefundPayload")]
[GraphQLDescription("Result returned by marketplace refund mutations, including any operation errors.")]
public class MarketplaceRefundPayload
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Marketplace refund for the marketplace refund payload.")]
    [GraphQLName("marketplaceRefund")]
    public MarketplaceRefundDetails MarketplaceRefund { get; set; } = new();
}
