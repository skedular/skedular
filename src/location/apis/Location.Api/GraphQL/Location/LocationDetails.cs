using Api.Shared.Services.Models;
using Enterprise.Shared;
using Enterprise.Shared.GraphQL.Types;
using Enterprise.Shared.Pagination;
using HotChocolate;
using HotChocolate.Types;
using Location.Api.GraphQL.Analytics;
using Location.Api.GraphQL.PhysicalAddress;
using Location.Api.GraphQL.Resource;
using Location.Api.Mappers;
using Location.Api.Services;
using Location.Shared.Models;
using Constants = Api.Shared.Services.Constants;

namespace Location.Api.GraphQL.Location;

[GraphQLName("LocationDetails")]
[GraphQLDescription("A location profile, including its organization, address, opening hours, and resources.")]
public class LocationDetails : Node
{
    [GraphQLDescription("Display name shown for the location.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;

    [GraphQLName("organizationId")]
    public string OrganizationId { get; set; } = string.Empty;

    [GraphQLName("organizationCustomDomain")]
    public string OrganizationCustomDomain { get; set; } = string.Empty;


    [GraphQLDescription("Timezone for the location.")]
    [GraphQLName("timezone")]
    public string? Timezone { get; set; }


    [GraphQLDescription("Classification used to distinguish this location.")]
    [GraphQLName("type")]
    public LocationTypeDetails Type { get; set; } = new();


    [GraphQLDescription("Opening hours for the location.")]
    [GraphQLName("openingHours")]
    public OpeningHours OpeningHours { get; set; } = new();


    [GraphQLDescription("Desk capacity for the location.")]
    [GraphQLName("deskCapacity")]
    public int DeskCapacity { get; set; }


    [GraphQLDescription("Room capacity for the location.")]
    [GraphQLName("roomCapacity")]
    public int RoomCapacity { get; set; }


    [GraphQLDescription("Can modify for the location.")]
    [GraphQLName("canModify")]
    public bool CanModify { get; set; }


    [GraphQLDescription("Can delete for the location.")]
    [GraphQLName("canDelete")]
    public bool CanDelete { get; set; }


    [GraphQLDescription("Can view analytics for the location.")]
    [GraphQLName("canViewAnalytics")]
    public bool CanViewAnalytics { get; set; }


    [GraphQLDescription("Physical address for the location.")]
    [GraphQLName("physicalAddress")]
    public LocationPhysicalAddressDetails? PhysicalAddress { get; set; }


    [GraphQLDescription("Custom tags for the location.")]
    [GraphQLName("customTags")]
    public IEnumerable<OrganizationTagDetails> CustomTags { get; set; } = [];


    [GraphQLDescription("Zones for the location.")]
    [GraphQLName("zones")]
    public IEnumerable<OrganizationTagDetails> Zones { get; set; } = [];


    [GraphQLDescription("Space types for the location.")]
    [GraphQLName("spaceTypes")]
    public IEnumerable<OrganizationTagDetails> SpaceTypes { get; set; } = [];


    [GraphQLDescription("Amenities for the location.")]
    [GraphQLName("amenities")]
    public IEnumerable<OrganizationTagDetails> Amenities { get; set; } = [];


    [GraphQLDescription("Resource types for the location.")]
    [GraphQLName("resourceTypes")]
    public IEnumerable<OrganizationTagDetails> ResourceTypes { get; set; } = [];


    [GraphQLDescription("Product tags for the location.")]
    [GraphQLName("productTags")]
    public IEnumerable<OrganizationTagDetails> ProductTags { get; set; } = [];


    [GraphQLDescription("Images displayed for the location listing.")]
    [GraphQLName("featureImages")]
    public IEnumerable<CdnImageFile> FeatureImages { get; set; } = [];


    [GraphQLDescription("Floor plan count for the location.")]
    [GraphQLName("floorPlanCount")]
    public int FloorPlanCount { get; set; }


    [GraphQLDescription("Extra metadata for the location.")]
    [GraphQLName("extraMetadata")]
    public LocationExtraMetadata? ExtraMetadata { get; set; }


    [GraphQLDescription("Unique claim code for the location.")]
    [GraphQLName("uniqueClaimCode")]
    public string? UniqueClaimCode { get; set; }


    [GraphQLDescription("Contacted via email for the location.")]
    [GraphQLName("contactedViaEmail")]
    public bool ContactedViaEmail { get; set; }


    [GraphQLDescription("Contacted via sms for the location.")]
    [GraphQLName("contactedViaSms")]
    public bool ContactedViaSms { get; set; }


    [GraphQLDescription("Contacted via call for the location.")]
    [GraphQLName("contactedViaCall")]
    public bool ContactedViaCall { get; set; }


    [GraphQLDescription("Contacted via whatsapp for the location.")]
    [GraphQLName("contactedViaWhatsapp")]
    public bool ContactedViaWhatsapp { get; set; }

    [GraphQLName("productIds")]
    public IEnumerable<string> ProductIds { get; set; } = [];


    [GraphQLDescription("Listing metadata for the location.")]
    [GraphQLName("listingMetadata")]
    public ListingMetadata ListingMetadata { get; set; } = ListingMetadata.Empty;


    [GraphQLDescription("Restricted information for the location.")]
    [GraphQLName("restrictedInformation")]
    public IEnumerable<LocationRestrictedInformationDetails> RestrictedInformation { get; set; } = [];

    [GraphQLDescription("Returns analytics for this Location.")]
    [UseResolverScope]
    public async Task<LocationAnalytics> AnalyticsAsync(
        [GraphQLDescription("Start of the time range to include.")]
        DateTimeOffset from,
        [GraphQLDescription("End of the time range to include.")]
        DateTimeOffset until,
        [Parent]
        LocationDetails location,
        [Service]
        ILocationAnalyticsService locationAnalyticsService,
        [Service]
        IGraphQlMapper graphQlMapper,
        CancellationToken cancellationToken)
    {
        var locationAnalytics = await locationAnalyticsService.GetAnalyticsAsync(location.Id, from, until, cancellationToken);
        return graphQlMapper.MapTo(
            locationAnalytics.Name,
            locationAnalytics.DesksOccupancyPercentage,
            locationAnalytics.DailyBookingsTotal,
            locationAnalytics.RoomsOccupancyPercentage,
            locationAnalytics.ResourceAvailabilitySnapshots);
    }

    [GraphQLDescription("Returns resources for this Location.")]
    [UseResolverScope]
    public async Task<Connection<ResourceEdge>> ResourcesAsync(
        [GraphQLDescription("Cursor after which to continue the result set.")]
        string? after,
        [GraphQLDescription("Maximum number of results to return after the cursor.")]
        int? first,
        [GraphQLDescription("Cursor before which to continue the result set.")]
        string? before,
        [GraphQLDescription("Maximum number of results to return before the cursor.")]
        int? last,
        [GraphQLDescription("Filters to apply to the result set.")]
        ResourceWhereInput? where,
        [GraphQLDescription("Ordering rules for the result set.")]
        IEnumerable<ResourceOrderInput>? orderBy,
        [Parent]
        LocationDetails location,
        [Service]
        IResourceService resourceService,
        [Service]
        IGraphQlMapper graphQlMapper,
        CancellationToken cancellationToken)
    {
        if (location.OrganizationCustomDomain == Constants.SkedularPublicLocationsCustomDomainName)
        {
            return Connection<ResourceEdge>.Empty;
        }

        var (paginatedInfo, edges, totalCount) = await resourceService.GetPaginatedResourcesAsync(
            new PaginationInputParam(after, first, before, last),
            new ResourceSearchCriteria(
                location.Id,
                where?.NameContains,
                where is null
                    ? []
                    : where.CustomTagIds.ToSafeCollection().Concat(
                        where.ZoneIds.ToSafeCollection()).Concat(where.ProductTagIds.ToSafeCollection()).ToList(),
                where?.FloorPlanId),
            [.. orderBy.ToSafeCollection().Select(item => new ResourceOrder(item.Direction, item.Field))],
            cancellationToken);

        return new Connection<ResourceEdge>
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
}

[ObjectType<LocationDetails>]
public static partial class LocationDetailsType
{
    static partial void Configure(IObjectTypeDescriptor<LocationDetails> descriptor)
    {
        descriptor.Ignore(item => item.OrganizationId);
        descriptor.Ignore(item => item.OrganizationCustomDomain);
        descriptor.Ignore(item => item.ProductIds);
    }

    [GraphQLDescription("Returns organization for this Location.")]
    public static OrganizationDetails GetOrganization([Parent] LocationDetails item) => new(item.OrganizationId, item.OrganizationCustomDomain);

    [GraphQLDescription("Returns products for this Location.")]
    public static IEnumerable<ProductDetails> GetProducts([Parent] LocationDetails item) => item.ProductIds.Select(id => new ProductDetails(id));
}
