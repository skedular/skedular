using HotChocolate;

namespace Booking.Api.GraphQL.Entitlement;

[GraphQLName("ConsumeEntitlementCreditInput")]
[GraphQLDescription("Input values for consume entitlement credit operations.")]
public sealed class ConsumeEntitlementCreditInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    public string? ClientMutationId { get; set; }

    [GraphQLDescription("Identifiers for the related booking record.")]
    public string BookingId { get; set; } = string.Empty;

    [GraphQLDescription("Idempotency key value to set on the consume entitlement credit request.")]
    public string IdempotencyKey { get; set; } = string.Empty;

    [GraphQLDescription("Booking at value to set on the consume entitlement credit request.")]
    public DateTimeOffset BookingAt { get; set; }
}

[GraphQLName("ConsumeEntitlementCreditPayload")]
[GraphQLDescription("Result returned by consume entitlement credit mutations, including any operation errors.")]
public sealed class ConsumeEntitlementCreditPayload
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    public string? ClientMutationId { get; set; }

    [GraphQLDescription("Ledger entry for the consume entitlement credit payload.")]
    public CreditLedgerEntryDetails? LedgerEntry { get; set; }

    [GraphQLDescription("Error details returned for the consume entitlement credit payload operation.")]
    public string? Error { get; set; }
}
