using HotChocolate;

namespace Booking.Api.GraphQL.EntitlementPurchase;

[GraphQLDescription("Input values for confirm entitlement purchase operations.")]
public sealed class ConfirmEntitlementPurchaseInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Identifiers for the related purchase record.")]
    [GraphQLName("purchaseId")]
    public string PurchaseId { get; set; } = string.Empty;
}
