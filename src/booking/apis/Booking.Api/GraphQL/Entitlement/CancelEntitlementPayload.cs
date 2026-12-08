using HotChocolate;

namespace Booking.Api.GraphQL.Entitlement;

[GraphQLName("CancelEntitlementPayload")]
[GraphQLDescription("Result returned by cancel entitlement mutations, including any operation errors.")]
public sealed class CancelEntitlementPayload
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    public string? ClientMutationId { get; set; }

    [GraphQLDescription("Entitlement for the cancel entitlement payload.")]
    public EntitlementDetails? Entitlement { get; set; }

    [GraphQLDescription("Error details returned for the cancel entitlement payload operation.")]
    public string? Error { get; set; }
}
