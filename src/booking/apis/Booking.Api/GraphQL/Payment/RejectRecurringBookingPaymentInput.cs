using HotChocolate;

namespace Booking.Api.GraphQL.Payment;

[GraphQLName("RejectRecurringBookingPaymentInput")]
[GraphQLDescription("Input values for reject recurring booking payment operations.")]
public class RejectRecurringBookingPaymentInput
{
    [GraphQLDescription("Stable identifier for this operation.")]
    [GraphQLName("id")]
    public string Id { get; set; } = string.Empty;


    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }
}
