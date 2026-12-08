using HotChocolate;
using Location.Shared.Models;

namespace Location.Api.Models;

[GraphQLDescription("Analytics totals and occupancy summaries for a location.")]
public record LocationAnalytics(
    string Id,
    string Name,
    IReadOnlyList<LocationDesksOccupancyPercentage> DesksOccupancyPercentage,
    IReadOnlyList<LocationDailyBookingsTotal> DailyBookingsTotal,
    IReadOnlyList<LocationRoomsOccupancyPercentage> RoomsOccupancyPercentage,
    IReadOnlyList<ResourceAvailabilitySnapshotReport> ResourceAvailabilitySnapshots);
