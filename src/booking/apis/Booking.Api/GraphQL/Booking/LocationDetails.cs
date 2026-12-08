using HotChocolate;

namespace Booking.Api.GraphQL.Booking;

[GraphQLName("Booking_LocationDetails")]
[GraphQLDescription("Location identity fields returned with a booking.")]
public class LocationDetails
{
    [GraphQLDescription("Stable identifier of the location.")]
    [GraphQLName("uniqueId")]
    public string Id { get; set; } = string.Empty;

    [GraphQLDescription("Display name of the location.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;
}
