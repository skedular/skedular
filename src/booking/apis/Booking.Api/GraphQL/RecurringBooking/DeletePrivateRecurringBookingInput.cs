using HotChocolate;

namespace Booking.Api.GraphQL.RecurringBooking;

[GraphQLName("DeletePrivateRecurringBookingInput")]
[GraphQLDescription("Input values for delete private recurring booking operations.")]
public class DeletePrivateRecurringBookingInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Stable identifier for this operation.")]
    [GraphQLName("id")]
    public required string Id { get; set; }
}
