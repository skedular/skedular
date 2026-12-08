using HotChocolate;

namespace Booking.Api.GraphQL.Payment;

[GraphQLName("MakeBookingPaymentNotRequiredInput")]
[GraphQLDescription("Input values for make booking payment not required operations.")]
public class MakeBookingPaymentNotRequiredInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Stable identifier for this operation.")]
    [GraphQLName("id")]
    public string Id { get; set; } = string.Empty;
}
