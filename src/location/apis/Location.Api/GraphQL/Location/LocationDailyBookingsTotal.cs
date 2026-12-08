using HotChocolate;

namespace Location.Api.GraphQL.Location;

[GraphQLName("LocationDailyBookingsTotal")]
[GraphQLDescription("Total bookings for a location on a specific day.")]
public class LocationDailyBookingsTotal
{
    [GraphQLDescription("Date associated with the location daily bookings total event.")]
    [GraphQLName("date")]
    public DateTimeOffset Date { get; set; }


    [GraphQLDescription("Total for the location daily bookings total.")]
    [GraphQLName("total")]
    public int Total { get; set; }
}
