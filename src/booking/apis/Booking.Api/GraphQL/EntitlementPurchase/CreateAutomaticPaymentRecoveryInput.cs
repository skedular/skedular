using HotChocolate;

namespace Booking.Api.GraphQL.EntitlementPurchase;

[GraphQLName("CreateEntitlementAutomaticPaymentRecoveryInput")]
[GraphQLDescription("Creates a secure payment recovery link for an entitlement purchase.")]
public sealed class CreateAutomaticPaymentRecoveryInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    public string ClientMutationId { get; set; } = string.Empty;

    [GraphQLDescription("Identifier of the entitlement purchase whose payment needs recovery.")]
    public string PurchaseId { get; set; } = string.Empty;

    [GraphQLDescription("URL to which the customer returns after completing payment.")]
    public string ReturnUrl { get; set; } = string.Empty;
}
