using HotChocolate;
using Location.Api.GraphQL.Location;

namespace Location.Api.GraphQL.Analytics;

[GraphQLName("LocationAnalytics")]
[GraphQLDescription("Analytics totals and occupancy summaries for a location.")]
public class LocationAnalytics
{
    [GraphQLName("name")]
    [GraphQLDescription("Location name associated with the analytics.")]
    public string Name { get; set; } = string.Empty;

    [GraphQLName("desksOccupancyPercentage")]
    [GraphQLDescription("Desk occupancy percentages by date.")]
    public IEnumerable<DesksOccupancyPercentage> DesksOccupancyPercentage { get; set; } = [];

    [GraphQLName("roomsOccupancyPercentage")]
    [GraphQLDescription("Room occupancy percentages by date.")]
    public IEnumerable<RoomsOccupancyPercentage> RoomsOccupancyPercentage { get; set; } = [];

    [GraphQLName("dailyBookingsTotals")]
    [GraphQLDescription("Booking totals for each date in the reporting period.")]
    public IEnumerable<LocationDailyBookingsTotal> DailyBookingsTotals { get; set; } = [];

    [GraphQLName("resourceAvailabilitySnapshots")]
    [GraphQLDescription("Daily availability totals for resources at the location.")]
    public IEnumerable<ResourceAvailabilityDailySnapshot> ResourceAvailabilitySnapshots { get; set; } = [];
}
