using HotChocolate;

namespace Location.Api.GraphQL.Location;

[GraphQLName("RoomsOccupancyPercentage")]
[GraphQLDescription("Room occupancy percentage for a location and reporting period.")]
public class RoomsOccupancyPercentage
{
    [GraphQLDescription("Date associated with the rooms occupancy percentage event.")]
    [GraphQLName("date")]
    public DateTimeOffset Date { get; set; }


    [GraphQLDescription("Percentage for the rooms occupancy percentage.")]
    [GraphQLName("percentage")]
    public float Percentage { get; set; }
}
