using HotChocolate;

namespace Booking.Api.GraphQL.Booking;

[GraphQLName("CreatePartialMarketplaceRefundInput")]
[GraphQLDescription("Input values for create partial marketplace refund operations.")]
public class CreatePartialMarketplaceRefundInput
{
    [GraphQLDescription("Identifiers for the related allocation record.")]
    public string AllocationId { get; set; } = string.Empty;

    [GraphQLDescription("Amount value to set on the create partial marketplace refund request.")]
    public decimal Amount { get; set; }

    [GraphQLDescription("Explanation for the requested change or decision.")]
    public string Reason { get; set; } = string.Empty;

    [GraphQLDescription("Idempotency key value to set on the create partial marketplace refund request.")]
    public string IdempotencyKey { get; set; } = string.Empty;

    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    public string? ClientMutationId { get; set; }
}
