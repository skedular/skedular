using Api.Shared.Services.Models;
using Enterprise.Shared;
using Enterprise.Shared.GraphQL.Types;
using Enterprise.Shared.Pagination;
using HotChocolate;
using HotChocolate.Types;
using HotChocolate.Types.Composite;
using HotChocolate.Types.Relay;
using Location.Api.Mappers;
using Location.Api.Services;
using Location.Shared.Models;
using Location.Shared.Services.Cache;

namespace Location.Api.GraphQL.Location;

[QueryType]
[GraphQLDescription("Queries for locations, floor plans, resources, analytics, and location choices.")]
public class RootQuery(IGraphQlMapper graphQlMapper)
{
    [GraphQLDescription("Lists the location types available in the API.")]
    public IEnumerable<LocationTypeDetails> LocationTypes() =>
    [
        new()
        {
            Type = LocationType.Private,
            Name = LocationTypeConstants.Private.ToLocationTypeName(),
        },
        new()
        {
            Type = LocationType.Marketplace,
            Name = LocationTypeConstants.Marketplace.ToLocationTypeName(),
        },
    ];

    [GraphQLDescription("Lists the categories available for restricted location information.")]
    public IEnumerable<LocationRestrictedInformationCategoryDetails> LocationRestrictedInformationCategories() =>
    [
        new()
        {
            Category = LocationRestrictedInformationCategory.Wifi,
            Name = LocationRestrictedInformationCategory.Wifi.ToLocationRestrictedInformationCategoryName(),
        },
        new()
        {
            Category = LocationRestrictedInformationCategory.Access,
            Name = LocationRestrictedInformationCategory.Access.ToLocationRestrictedInformationCategoryName(),
        },
        new()
        {
            Category = LocationRestrictedInformationCategory.Parking,
            Name = LocationRestrictedInformationCategory.Parking.ToLocationRestrictedInformationCategoryName(),
        },
        new()
        {
            Category = LocationRestrictedInformationCategory.CheckIn,
            Name = LocationRestrictedInformationCategory.CheckIn.ToLocationRestrictedInformationCategoryName(),
        },
        new()
        {
            Category = LocationRestrictedInformationCategory.CheckOut,
            Name = LocationRestrictedInformationCategory.CheckOut.ToLocationRestrictedInformationCategoryName(),
        },
        new()
        {
            Category = LocationRestrictedInformationCategory.AfterHours,
            Name = LocationRestrictedInformationCategory.AfterHours.ToLocationRestrictedInformationCategoryName(),
        },
        new()
        {
            Category = LocationRestrictedInformationCategory.Deliveries,
            Name = LocationRestrictedInformationCategory.Deliveries.ToLocationRestrictedInformationCategoryName(),
        },
        new()
        {
            Category = LocationRestrictedInformationCategory.Guests,
            Name = LocationRestrictedInformationCategory.Guests.ToLocationRestrictedInformationCategoryName(),
        },
        new()
        {
            Category = LocationRestrictedInformationCategory.Equipment,
            Name = LocationRestrictedInformationCategory.Equipment.ToLocationRestrictedInformationCategoryName(),
        },
        new()
        {
            Category = LocationRestrictedInformationCategory.Kitchen,
            Name = LocationRestrictedInformationCategory.Kitchen.ToLocationRestrictedInformationCategoryName(),
        },
        new()
        {
            Category = LocationRestrictedInformationCategory.MeetingRooms,
            Name = LocationRestrictedInformationCategory.MeetingRooms.ToLocationRestrictedInformationCategoryName(),
        },
        new()
        {
            Category = LocationRestrictedInformationCategory.Noise,
            Name = LocationRestrictedInformationCategory.Noise.ToLocationRestrictedInformationCategoryName(),
        },
        new()
        {
            Category = LocationRestrictedInformationCategory.Maintenance,
            Name = LocationRestrictedInformationCategory.Maintenance.ToLocationRestrictedInformationCategoryName(),
        },
        new()
        {
            Category = LocationRestrictedInformationCategory.Accessibility,
            Name = LocationRestrictedInformationCategory.Accessibility.ToLocationRestrictedInformationCategoryName(),
        },
        new()
        {
            Category = LocationRestrictedInformationCategory.Storage,
            Name = LocationRestrictedInformationCategory.Storage.ToLocationRestrictedInformationCategoryName(),
        },
        new()
        {
            Category = LocationRestrictedInformationCategory.Cleaning,
            Name = LocationRestrictedInformationCategory.Cleaning.ToLocationRestrictedInformationCategoryName(),
        },
        new()
        {
            Category = LocationRestrictedInformationCategory.Waste,
            Name = LocationRestrictedInformationCategory.Waste.ToLocationRestrictedInformationCategoryName(),
        },
        new()
        {
            Category = LocationRestrictedInformationCategory.Security,
            Name = LocationRestrictedInformationCategory.Security.ToLocationRestrictedInformationCategoryName(),
        },
        new()
        {
            Category = LocationRestrictedInformationCategory.Evacuation,
            Name = LocationRestrictedInformationCategory.Evacuation.ToLocationRestrictedInformationCategoryName(),
        },
        new()
        {
            Category = LocationRestrictedInformationCategory.Pets,
            Name = LocationRestrictedInformationCategory.Pets.ToLocationRestrictedInformationCategoryName(),
        },
        new()
        {
            Category = LocationRestrictedInformationCategory.Smoking,
            Name = LocationRestrictedInformationCategory.Smoking.ToLocationRestrictedInformationCategoryName(),
        },
        new()
        {
            Category = LocationRestrictedInformationCategory.HouseRules,
            Name = LocationRestrictedInformationCategory.HouseRules.ToLocationRestrictedInformationCategoryName(),
        },
        new()
        {
            Category = LocationRestrictedInformationCategory.Other,
            Name = LocationRestrictedInformationCategory.Other.ToLocationRestrictedInformationCategoryName(),
        },
    ];

