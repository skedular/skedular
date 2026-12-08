using HotChocolate;

namespace Booking.Api.GraphQL.Booking;

[GraphQLName("DeletePrivateBookingInput")]
[GraphQLDescription("Input values for delete private booking operations.")]
public class DeletePrivateBookingInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Stable identifier for this operation.")]
    [GraphQLName("id")]
    public required string Id { get; set; }
}
