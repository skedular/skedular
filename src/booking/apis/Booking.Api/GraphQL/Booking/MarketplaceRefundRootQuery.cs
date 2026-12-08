using Api.Shared.Services;
using Booking.Api.Mappers;
using Booking.Api.Services;
using Booking.Api.Services.Authorization;
using Booking.Shared.Models;
using Booking.Shared.Services;
using Booking.Shared.Services.Cache;
using Enterprise.Shared.GraphQL.Types;
using Enterprise.Shared.Pagination;
using HotChocolate;
using HotChocolate.Types;

namespace Booking.Api.GraphQL.Booking;

[QueryType]
[GraphQLDescription("Queries for Marketplace refunds and external refund reconciliation.")]
public class MarketplaceRefundRootQuery
{
    [UseResolverScope]
    [GraphQLDescription("Returns marketplace booking refund preview.")]
    public Task<MarketplaceRefundPreviewDetails> MarketplaceBookingRefundPreviewAsync(
        [GraphQLDescription("Identifier used to scope or select the booking record.")]
        string bookingId,
        [Service]
        IMarketplaceRefundPreviewService marketplaceRefundPreviewService,
        [Service]
        IGraphQlMapper graphQlMapper,
        CancellationToken cancellationToken) =>
        MapPreviewAsync(marketplaceRefundPreviewService.GetByBookingIdAsync(bookingId, cancellationToken), graphQlMapper);

    [UseResolverScope]
    [GraphQLDescription("Returns marketplace booking subscription refund preview.")]
    public Task<MarketplaceRefundPreviewDetails> MarketplaceBookingSubscriptionRefundPreviewAsync(
        [GraphQLDescription("Identifier used to scope or select the subscription record.")]
        string subscriptionId,
        [Service]
        IMarketplaceRefundPreviewService marketplaceRefundPreviewService,
        [Service]
        IGraphQlMapper graphQlMapper,
        CancellationToken cancellationToken) =>
        MapPreviewAsync(marketplaceRefundPreviewService.GetByMarketplaceBookingSubscriptionIdAsync(subscriptionId, cancellationToken), graphQlMapper);

    [UseResolverScope]
    [GraphQLDescription("Returns marketplace refund.")]
    public Task<MarketplaceRefundDetails?> MarketplaceRefundAsync(
        [GraphQLDescription("Unique identifier of the record requested by this operation.")]
        string id,
        [Service]
        IMarketplaceRefundReadService marketplaceRefundReadService,
        [Service]
        IGraphQlMapper graphQlMapper,
        CancellationToken cancellationToken) =>
        MapRefundAsync(marketplaceRefundReadService.GetByIdAsync(id, cancellationToken), graphQlMapper);

    [UseResolverScope]
    [GraphQLDescription("Returns marketplace refunds.")]
    public async Task<IEnumerable<MarketplaceRefundDetails>> MarketplaceRefundsAsync(
        [GraphQLDescription("Custom domain of the organization used to scope the request.")]
        string organizationCustomDomain,
        [GraphQLDescription("Statuses for the query.")]
        IEnumerable<string>? statuses,
        [Service]
        IMarketplaceRefundReadService marketplaceRefundReadService,
        [Service]
        IGraphQlMapper graphQlMapper,
        CancellationToken cancellationToken) =>
    [
        .. (await marketplaceRefundReadService.GetByOrganizationCustomDomainAsync(organizationCustomDomain, statuses?.ToList(), cancellationToken))
        .Select(graphQlMapper.MapTo),
    ];

    [UseResolverScope]
    [GraphQLDescription("Returns marketplace refund queue.")]
    public async Task<Connection<MarketplaceRefundEdge>> MarketplaceRefundQueueAsync(
        [GraphQLDescription("Pagination cursor after which to return results.")]
        string? after,
        [GraphQLDescription("Maximum number of results to return after the cursor.")]
        int? first,
        [GraphQLDescription("Pagination cursor before which to return results.")]
        string? before,
        [GraphQLDescription("Maximum number of results to return before the cursor.")]
        int? last,
        [GraphQLDescription("Filters to apply to the results.")]
        MarketplaceRefundWhereInput where,
        [Service]
        IMarketplaceRefundReadService marketplaceRefundReadService,
        [Service]
        IGraphQlMapper graphQlMapper,
        CancellationToken cancellationToken)
    {
        var (paginatedInfo, edges, totalCount) = await marketplaceRefundReadService
            .GetPaginatedByOrganizationCustomDomainAsync(
                where.OrganizationCustomDomain ?? throw new ArgumentException("Organization custom domain is required.", nameof(where)),
                where.Statuses?.ToList(),
                where.Search,
                where.RequestedAtGte,
                where.RequestedAtLte,
                new PaginationInputParam(after, first, before, last),
                cancellationToken);
        return new Connection<MarketplaceRefundEdge>
        {
            PageInfo = new PageInfo
            {
                HasNextPage = paginatedInfo.HasNextPage,
                HasPreviousPage = paginatedInfo.HasPreviousPage,
                StartCursor = paginatedInfo.StartCursor,
                EndCursor = paginatedInfo.EndCursor,
            },
            Edges = edges.Select(edge => new MarketplaceRefundEdge(graphQlMapper.MapTo(edge.Node), edge.Cursor)),
            TotalCount = totalCount,
        };
    }

