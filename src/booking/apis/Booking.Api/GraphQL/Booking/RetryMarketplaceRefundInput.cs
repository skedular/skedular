using HotChocolate;

namespace Booking.Api.GraphQL.Booking;

[GraphQLName("RetryMarketplaceRefundInput")]
[GraphQLDescription("Input values for retry marketplace refund operations.")]
public class RetryMarketplaceRefundInput
{
    [GraphQLDescription("Stable identifier for this operation.")]
    public string Id { get; set; } = string.Empty;

    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    public string? ClientMutationId { get; set; }
}
