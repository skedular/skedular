using Api.Shared.Services.Models;
using Enterprise.Shared;
using Enterprise.Shared.GraphQL.Types;
using Enterprise.Shared.Pagination;
using HotChocolate;
using HotChocolate.Types;
using HotChocolate.Types.Composite;
using Organization.Api.GraphQL.Analytics;
using Organization.Api.GraphQL.Member;
using Organization.Api.GraphQL.Offering;
using Organization.Api.GraphQL.PhysicalAddress;
using Organization.Api.GraphQL.Sso;
using Organization.Api.GraphQL.Tag;
using Organization.Api.GraphQL.Xero;
using Organization.Api.Mappers;
using Organization.Api.Services;
using Organization.Shared.Models;
using OrganizationBillingDetails = Organization.Api.GraphQL.Billing.OrganizationBillingDetails;
using OrganizationTaxDetails = Organization.Api.GraphQL.TaxDetails.OrganizationTaxDetails;

namespace Organization.Api.GraphQL.Organization;

[GraphQLName("OrganizationDetails")]
[EntityKey("id")]
[Shareable]
[GraphQLDescription("Detailed information about organization.")]
public class OrganizationDetails : Node
{
    [GraphQLDescription("Custom domain configured for the organization.")]
    [GraphQLName("customDomain")]
    public string? CustomDomain { get; set; }


