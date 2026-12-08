using HotChocolate;

namespace Booking.Api.GraphQL.Booking;

[GraphQLName("ApproveMarketplaceRefundInput")]
[GraphQLDescription("Input values for approve marketplace refund operations.")]
public class ApproveMarketplaceRefundInput
{
    [GraphQLDescription("Stable identifier for this operation.")]
    public string Id { get; set; } = string.Empty;

    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    public string? ClientMutationId { get; set; }
}