    [GraphQLDescription("Returns a location by its identifier when it is visible to the current caller.")]
    public async Task<LocationDetails?> LocationAsync([GraphQLDescription("Unique identifier of the record requested by this operation.")] string id,
        [Service] ILocationService locationService, CancellationToken cancellationToken) =>
        graphQlMapper.MapTo(await locationService.GetByIdAsync(id, false, cancellationToken));

    [UseResolverScope]
    [Lookup]
    [Internal]
    [GraphQLDescription("Resolves a location entity by its global identifier for internal federated lookups.")]
    public async Task<LocationDetails?> LocationByIdAsync(
        [GraphQLDescription("Unique identifier of the record requested by this operation.")] [ID]
        string id,
        [Service]
        ILocationService locationService,
        CancellationToken cancellationToken) =>
        graphQlMapper.MapTo(await locationService.GetByIdAsync(id, true, cancellationToken));

    [UseResolverScope]
    [GraphQLDescription("Returns a paginated list of locations matching the supplied filters and ordering.")]
    public async Task<Connection<LocationEdge>> LocationsAsync(
        [GraphQLDescription("Pagination cursor after which to return results.")]
        string? after,
        [GraphQLDescription("Maximum number of results to return after the cursor.")]
        int? first,
        [GraphQLDescription("Pagination cursor before which to return results.")]
        string? before,
        [GraphQLDescription("Maximum number of results to return before the cursor.")]
        int? last,
        [GraphQLDescription("Filters to apply to the results.")]
        LocationWhereInput where,
        [GraphQLDescription("Ordering rules for the results.")]
        IEnumerable<LocationOrderInput>? orderBy,
        [Service]
        ILocationService locationService,
        CancellationToken cancellationToken)
    {
        var (paginatedInfo, edges, totalCount) = await locationService.GetPaginatedLocationsAsync(
            new PaginationInputParam(after, first, before, last),
            new LocationSearchCriteria(
                null,
                where.OrganizationCustomDomain,
                where.LocationIds.ToSafeCollection(),
                where.NameContains,
                [.. where.ZoneIds.ToSafeCollection(), .. where.CustomTagIds.ToSafeCollection()],
                null,
                where.Types.ToSafeCollection(),
                where.SearchBoundaries,
                where.NotContactedYet,
                where.ResourceType,
                null,
                where.ProductIds.ToSafeCollection()),
            [.. orderBy.ToSafeCollection().Select(item => new LocationOrder(item.Direction, item.Field))],
            false,
            cancellationToken);

        return new Connection<LocationEdge>
        {
            PageInfo = new PageInfo
            {
                HasNextPage = paginatedInfo.HasNextPage,
                HasPreviousPage = paginatedInfo.HasPreviousPage,
                StartCursor = paginatedInfo.StartCursor,
                EndCursor = paginatedInfo.EndCursor,
            },
            Edges = edges.Select(graphQlMapper.MapTo),
            TotalCount = totalCount,
        };
    }

