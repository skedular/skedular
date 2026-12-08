using HotChocolate;

namespace Booking.Api.GraphQL.EntitlementPurchase;

[GraphQLDescription("Input values for make entitlement purchase payment not required operations.")]
public sealed class MakeEntitlementPurchasePaymentNotRequiredInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Identifiers for the related purchase record.")]
    [GraphQLName("purchaseId")]
    public string PurchaseId { get; set; } = string.Empty;
}
