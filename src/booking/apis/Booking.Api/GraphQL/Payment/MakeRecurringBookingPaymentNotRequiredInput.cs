using HotChocolate;

namespace Booking.Api.GraphQL.Payment;

[GraphQLName("MakeRecurringBookingPaymentNotRequiredInput")]
[GraphQLDescription("Input values for make recurring booking payment not required operations.")]
public class MakeRecurringBookingPaymentNotRequiredInput
{
    [GraphQLDescription("Stable identifier for this operation.")]
    [GraphQLName("id")]
    public string Id { get; set; } = string.Empty;


    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }
}
