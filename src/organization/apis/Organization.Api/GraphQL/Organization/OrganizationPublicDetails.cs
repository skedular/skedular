using Api.Shared.Services.Models;
using Enterprise.Shared;
using Enterprise.Shared.GraphQL.Types;
using Enterprise.Shared.Pagination;
using HotChocolate;
using HotChocolate.Types;
using Organization.Api.GraphQL.PhysicalAddress;
using Organization.Api.GraphQL.Tag;
using Organization.Api.Mappers;
using Organization.Api.Services;
using Organization.Shared.Models;

namespace Organization.Api.GraphQL.Organization;

[GraphQLName("OrganizationPublicDetails")]
[GraphQLDescription("Detailed information about organization public.")]
public class OrganizationPublicDetails
{
    [GraphQLDescription("Stable identifier of the organization.")]
    [GraphQLName("uniqueId")]
    public string Id { get; set; } = string.Empty;


    [GraphQLDescription("Custom domain configured for the organization public.")]
    [GraphQLName("customDomain")]
    public string? CustomDomain { get; set; }


    [GraphQLDescription("Display name shown for the organization public.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;


    [GraphQLDescription("Website for the organization public.")]
    [GraphQLName("website")]
    public string? Website { get; set; }


    [GraphQLDescription("Customer facing terms and conditions url for the organization public.")]
    [GraphQLName("customerFacingTermsAndConditionsUrl")]
    public string? CustomerFacingTermsAndConditionsUrl { get; set; }


    [GraphQLDescription("Logo url for the organization public.")]
    [GraphQLName("logoUrl")]
    public string? LogoUrl { get; set; }


    [GraphQLDescription("Industry sub categories for the organization public.")]
    [GraphQLName("industrySubCategories")]
    public IEnumerable<OrganizationIndustrySubCategoryReferenceDetails> IndustrySubCategories { get; set; } = [];


    [GraphQLDescription("Contact email for the organization public.")]
    [GraphQLName("contactEmail")]
    public string? ContactEmail { get; set; }


    [GraphQLDescription("Contact phone for the organization public.")]
    [GraphQLName("contactPhone")]
    public string? ContactPhone { get; set; }


    [GraphQLDescription("Physical address for the organization public.")]
    [GraphQLName("physicalAddress")]
    public OrganizationPhysicalAddressDetails? PhysicalAddress { get; set; }


    [GraphQLDescription("Resource types for the organization public.")]
    [GraphQLName("resourceTypes")]
    public IEnumerable<OrganizationTagDetails> ResourceTypes { get; set; } = [];


    [GraphQLDescription("Location space types for the organization public.")]
    [GraphQLName("locationSpaceTypes")]
    public IEnumerable<OrganizationTagDetails> LocationSpaceTypes { get; set; } = [];


    [GraphQLDescription("Amenities for the organization public.")]
    [GraphQLName("amenities")]
    public IEnumerable<OrganizationTagDetails> Amenities { get; set; } = [];


    [GraphQLDescription("Images displayed for the organization public listing.")]
    [GraphQLName("featureImages")]
    public IEnumerable<CdnImageFile> FeatureImages { get; set; } = [];


    [GraphQLDescription("Marketplace listing metadata for the organization public.")]
    [GraphQLName("marketplaceListingMetadata")]
    public ListingMetadata MarketplaceListingMetadata { get; set; } = ListingMetadata.Empty;

    [GraphQLDescription("Returns custom tags for this OrganizationPublic.")]
    [UseResolverScope]
    public async Task<Connection<OrganizationTagEdge>> CustomTagsAsync(
        [GraphQLDescription("Cursor after which to continue the result set.")]
        string? after,
        [GraphQLDescription("Maximum number of results to return after the cursor.")]
        int? first,
        [GraphQLDescription("Cursor before which to continue the result set.")]
        string? before,
        [GraphQLDescription("Maximum number of results to return before the cursor.")]
        int? last,
        [GraphQLDescription("Filters to apply to the returned tags or zones.")]
        CustomTagOrganizationTagWhereInput? where,
        [GraphQLDescription("Ordering rules for the returned items.")]
        IEnumerable<OrganizationTagOrderInput>? orderBy,
        [Parent]
        OrganizationPublicDetails organization,
        [Service]
        ITagService tagService,
        [Service]
        IGraphQlMapper graphQlMapper,
        CancellationToken cancellationToken) =>
        await OrganizationTagsAsync(
            after,
            first,
            before,
            last,
            new TagSearchCriteria(
                organization.Id,
                organization.CustomDomain,
                [OrganizationTagTypeConstants.Custom],
                where?.NameContains),
            orderBy,
            tagService,
            graphQlMapper,
            cancellationToken);

    [GraphQLDescription("Returns zones for this OrganizationPublic.")]
    [UseResolverScope]
    public async Task<Connection<OrganizationTagEdge>> ZonesAsync(
        [GraphQLDescription("Cursor after which to continue the result set.")]
        string? after,
        [GraphQLDescription("Maximum number of results to return after the cursor.")]
        int? first,
        [GraphQLDescription("Cursor before which to continue the result set.")]
        string? before,
        [GraphQLDescription("Maximum number of results to return before the cursor.")]
        int? last,
        [GraphQLDescription("Filters to apply to the returned tags or zones.")]
        ZoneOrganizationTagWhereInput? where,
        [GraphQLDescription("Ordering rules for the returned items.")]
        IEnumerable<OrganizationTagOrderInput>? orderBy,
        [Parent]
        OrganizationPublicDetails organization,
        [Service]
        ITagService tagService,
        [Service]
        IGraphQlMapper graphQlMapper,
        CancellationToken cancellationToken) =>
        await OrganizationTagsAsync(
            after,
            first,
            before,
            last,
            new TagSearchCriteria(
                organization.Id,
                organization.CustomDomain,
                [OrganizationTagTypeConstants.Zone],
                where?.NameContains),
            orderBy,
            tagService,
            graphQlMapper,
            cancellationToken);

    private async Task<Connection<OrganizationTagEdge>> OrganizationTagsAsync(
        string? after,
        int? first,
        string? before,
        int? last,
        TagSearchCriteria tagSearchCriteria,
        IEnumerable<OrganizationTagOrderInput>? orderBy,
        ITagService tagService,
        IGraphQlMapper graphQlMapper,
        CancellationToken cancellationToken)
    {
        var (paginatedInfo, edges, totalCount) = await tagService.GetPaginatedTagsAsync(
            new PaginationInputParam(after, first, before, last),
            tagSearchCriteria,
            [.. orderBy.ToSafeCollection().Select(item => new TagOrder(item.Direction, item.Field))],
            true,
            cancellationToken);

        return new Connection<OrganizationTagEdge>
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
