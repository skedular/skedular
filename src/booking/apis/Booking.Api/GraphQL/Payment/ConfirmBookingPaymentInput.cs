using HotChocolate;

namespace Booking.Api.GraphQL.Payment;

[GraphQLName("ConfirmBookingPaymentInput")]
[GraphQLDescription("Input values for confirm booking payment operations.")]
public class ConfirmBookingPaymentInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Stable identifier for this operation.")]
    [GraphQLName("id")]
    public string Id { get; set; } = string.Empty;
}
