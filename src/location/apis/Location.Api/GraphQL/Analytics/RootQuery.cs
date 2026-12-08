using Enterprise.Shared;
using HotChocolate;
using HotChocolate.Types;
using Location.Api.GraphQL.Location;
using Location.Api.Mappers;
using Location.Api.Services;
using Location.Shared.Models;

namespace Location.Api.GraphQL.Analytics;

[QueryType]
[GraphQLDescription("Queries for locations, floor plans, resources, analytics, and location choices.")]
public class RootQuery(IGraphQlMapper graphQlMapper)
{
    [UseResolverScope]
    [GraphQLDescription("Returns analytics for locations matching the supplied organization and date filters.")]
    public async Task<IEnumerable<LocationAnalytics>> LocationsAnalyticsAsync(
        [GraphQLDescription("Inclusive start of the requested time range.")]
        DateTimeOffset from,
        [GraphQLDescription("Exclusive end of the requested time range.")]
        DateTimeOffset until,
        [GraphQLDescription("Filters to apply to the results.")]
        LocationWhereInput? where,
        [GraphQLDescription("Ordering rules for the results.")]
        IEnumerable<LocationOrderInput>? orderBy,
        [Service]
        ILocationAnalyticsService locationAnalyticsService,
        CancellationToken cancellationToken)
    {
        var locationsAnalytics = await locationAnalyticsService.GetAnalyticsAsync(
            from,
            until,
            new LocationSearchCriteria(
                null,
                where?.OrganizationCustomDomain,
                where is null ? [] : where.LocationIds.ToSafeCollection(),
                where?.NameContains,
                where is null ? [] : where.CustomTagIds.ToSafeCollection().Concat(where.ZoneIds.ToSafeCollection()).ToList(),
                null,
                where is null ? [] : where.Types.ToSafeCollection(),
                where?.SearchBoundaries,
                where?.NotContactedYet,
                where?.ResourceType,
                null,
                []),
            [.. orderBy.ToSafeCollection().Select(item => new LocationOrder(item.Direction, item.Field))],
            cancellationToken);

        return locationsAnalytics
            .Select(locationAnalytics =>
                graphQlMapper.MapTo(
                    locationAnalytics.Name,
                    locationAnalytics.DesksOccupancyPercentage,
                    locationAnalytics.DailyBookingsTotal,
                    locationAnalytics.RoomsOccupancyPercentage,
                    locationAnalytics.ResourceAvailabilitySnapshots));
    }
}
