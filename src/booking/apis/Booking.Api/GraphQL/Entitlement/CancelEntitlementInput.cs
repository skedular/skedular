using HotChocolate;

namespace Booking.Api.GraphQL.Entitlement;

[GraphQLName("CancelEntitlementInput")]
[GraphQLDescription("Input values for cancel entitlement operations.")]
public sealed class CancelEntitlementInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    public string? ClientMutationId { get; set; }

    [GraphQLDescription("Identifiers for the related entitlement record.")]
    public string EntitlementId { get; set; } = string.Empty;

    [GraphQLDescription("Explanation for the requested change or decision.")]
    public string Reason { get; set; } = string.Empty;
}