    private static async Task<MarketplaceRefundPreviewDetails> MapPreviewAsync(Task<MarketplaceRefundPreviewModel> task, IGraphQlMapper mapper) =>
        mapper.MapTo(await task);

    private static async Task<MarketplaceRefundDetails?> MapRefundAsync(Task<MarketplaceRefundReadModel?> task, IGraphQlMapper mapper)
    {
        var model = await task;
        return model is null ? null : mapper.MapTo(model);
    }

    [UseResolverScope]
    [GraphQLDescription("Returns marketplace external refund reconciliations.")]
    public async Task<Connection<MarketplaceExternalRefundReconciliationEdge>> MarketplaceExternalRefundReconciliationsAsync(
        [GraphQLDescription("Custom domain of the organization used to scope the request.")]
        string organizationCustomDomain,
        [GraphQLDescription("Pagination cursor after which to return results.")]
        string? after,
        [GraphQLDescription("Maximum number of results to return after the cursor.")]
        int? first,
        [GraphQLDescription("Pagination cursor before which to return results.")]
        string? before,
        [GraphQLDescription("Maximum number of results to return before the cursor.")]
        int? last,
        [GraphQLDescription("Provider for the query.")]
        string? provider,
        [GraphQLDescription("Current lifecycle status of the query.")]
        string? status,
        [Service]
        IMarketplaceRefundOperationsService marketplaceRefundOperationsService,
        [Service]
        IOrganizationAuthorizationService organizationAuthorizationService,
        [Service]
        ICachedOrganizationService cachedOrganizationService,
        [Service]
        ICachedCustomerService cachedCustomerService,
        CancellationToken cancellationToken) =>
        await GetAuthorizedExternalRefundsAsync(organizationCustomDomain, marketplaceRefundOperationsService, organizationAuthorizationService,
            cachedOrganizationService,
            cachedCustomerService,
            new PaginationInputParam(after, first, before, last),
            provider,
            status,
            cancellationToken);

    [UseResolverScope]
    [GraphQLDescription("Returns marketplace unassigned external refund reconciliations.")]
    public async Task<Connection<MarketplaceExternalRefundReconciliationEdge>> MarketplaceUnassignedExternalRefundReconciliationsAsync(
        [GraphQLDescription("Pagination cursor after which to return results.")]
        string? after,
        [GraphQLDescription("Maximum number of results to return after the cursor.")]
        int? first,
        [GraphQLDescription("Pagination cursor before which to return results.")]
        string? before,
        [GraphQLDescription("Maximum number of results to return before the cursor.")]
        int? last,
        [GraphQLDescription("Provider for the query.")]
        string? provider,
        [GraphQLDescription("Current lifecycle status of the query.")]
        string? status,
        [Service]
        IMarketplaceRefundOperationsService marketplaceRefundOperationsService,
        [Service]
        IPlatformOperationsAuthorizationService platformOperationsAuthorizationService,
        CancellationToken cancellationToken)
    {
        if (!platformOperationsAuthorizationService.IsAuthorized())
        {
            throw new UnauthorizedAccessException();
        }

        var (paginatedInfo, edges, totalCount) = await marketplaceRefundOperationsService.GetUnassignedExternalRefundsAsync(
            provider, status, new PaginationInputParam(after, first, before, last), cancellationToken);
        return new Connection<MarketplaceExternalRefundReconciliationEdge>
        {
            PageInfo = new PageInfo
            {
                HasNextPage = paginatedInfo.HasNextPage,
                HasPreviousPage = paginatedInfo.HasPreviousPage,
                StartCursor = paginatedInfo.StartCursor,
                EndCursor = paginatedInfo.EndCursor,
            },
            Edges = edges.Select(edge => new MarketplaceExternalRefundReconciliationEdge(
                new MarketplaceExternalRefundReconciliationDetails
                {
                    Id = edge.Node.Id,
                    Provider = edge.Node.Provider.ToMarketplaceExternalRefundReconciliationProviderValue(),
                    ExternalRefundId = edge.Node.ExternalRefundId,
                    Amount = edge.Node.Amount,
                    Currency = edge.Node.Currency?.ToString().ToLowerInvariant(),
                    Status = edge.Node.Status.ToString(),
                    FirstSeenAt = edge.Node.FirstSeenAt,
                    LastSeenAt = edge.Node.LastSeenAt,
                    ResolutionReason = edge.Node.ResolutionReason,
                    ResolutionActorCustomerId = edge.Node.ResolutionActorCustomerId,
                    ResolutionCorrelationId = edge.Node.ResolutionCorrelationId,
                }, edge.Cursor)),
            TotalCount = totalCount,
        };
    }

