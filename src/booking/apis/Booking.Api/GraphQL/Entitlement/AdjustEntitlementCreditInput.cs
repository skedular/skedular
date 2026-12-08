using HotChocolate;

namespace Booking.Api.GraphQL.Entitlement;

[GraphQLName("AdjustEntitlementCreditInput")]
[GraphQLDescription("Input values for adjust entitlement credit operations.")]
public sealed class AdjustEntitlementCreditInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    public string? ClientMutationId { get; set; }

    [GraphQLDescription("Identifiers for the related entitlement record.")]
    public string EntitlementId { get; set; } = string.Empty;

    [GraphQLDescription("Number of items or credits requested.")]
    public int Quantity { get; set; }

    [GraphQLDescription("Explanation for the requested change or decision.")]
    public string Reason { get; set; } = string.Empty;

    [GraphQLDescription("Idempotency key value to set on the adjust entitlement credit request.")]
    public string IdempotencyKey { get; set; } = string.Empty;
}

[GraphQLName("AdjustEntitlementCreditPayload")]
[GraphQLDescription("Result returned by adjust entitlement credit mutations, including any operation errors.")]
public sealed class AdjustEntitlementCreditPayload
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    public string? ClientMutationId { get; set; }

    [GraphQLDescription("Ledger entry for the adjust entitlement credit payload.")]
    public CreditLedgerEntryDetails? LedgerEntry { get; set; }

    [GraphQLDescription("Error details returned for the adjust entitlement credit payload operation.")]
    public string? Error { get; set; }
}
