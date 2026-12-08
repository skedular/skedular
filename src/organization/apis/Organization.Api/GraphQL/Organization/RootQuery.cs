using Api.Shared.Services.Models;
using Enterprise.Shared;
using Enterprise.Shared.GraphQL.Types;
using Enterprise.Shared.Pagination;
using HotChocolate;
using HotChocolate.Types;
using HotChocolate.Types.Composite;
using HotChocolate.Types.Relay;
using Organization.Api.GraphQL.Xero;
using Organization.Api.Mappers;
using Organization.Api.Services;
using Organization.Shared.Models;
using Organization.Shared.Services.Cache;

namespace Organization.Api.GraphQL.Organization;

[QueryType]
[GraphQLDescription("Organization GraphQL query operations.")]
public class RootQuery(IGraphQlMapper graphQlMapper)
{
    [GraphQLDescription("Lists the available organization types.")]
    public IEnumerable<OrganizationTypeDetails> OrganizationTypes() =>
    [
        new()
        {
            Type = OrganizationType.Private,
            Name = OrganizationTypeConstants.Private.ToOrganizationTypeName(),
        },
        new()
        {
            Type = OrganizationType.Marketplace,
            Name = OrganizationTypeConstants.Marketplace.ToOrganizationTypeName(),
        },
        new()
        {
            Type = OrganizationType.Host,
            Name = OrganizationTypeConstants.Host.ToOrganizationTypeName(),
        },
    ];

    [GraphQLDescription("Lists the available organization billing cycles.")]
    public IEnumerable<OrganizationBillingCycleDetails> OrganizationBillingCycles() =>
    [
        new()
        {
            Type = OrganizationBillingCycle.Weekly,
            Name = OrganizationBillingCycle.Weekly.ToOrganizationBillingCycleName(),
        },
        new()
        {
            Type = OrganizationBillingCycle.Fortnightly,
            Name = OrganizationBillingCycle.Fortnightly.ToOrganizationBillingCycleName(),
        },
        new()
        {
            Type = OrganizationBillingCycle.Monthly,
            Name = OrganizationBillingCycle.Monthly.ToOrganizationBillingCycleName(),
        },
    ];

    [GraphQLDescription("Lists the available Xero billing modes.")]
    public IEnumerable<OrganizationXeroBillingModeDetails> OrganizationXeroBillingModes() =>
    [
        new()
        {
            Type = OrganizationXeroBillingMode.Disabled,
            Name = OrganizationXeroBillingMode.Disabled.ToOrganizationXeroBillingModeName(),
        },
        new()
        {
            Type = OrganizationXeroBillingMode.Enabled,
            Name = OrganizationXeroBillingMode.Enabled.ToOrganizationXeroBillingModeName(),
        },
        new()
        {
            Type = OrganizationXeroBillingMode.RepeatingInvoices,
            Name = OrganizationXeroBillingMode.RepeatingInvoices.ToOrganizationXeroBillingModeName(),
        },
    ];

    [UseResolverScope]
    [GraphQLDescription("Returns active organization terms of use using the supplied identifiers and current caller access.")]
    public async Task<OrganizationTermsOfUse> ActiveOrganizationTermsOfUseAsync(
        [Service]
        IOrganizationTermsOfUseService organizationTermsOfUseService,
        CancellationToken cancellationToken) =>
        graphQlMapper.MapTo(await organizationTermsOfUseService.GetActiveTermsOfUseAsync(cancellationToken))!;

    [UseResolverScope]
    [GraphQLDescription("Returns organization industry main categories references using the supplied identifiers and current caller access.")]
    public async Task<IEnumerable<OrganizationIndustryMainCategoryReferenceDetails>> OrganizationIndustryMainCategoriesReferencesAsync(
        [Service]
        IIndustryMainCategoryService industryMainCategoryService,
        CancellationToken cancellationToken) =>
        graphQlMapper.MapTo(await industryMainCategoryService.GetAllAsync(cancellationToken));

