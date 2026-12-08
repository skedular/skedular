using HotChocolate;

namespace Booking.Api.GraphQL.Booking;

[GraphQLName("MarketplaceCreditBookingsPayload")]
[GraphQLDescription("Result returned by marketplace credit bookings mutations, including any operation errors.")]
public class MarketplaceCreditBookingsPayload
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Bookings for the marketplace credit bookings payload.")]
    [GraphQLName("bookings")]
    public IReadOnlyList<BookingDetails> Bookings { get; set; } = [];
}
