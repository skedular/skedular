using HotChocolate;

namespace Booking.Api.GraphQL.Payment;

[GraphQLName("RejectBookingPaymentInput")]
[GraphQLDescription("Input values for reject booking payment operations.")]
public class RejectBookingPaymentInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Stable identifier for this operation.")]
    [GraphQLName("id")]
    public string Id { get; set; } = string.Empty;
}
