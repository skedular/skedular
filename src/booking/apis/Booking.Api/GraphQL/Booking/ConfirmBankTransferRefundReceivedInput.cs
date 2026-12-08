using HotChocolate;

namespace Booking.Api.GraphQL.Booking;

[GraphQLName("ConfirmBankTransferRefundReceivedInput")]
[GraphQLDescription("Input values for confirm bank transfer refund received operations.")]
public class ConfirmBankTransferRefundReceivedInput
{
    [GraphQLDescription("Stable identifier for this operation.")]
    public string Id { get; set; } = string.Empty;

    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    public string? ClientMutationId { get; set; }
}
