using HotChocolate;

namespace Booking.Api.GraphQL.Booking;

[GraphQLName("CancelMarketplaceRefundInput")]
[GraphQLDescription("Input values for cancel marketplace refund operations.")]
public class CancelMarketplaceRefundInput
{
    [GraphQLDescription("Stable identifier for this operation.")]
    public string Id { get; set; } = string.Empty;

    [GraphQLDescription("Explanation for the requested change or decision.")]
    public string Reason { get; set; } = string.Empty;

    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    public string? ClientMutationId { get; set; }
}