    [GraphQLDescription("Display name shown for the organization.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;


    [GraphQLDescription("Website for the organization.")]
    [GraphQLName("website")]
    public string? Website { get; set; }


    [GraphQLDescription("Customer facing terms and conditions url for the organization.")]
    [GraphQLName("customerFacingTermsAndConditionsUrl")]
    public string? CustomerFacingTermsAndConditionsUrl { get; set; }


    [GraphQLDescription("Logo url for the organization.")]
    [GraphQLName("logoUrl")]
    public string? LogoUrl { get; set; }


    [GraphQLDescription("Classification used to distinguish this organization.")]
    [GraphQLName("type")]
    public OrganizationTypeDetails Type { get; set; } = new();


    [GraphQLDescription("Agreed to terms of use for the organization.")]
    [GraphQLName("agreedToTermsOfUse")]
    public bool AgreedToTermsOfUse { get; set; }


    [GraphQLDescription("Terms of use for the organization.")]
    [GraphQLName("termsOfUse")]
    public OrganizationTermsOfUse? TermsOfUse { get; set; }


    [GraphQLDescription("Contact email for the organization.")]
    [GraphQLName("contactEmail")]
    public string? ContactEmail { get; set; }


    [GraphQLDescription("Contact phone for the organization.")]
    [GraphQLName("contactPhone")]
    public string? ContactPhone { get; set; }


    [GraphQLDescription("Refund notification emails for the organization.")]
    [GraphQLName("refundNotificationEmails")]
    public IEnumerable<string> RefundNotificationEmails { get; set; } = [];


    [GraphQLDescription("Is ownership verified for the organization.")]
    [GraphQLName("isOwnershipVerified")]
    public bool IsOwnershipVerified { get; set; }


    [GraphQLDescription("Physical address for the organization.")]
    [GraphQLName("physicalAddress")]
    public OrganizationPhysicalAddressDetails? PhysicalAddress { get; set; }


    [GraphQLDescription("Billing details for the organization.")]
    [GraphQLName("billingDetails")]
    public OrganizationBillingDetails? BillingDetails { get; set; }


    [GraphQLDescription("Available offerings for the organization.")]
    [GraphQLName("availableOfferings")]
    public IEnumerable<OrganizationOfferingDetails> AvailableOfferings { get; set; } = [];


    [GraphQLDescription("Active offering for the organization.")]
    [GraphQLName("activeOffering")]
    public OrganizationActiveOfferingDetails ActiveOffering { get; set; } = new();


    [GraphQLDescription("Can modify for the organization.")]
    [GraphQLName("canModify")]
    public bool CanModify { get; set; }


    [GraphQLDescription("Can delete for the organization.")]
    [GraphQLName("canDelete")]
    public bool CanDelete { get; set; }


    [GraphQLDescription("Can invite people for the organization.")]
    [GraphQLName("canInvitePeople")]
    public bool CanInvitePeople { get; set; }


    [GraphQLDescription("Can view analytics for the organization.")]
    [GraphQLName("canViewAnalytics")]
    public bool CanViewAnalytics { get; set; }


    [GraphQLDescription("Is my onboarding done for the organization.")]
    [GraphQLName("isMyOnboardingDone")]
    public bool IsMyOnboardingDone { get; set; }


    [GraphQLDescription("Resource types for the organization.")]
    [GraphQLName("resourceTypes")]
    public IEnumerable<OrganizationTagDetails> ResourceTypes { get; set; } = [];


    [GraphQLDescription("Location space types for the organization.")]
    [GraphQLName("locationSpaceTypes")]
    public IEnumerable<OrganizationTagDetails> LocationSpaceTypes { get; set; } = [];


    [GraphQLDescription("Amenities for the organization.")]
    [GraphQLName("amenities")]
    public IEnumerable<OrganizationTagDetails> Amenities { get; set; } = [];


    [GraphQLDescription("Payment methods for the organization.")]
    [GraphQLName("paymentMethods")]
    public IEnumerable<OrganizationPaymentMethod> PaymentMethods { get; set; } = [];


    [GraphQLDescription("Sso settings for the organization.")]
    [GraphQLName("ssoSettings")]
    public OrganizationSsoSettingsDetails? SsoSettings { get; set; }


    [GraphQLDescription("Tax details for the organization.")]
    [GraphQLName("taxDetails")]
    public OrganizationTaxDetails? TaxDetails { get; set; }


    [GraphQLDescription("Xero connection for the organization.")]
    [GraphQLName("xeroConnection")]
    public OrganizationXeroConnectionDetails? XeroConnection { get; set; }


    [GraphQLDescription("Images displayed for the organization listing.")]
    [GraphQLName("featureImages")]
    public IEnumerable<CdnImageFile> FeatureImages { get; set; } = [];


    [GraphQLDescription("Industry sub categories for the organization.")]
    [GraphQLName("industrySubCategories")]
    public IEnumerable<OrganizationIndustrySubCategoryReferenceDetails> IndustrySubCategories { get; set; } = [];


    [GraphQLDescription("Stripe authorize existing connect account url for the organization.")]
    [GraphQLName("stripeAuthorizeExistingConnectAccountUrl")]
    public string StripeAuthorizeExistingConnectAccountUrl { get; set; } = string.Empty;


    [GraphQLDescription("Has attached payment method for the organization.")]
    [GraphQLName("hasAttachedPaymentMethod")]
    public bool HasAttachedPaymentMethod { get; set; }


    [GraphQLDescription("Marketplace listing metadata for the organization.")]
    [GraphQLName("marketplaceListingMetadata")]
    public ListingMetadata MarketplaceListingMetadata { get; set; } = ListingMetadata.Empty;


    [GraphQLDescription("Billing cycle for the organization.")]
    [GraphQLName("billingCycle")]
    public OrganizationBillingCycleDetails BillingCycle { get; set; } = new();


    [GraphQLDescription("Invoice due in days for the organization.")]
    [GraphQLName("invoiceDueInDays")]
    public int InvoiceDueInDays { get; set; }

    [GraphQLDescription("Returns members for this Organization.")]
    [UseResolverScope]
    public async Task<Connection<OrganizationMemberEdge>> MembersAsync(
        [GraphQLDescription("Cursor after which to continue the result set.")]
        string? after,
        [GraphQLDescription("Maximum number of results to return after the cursor.")]
        int? first,
        [GraphQLDescription("Cursor before which to continue the result set.")]
        string? before,
        [GraphQLDescription("Maximum number of results to return before the cursor.")]
        int? last,
        [GraphQLDescription("Filters to apply to the result set.")]
        OrganizationMemberWhereInput? where,
        [GraphQLDescription("Ordering rules for the result set.")]
        IEnumerable<OrganizationMemberOrderInput>? orderBy,
        [Parent]
        OrganizationDetails organization,
        [Service]
        IOrganizationMemberService organizationMemberService,
        [Service]
        IGraphQlMapper graphQlMapper,
        CancellationToken cancellationToken)
    {
        var (paginatedInfo, edges, totalCount) = await organizationMemberService.GetPaginatedOrganizationMembersAsync(
            new PaginationInputParam(after, first, before, last),
            new OrganizationMemberSearchCriteria(organization.Id, organization.CustomDomain, where?.NameContains, where?.CustomerId),
            [.. orderBy.ToSafeCollection().Select(item => new OrganizationMemberOrder(item.Direction, item.Field))],
            cancellationToken);

        return new Connection<OrganizationMemberEdge>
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

    [GraphQLDescription("Returns custom tags for this Organization.")]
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
        [GraphQLDescription("Filters to apply to the result set.")]
        CustomTagOrganizationTagWhereInput? where,
        [GraphQLDescription("Ordering rules for the result set.")]
        IEnumerable<OrganizationTagOrderInput>? orderBy,
        [Parent]
        OrganizationDetails organization,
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

    [GraphQLDescription("Returns zones for this Organization.")]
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
        [GraphQLDescription("Filters to apply to the result set.")]
        ZoneOrganizationTagWhereInput? where,
        [GraphQLDescription("Ordering rules for the result set.")]
        IEnumerable<OrganizationTagOrderInput>? orderBy,
        [Parent]
        OrganizationDetails organization,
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

    [GraphQLDescription("Returns product tags for this Organization.")]
    [UseResolverScope]
    public async Task<Connection<OrganizationTagEdge>> ProductTagsAsync(
        [GraphQLDescription("Cursor after which to continue the result set.")]
        string? after,
        [GraphQLDescription("Maximum number of results to return after the cursor.")]
        int? first,
        [GraphQLDescription("Cursor before which to continue the result set.")]
        string? before,
        [GraphQLDescription("Maximum number of results to return before the cursor.")]
        int? last,
        [GraphQLDescription("Filters to apply to the result set.")]
        ProductTagOrganizationTagWhereInput? where,
        [GraphQLDescription("Ordering rules for the result set.")]
        IEnumerable<OrganizationTagOrderInput>? orderBy,
        [Parent]
        OrganizationDetails organization,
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
                [OrganizationTagTypeConstants.Product],
                where?.NameContains),
            orderBy,
            tagService,
            graphQlMapper,
            cancellationToken);

    [GraphQLDescription("Returns analytics for this Organization.")]
    [UseResolverScope]
    public async Task<OrganizationAnalytics> AnalyticsAsync(
        [GraphQLDescription("Start of the time range to include.")]
        DateTimeOffset from,
        [GraphQLDescription("End of the time range to include.")]
        DateTimeOffset until,
        [Parent]
        OrganizationDetails organization,
        [Service]
        IOrganizationAnalyticsService organizationAnalyticsService,
        CancellationToken cancellationToken)
    {
        var organizationAnalytics = await organizationAnalyticsService.GetAnalyticsAsync(
            organization.Id,
            organization.CustomDomain,
            from,
            until,
            cancellationToken);
        return organizationAnalytics;
    }

    [GraphQLDescription("Returns is sso token valid for this Organization.")]
    [UseResolverScope]
    public async Task<bool> IsSsoTokenValidAsync(
        [Parent]
        OrganizationDetails organization,
        [Service]
        IOrganizationSsoService organizationSsoService,
        CancellationToken cancellationToken) =>
        await organizationSsoService.IsSsoTokenValidAsync(organization.Id, organization.CustomDomain, cancellationToken);

    [GraphQLDescription("Returns sso login url for this Organization.")]
    [UseResolverScope]
    public async Task<string> SsoLoginUrlAsync(
        [GraphQLDescription("URL to which the identity provider should return the caller.")]
        string redirectUrl,
        [Parent]
        OrganizationDetails organization,
        [Service]
        IOrganizationSsoService organizationSsoService,
        CancellationToken cancellationToken) =>
        await organizationSsoService.SsoLoginAsync(organization.Id, organization.CustomDomain, redirectUrl, cancellationToken);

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
            false,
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
