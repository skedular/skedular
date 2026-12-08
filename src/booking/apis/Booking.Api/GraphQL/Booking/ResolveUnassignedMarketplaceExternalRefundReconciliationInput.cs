using HotChocolate;

namespace Booking.Api.GraphQL.Booking;

[GraphQLDescription("Input values for resolve unassigned marketplace external refund reconciliation operations.")]
public sealed class ResolveUnassignedMarketplaceExternalRefundReconciliationInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Provider value to set on the resolve unassigned marketplace external refund reconciliation request.")]
    [GraphQLName("provider")]
    public required string Provider { get; set; }


    [GraphQLDescription("Identifiers for the related external refund record.")]
    [GraphQLName("externalRefundId")]
    public required string ExternalRefundId { get; set; }


    [GraphQLDescription("Lifecycle status used to filter or update the record.")]
    [GraphQLName("status")]
    public required string Status { get; set; }


    [GraphQLDescription("Explanation for the requested change or decision.")]
    [GraphQLName("reason")]
    public required string Reason { get; set; }
}
