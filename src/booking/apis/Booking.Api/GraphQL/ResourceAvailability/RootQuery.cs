using Booking.Api.GraphQL.Booking;
using Booking.Api.Mappers;
using Booking.Shared.Models;
using Booking.Shared.Services;
using Enterprise.Shared;
using HotChocolate;
using HotChocolate.Types;
using IResourceService = Booking.Api.Services.IResourceService;

namespace Booking.Api.GraphQL.ResourceAvailability;

[QueryType]
[GraphQLDescription("Queries for bookings, refunds, entitlements, subscriptions, payments, and resource availability.")]
public class RootQuery(IGraphQlMapper graphQlMapper)
{
    [GraphQLDescription("Lists the classifications used for resource availability.")]
    public IEnumerable<ResourceAvailabilityClassificationDetails> ResourceAvailabilityStatuses() =>
    [
        new()
        {
            Type = ResourceAvailabilityClassification.Available,
            Name = ResourceAvailabilityClassification.Available.ToResourceAvailabilityClassificationName(),
        },
        new()
        {
            Type = ResourceAvailabilityClassification.PartiallyBooked,
            Name = ResourceAvailabilityClassification.PartiallyBooked.ToResourceAvailabilityClassificationName(),
        },
        new()
        {
            Type = ResourceAvailabilityClassification.FullyBooked,
            Name = ResourceAvailabilityClassification.FullyBooked.ToResourceAvailabilityClassificationName(),
        },
        new()
        {
            Type = ResourceAvailabilityClassification.Unavailable,
            Name = ResourceAvailabilityClassification.Unavailable.ToResourceAvailabilityClassificationName(),
        },
        new()
        {
            Type = ResourceAvailabilityClassification.Occupied,
            Name = ResourceAvailabilityClassification.Occupied.ToResourceAvailabilityClassificationName(),
        },
        new()
        {
            Type = ResourceAvailabilityClassification.Blocked,
            Name = ResourceAvailabilityClassification.Blocked.ToResourceAvailabilityClassificationName(),
        },
    ];

    [UseResolverScope]
    [GraphQLDescription("Returns resource day views matching the supplied criteria.")]
    public async Task<ResourceDayViewConnection> ResourceDayViewsAsync(
        [GraphQLDescription("Filter used to select resourceDayViews.")]
        ResourceAvailabilityFilterInput filter,
        [GraphQLDescription("Ordering rules for the results.")]
        IEnumerable<ResourceAvailabilityOrderByInput> orderBy,
        [Service]
        IResourceAvailabilityDayViewService service,
        CancellationToken cancellationToken)
    {
        var domainFilter = new ResourceAvailabilityDayFilter
        {
            Date = filter.Date,
            OrganizationCustomDomain = filter.OrganizationCustomDomain,
            LocationIds = [.. filter.LocationIds],
            FloorId = filter.FloorId,
            ZoneId = filter.ZoneId,
            ResourceType = filter.ResourceType,
            Statuses = [.. filter.Statuses],
        };

        var result = await service.GetAsync(
            domainFilter,
            [.. orderBy.Select(item => new ResourceAvailabilityOrder(item.Direction, item.Field))],
            [],
            cancellationToken);

        return new ResourceDayViewConnection
        {
            Items = result.Items.Select(item => new ResourceDayViewDetails
            {
                ResourceId = item.ResourceId,
                ResourceName = item.ResourceName,
                ResourceType = item.ResourceType,
                LocationId = item.LocationId,
                LocationName = item.LocationName,
                FloorId = item.FloorId,
                FloorName = item.FloorName,
                ZoneId = item.ZoneId,
                ZoneName = item.ZoneName,
                Date = item.Date,
                Status = item.Status,
                OpeningFrom = item.OpeningFrom,
                OpeningUntil = item.OpeningUntil,
                TotalOpeningMinutes = item.TotalOpeningMinutes,
                BookedMinutes = item.BookedMinutes,
                BookingWindows = item.BookingWindows.Select(bookingWindow => new BookingWindowDetails
                {
                    BookingId = bookingWindow.BookingId,
                    From = bookingWindow.From,
                    Until = bookingWindow.Until,
                    IsRecurring = bookingWindow.IsRecurring,
                    IsCheckedIn = bookingWindow.IsCheckedIn,
                    BookedByName = bookingWindow.BookedByName,
                    BookedByUserId = bookingWindow.BookedByUserId,
                    Notes = bookingWindow.Notes,
                }),
            }),
            SubscriptionKey = result.SubscriptionKey,
        };
    }

    [UseResolverScope]
    [GraphQLDescription("Returns available resources matching the supplied criteria.")]
    public async Task<IEnumerable<BookingResourceDetails>> AvailableResourcesAsync(
        [GraphQLDescription("Filters to apply to the results.")]
        AvailableResourcesWhereInput where,
        [Service]
        IResourceService resourceService,
        CancellationToken cancellationToken) =>
        graphQlMapper.MapTo(
            await resourceService.GetAvailableResourcesAsync(
                where.OrganizationId,
                where.OrganizationCustomDomain,
                where.LocationId,
                where.From,
                where.Until,
                where.CustomTagIds.ToSafeCollection(),
                where.ZoneIds.ToSafeCollection(),
                where.ResourceIdsToInclude.ToSafeCollection(),
                where.ProductId,
                cancellationToken));

    [UseResolverScope]
    [GraphQLDescription("Returns available resources count matching the supplied criteria.")]
    public async Task<int> AvailableResourcesCountAsync(
        [GraphQLDescription("Filters to apply to the results.")]
        AvailableResourcesCountWhereInput where,
        [Service]
        IResourceService resourceService,
        CancellationToken cancellationToken) =>
        await resourceService.GetAvailableResourcesCountAsync(
            where.OrganizationId,
            where.OrganizationCustomDomain,
            where.LocationId,
            where.RequestedResourceIds.ToSafeCollection(),
            where.From,
            where.Until,
            where.CustomTagIds.ToSafeCollection(),
            where.ZoneIds.ToSafeCollection(),
            where.ProductId,
            cancellationToken);

    [UseResolverScope]
    [GraphQLDescription("Returns organization resources availability matching the supplied criteria.")]
    public async Task<OrganizationAvailableResources> OrganizationResourcesAvailabilityAsync(
        [GraphQLDescription("Filters to apply to the results.")]
        OrganizationAvailableResourcesWhereInput where,
        [Service]
        IResourceService resourceService,
        CancellationToken cancellationToken)
    {
        var (resourcesCount, availableResourcesCount) = await resourceService.GetOrganizationResourceAvailabilityAsync(
            where.OrganizationId,
            where.OrganizationCustomDomain,
            where.From,
            where.Until,
            cancellationToken);

        return new OrganizationAvailableResources
        {
            ResourcesCount = resourcesCount,
            AvailableResourcesCount = availableResourcesCount,
        };
    }
}