    [UseResolverScope]
    [GraphQLDescription("Returns organization using the supplied identifiers and current caller access.")]
    public async Task<OrganizationDetails?> OrganizationAsync(
        [GraphQLDescription("Unique identifier of the record requested by this operation.")]
        string? id,
        [GraphQLDescription("Custom domain of the organization used to scope the request.")]
        string? customDomain,
        [Service]
        IOrganizationService organizationService,
        CancellationToken cancellationToken) =>
        graphQlMapper.MapTo(await organizationService.GetByIdOrCustomDomainAsync(id, customDomain, false, cancellationToken));

    [UseResolverScope]
    [GraphQLDescription("Returns organization public using the supplied identifiers and current caller access.")]
    public async Task<OrganizationPublicDetails?> OrganizationPublicAsync(
        [GraphQLDescription("Unique identifier of the record requested by this operation.")]
        string? id,
        [GraphQLDescription("Custom domain of the organization used to scope the request.")]
        string? customDomain,
        [Service]
        IOrganizationService organizationService,
        CancellationToken cancellationToken) =>
        graphQlMapper.MapToPublic(await organizationService.GetByIdOrCustomDomainPublicAsync(id, customDomain, cancellationToken));

    [UseResolverScope]
    [Lookup]
    [Internal]
    [GraphQLDescription("Returns organization by id using the supplied identifiers and current caller access.")]
    public async Task<OrganizationDetails?> OrganizationByIdAsync(
        [GraphQLDescription("Unique identifier of the record requested by this operation.")] [ID]
        string id,
        [Service]
        IOrganizationService organizationService,
        CancellationToken cancellationToken) =>
        graphQlMapper.MapTo(await organizationService.GetByIdOrCustomDomainAsync(id, null, true, cancellationToken));

    [UseResolverScope]
    [GraphQLDescription("Returns organizations using the supplied identifiers and current caller access.")]
    public async Task<Connection<OrganizationEdge>> OrganizationsAsync(
        [GraphQLDescription("Pagination cursor after which to return results.")]
        string? after,
        [GraphQLDescription("Maximum number of results to return after the cursor.")]
        int? first,
        [GraphQLDescription("Pagination cursor before which to return results.")]
        string? before,
        [GraphQLDescription("Maximum number of results to return before the cursor.")]
        int? last,
        [GraphQLDescription("Filters to apply to the results.")]
        OrganizationWhereInput where,
        [GraphQLDescription("Ordering rules for the results.")]
        IEnumerable<OrganizationOrderInput>? orderBy,
        [Service]
        IOrganizationService organizationService,
        CancellationToken cancellationToken)
    {
        var (paginatedInfo, edges, totalCount) = await organizationService.GetPaginatedOrganizationsAsync(
            new PaginationInputParam(after, first, before, last),
            new OrganizationSearchCriteria(where.NameContains, null),
            [.. orderBy.ToSafeCollection().Select(item => new OrganizationOrder(item.Direction, item.Field))],
            cancellationToken);

        return new Connection<OrganizationEdge>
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
    [GraphQLDescription("Returns records belonging to the current customer, subject to organization access.")]
    public async Task<IEnumerable<MyOrganizationDetails>> MyOrganizationsAsync(
        [GraphQLDescription("Types used to select myOrganizations.")]
        IEnumerable<OrganizationType>? types,
        [Service]
        ICachedCustomerService cachedCustomerService,
        [Service]
        IOrganizationService organizationService,
        CancellationToken cancellationToken)
    {
        if (!await cachedCustomerService.DoesCustomerExistAsync(cancellationToken))
        {
            return [];
        }

        var organizations = graphQlMapper.MapTo(await organizationService.GetMyOrganizationsAsync(cancellationToken));
        var typeFilters = types?.ToHashSet();

        return typeFilters is null || typeFilters.Count == 0
            ? organizations
            : organizations.Where(organization => typeFilters.Contains(organization.Type.Type));
    }
}