    [UseResolverScope]
    [GraphQLDescription("Returns a paginated list of locations available for Marketplace discovery.")]
    public async Task<Connection<LocationEdge>> MarketplaceLocationsAsync(
        [GraphQLDescription("Pagination cursor after which to return results.")]
        string? after,
        [GraphQLDescription("Maximum number of results to return after the cursor.")]
        int? first,
        [GraphQLDescription("Pagination cursor before which to return results.")]
        string? before,
        [GraphQLDescription("Maximum number of results to return before the cursor.")]
        int? last,
        [GraphQLDescription("Filters to apply to the results.")]
        MarketplaceLocationWhereInput where,
        [GraphQLDescription("Ordering rules for the results.")]
        IEnumerable<LocationOrderInput>? orderBy,
        [Service]
        ILocationService locationService,
        CancellationToken cancellationToken)
    {
        if (where.SearchBoundaries is null &&
            string.IsNullOrWhiteSpace(where.OrganizationId) &&
            string.IsNullOrWhiteSpace(where.OrganizationCustomDomain) &&
            where.ProductIds.ToSafeCollection().Count == 0)
        {
            return Connection<LocationEdge>.Empty;
        }

        var (paginatedInfo, edges, totalCount) = await locationService.GetPaginatedLocationsAsync(
            new PaginationInputParam(after, first, before, last),
            new LocationSearchCriteria(
                where.OrganizationId,
                where.OrganizationCustomDomain,
                where.LocationIds.ToSafeCollection(),
                where.NameContains,
                [.. where.ZoneIds.ToSafeCollection(), .. where.CustomTagIds.ToSafeCollection()],
                null,
                [LocationType.Marketplace],
                where.SearchBoundaries,
                null,
                where.ResourceType,
                true,
                where.ProductIds.ToSafeCollection()),
            [.. orderBy.ToSafeCollection().Select(item => new LocationOrder(item.Direction, item.Field))],
            true,
            cancellationToken);

        return new Connection<LocationEdge>
        {
            PageInfo = new PageInfo
            {
                HasNextPage = paginatedInfo.HasNextPage,
                HasPreviousPage = paginatedInfo.HasPreviousPage,
                StartCursor = paginatedInfo.StartCursor,
                EndCursor = paginatedInfo.EndCursor,
            },
            Edges = edges.Select(graphQlMapper.MapTo),
            TotalCount = totalCount,
        };
    }

    [UseResolverScope]
    [GraphQLDescription("Returns locations associated with the current customer, optionally filtered by organization.")]
    public async Task<IEnumerable<LocationDetails>?> MyLocationsAsync(
        [GraphQLDescription("Identifier used to scope or select the organization record.")]
        string? organizationId,
        [GraphQLDescription("Custom domain of the organization used to scope the request.")]
        string? organizationCustomDomain,
        [Service]
        ICachedCustomerService cachedCustomerService,
        [Service]
        ILocationService locationService,
        CancellationToken cancellationToken) =>
        await cachedCustomerService.DoesCustomerExistAsync(cancellationToken)
            ? graphQlMapper.MapTo(await locationService.GetMyLocationsAsync(organizationId, organizationCustomDomain, cancellationToken))
            : null;
}
