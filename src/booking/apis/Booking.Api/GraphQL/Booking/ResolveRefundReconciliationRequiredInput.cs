using HotChocolate;

namespace Booking.Api.GraphQL.Booking;

[GraphQLName("ResolveRefundReconciliationRequiredInput")]
[GraphQLDescription("Input values for resolve refund reconciliation required operations.")]
public class ResolveRefundReconciliationRequiredInput
{
    [GraphQLDescription("Stable identifier for this operation.")]
    public string Id { get; set; } = string.Empty;

    [GraphQLDescription("Completed value to set on the resolve refund reconciliation required request.")]
    public bool Completed { get; set; }

    [GraphQLDescription("Explanation for the requested change or decision.")]
    public string Reason { get; set; } = string.Empty;

    [GraphQLDescription("Provider reference value to set on the resolve refund reconciliation required request.")]
    public string? ProviderReference { get; set; }

    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    public string? ClientMutationId { get; set; }
}
