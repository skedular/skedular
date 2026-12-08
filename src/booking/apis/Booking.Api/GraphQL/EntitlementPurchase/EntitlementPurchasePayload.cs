using HotChocolate;

namespace Booking.Api.GraphQL.EntitlementPurchase;

[GraphQLDescription("Result returned by entitlement purchase mutations, including any operation errors.")]
public sealed class EntitlementPurchasePayload
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    public string? ClientMutationId { get; set; }

    [GraphQLDescription("Purchase for the entitlement purchase payload.")]
    public EntitlementPurchaseDetails? Purchase { get; set; }

    [GraphQLDescription("Error details returned for the entitlement purchase payload operation.")]
    public string? Error { get; set; }

    [GraphQLDescription("Automatic payment recovery url for the entitlement purchase payload.")]
    public string? AutomaticPaymentRecoveryUrl { get; set; }
}
