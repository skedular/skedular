using HotChocolate;

namespace Location.Api.GraphQL.Location;

[GraphQLName("DesksOccupancyPercentage")]
[GraphQLDescription("Desk occupancy percentage for a location and reporting period.")]
public class DesksOccupancyPercentage
{
    [GraphQLDescription("Date associated with the desks occupancy percentage event.")]
    [GraphQLName("date")]
    public DateTimeOffset Date { get; set; }


    [GraphQLDescription("Percentage for the desks occupancy percentage.")]
    [GraphQLName("percentage")]
    public float Percentage { get; set; }
}
