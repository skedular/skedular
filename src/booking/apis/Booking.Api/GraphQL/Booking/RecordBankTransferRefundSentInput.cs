using HotChocolate;

namespace Booking.Api.GraphQL.Booking;

[GraphQLName("RecordBankTransferRefundSentInput")]
[GraphQLDescription("Input values for record bank transfer refund sent operations.")]
public class RecordBankTransferRefundSentInput
{
    [GraphQLDescription("Stable identifier for this operation.")]
    public string Id { get; set; } = string.Empty;

    [GraphQLDescription("Bank transfer reference value to set on the record bank transfer refund sent request.")]
    public string BankTransferReference { get; set; } = string.Empty;

    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    public string? ClientMutationId { get; set; }
}