    private static async Task<Connection<MarketplaceExternalRefundReconciliationEdge>> GetAuthorizedExternalRefundsAsync(
        string organizationCustomDomain,
        IMarketplaceRefundOperationsService marketplaceRefundOperationsService,
        IOrganizationAuthorizationService organizationAuthorizationService,
        ICachedOrganizationService cachedOrganizationService,
        ICachedCustomerService cachedCustomerService,
        PaginationInputParam paginationInputParam,
        string? provider,
        string? status,
        CancellationToken cancellationToken)
    {
        var organization = await cachedOrganizationService.GetByIdOrCustomDomainAsync(null, organizationCustomDomain, cancellationToken)
                           ?? throw new OrganizationNotFound();
        var customerId = await cachedCustomerService.GetIdAsync(cancellationToken);
        if (!await organizationAuthorizationService.CanModifyPaymentMethodAsync(organization.Id, customerId, cancellationToken))
        {
            throw new UnauthorizedAccessException();
        }

        var (paginatedInfo, edges, totalCount) = await marketplaceRefundOperationsService.GetExternalRefundsAsync(
            organization.Id, provider, status, paginationInputParam, cancellationToken);

        return new Connection<MarketplaceExternalRefundReconciliationEdge>
        {
            PageInfo = new PageInfo
            {
                HasNextPage = paginatedInfo.HasNextPage,
                HasPreviousPage = paginatedInfo.HasPreviousPage,
                StartCursor = paginatedInfo.StartCursor,
                EndCursor = paginatedInfo.EndCursor,
            },
            Edges = edges.Select(edge => new MarketplaceExternalRefundReconciliationEdge(
                new MarketplaceExternalRefundReconciliationDetails
                {
                    Id = edge.Node.Id,
                    Provider = edge.Node.Provider.ToMarketplaceExternalRefundReconciliationProviderValue(),
                    ExternalRefundId = edge.Node.ExternalRefundId,
                    Amount = edge.Node.Amount,
                    Currency = edge.Node.Currency?.ToString().ToLowerInvariant(),
                    Status = edge.Node.Status.ToString(),
                    FirstSeenAt = edge.Node.FirstSeenAt,
                    LastSeenAt = edge.Node.LastSeenAt,
                    ResolutionReason = edge.Node.ResolutionReason,
                    ResolutionActorCustomerId = edge.Node.ResolutionActorCustomerId,
                    ResolutionCorrelationId = edge.Node.ResolutionCorrelationId,
                },
                edge.Cursor)),
            TotalCount = totalCount,
        };
    }

    [GraphQLDescription("Returns marketplace refund statuses.")]
    public IEnumerable<MarketplaceRefundStatusDetails> MarketplaceRefundStatuses() =>
        Enum.GetValues<MarketplaceRefundStatus>()
            .Select(status => new MarketplaceRefundStatusDetails
            {
                Type = status,
                Name = status.ToMarketplaceRefundStatusName(),
            });

    [GraphQLDescription("Returns marketplace refund kinds.")]
    public IEnumerable<MarketplaceRefundKindDetails> MarketplaceRefundKinds() =>
        Enum.GetValues<MarketplaceRefundKind>()
            .Select(kind => new MarketplaceRefundKindDetails
            {
                Type = kind,
                Name = kind.ToString(),
            });

    [GraphQLDescription("Returns marketplace refund event types.")]
    public IEnumerable<MarketplaceRefundEventTypeDetails> MarketplaceRefundEventTypes() =>
        Enum.GetValues<MarketplaceRefundEventType>()
            .Select(eventType => new MarketplaceRefundEventTypeDetails
            {
                Type = eventType,
                Name = eventType.ToMarketplaceRefundEventTypeName(),
            });
}
