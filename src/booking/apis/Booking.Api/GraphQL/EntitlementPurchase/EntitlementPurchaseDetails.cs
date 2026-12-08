using Api.Shared.Services.Models;
using Booking.Api.GraphQL.Booking;
using Booking.Api.GraphQL.Entitlement;
using Booking.Api.GraphQL.MarketplacePurchaseHistory;
using Booking.Api.Mappers;
using Booking.Api.Services;
using Booking.Shared.Models;
using Booking.Shared.Models.Entitlements;
using Booking.Shared.Services;
using Booking.Shared.Services.Cache;
using Enterprise.Shared.GraphQL.Types;
using Enterprise.Shared.Pagination;
using HotChocolate;
using HotChocolate.Types;

namespace Booking.Api.GraphQL.EntitlementPurchase;

[GraphQLName("EntitlementPurchaseDetails")]
[GraphQLDescription("Detailed information about entitlement purchase.")]
public class EntitlementPurchaseDetails
{
    [GraphQLDescription("Stable identifier for this operation.")]
    public string Id { get; set; } = string.Empty;

    [GraphQLDescription("Whether the entitlement purchase renews automatically.")]
    public bool AutoRenew { get; set; }

    [GraphQLDescription("Payment state of the entitlement purchase.")]
    public string PaymentStatus { get; set; } = string.Empty;

    [GraphQLDescription("Lifecycle state for the entitlement purchase.")]
    public string LifecycleState { get; set; } = string.Empty;

    [GraphQLDescription("Payment method used for the entitlement purchase.")]
    public string PaymentMethod { get; set; } = string.Empty;

    [GraphQLDescription("Payment expiry for the entitlement purchase.")]
    public DateTimeOffset PaymentExpiry { get; set; }

    [GraphQLDescription("Service start at for the entitlement purchase.")]
    public DateTimeOffset ServiceStartAt { get; set; }

    [GraphQLDescription("Monetary amount associated with the entitlement purchase.")]
    public decimal Amount { get; set; }

    [GraphQLDescription("Currency used for the entitlement purchase amount.")]
    public string Currency { get; set; } = string.Empty;

    [GraphQLDescription("Identifiers for the related pricing record.")]
    public string PricingId { get; set; } = string.Empty;

    [GraphQLDescription("Number of credits recorded for the entitlement purchase.")]
    public int CreditQuantity { get; set; }

    [GraphQLDescription("Validity days for the entitlement purchase.")]
    public int ValidityDays { get; set; }

    [GraphQLDescription("Identifiers for the related customer record.")]
    public string CustomerId { get; set; } = string.Empty;


    [GraphQLDescription("Identifiers for the related organization record.")]
    public string OrganizationId { get; set; } = string.Empty;

    public string ProductVersionId { get; set; } = string.Empty;

    [GraphQLDescription("Identifiers for the related entitlement record.")]
    public string? EntitlementId { get; set; }

    [GraphQLDescription("Checkout return url for the entitlement purchase.")]
    public string? CheckoutReturnUrl { get; set; }

    [GraphQLDescription("Invoice number associated with the entitlement purchase.")]
    public string? InvoiceNumber { get; set; }

    [GraphQLDescription("URL for the invoice associated with the entitlement purchase.")]
    public string? InvoiceUrl { get; set; }

    [GraphQLDescription("Payment instructions for the entitlement purchase.")]
    public string? PaymentInstructions { get; set; }

    [GraphQLDescription("Payment action for the entitlement purchase.")]
    public string? PaymentAction { get; set; }

    [GraphQLDescription("Invoice email list for the entitlement purchase.")]
    public IReadOnlyList<string> InvoiceEmailList { get; set; } = [];

    [GraphQLDescription("Returns automatic payment status for this EntitlementPurchase.")]
    [GraphQLName("automaticPaymentStatus")]
    public async Task<MarketplaceAutomaticPaymentStatusDetails?> GetAutomaticPaymentStatusAsync(
        [Service]
        IMarketplaceAutomaticPaymentStatusService automaticPaymentStatusService,
        CancellationToken cancellationToken) =>
        await automaticPaymentStatusService.GetForEntitlementAsync(Id, cancellationToken) is { } status
            ? MarketplaceAutomaticPaymentStatusDetails.From(status)
            : null;

    [GraphQLDescription("Returns history for this EntitlementPurchase.")]
    [GraphQLName("history")]
    public async Task<Connection<MarketplacePurchaseHistoryEventEdge>> GetHistoryAsync(
        [GraphQLDescription("Cursor after which to continue the purchase history.")]
        string? after,
        [GraphQLDescription("Maximum number of results to return after the cursor.")]
        int? first,
        [GraphQLDescription("Cursor before which to continue the purchase history.")]
        string? before,
        [GraphQLDescription("Maximum number of results to return before the cursor.")]
        int? last,
        [Service]
        IMarketplacePurchaseHistoryService historyService,
        CancellationToken cancellationToken) =>
        ToConnection(await historyService.GetEventsAsync(MarketplacePurchaseHistoryEligibleSourceType.Entitlement, Id, cancellationToken), after,
            first, before, last);

    private static Connection<MarketplacePurchaseHistoryEventEdge> ToConnection(
        IReadOnlyList<MarketplacePurchaseHistoryEventModel> events,
        string? after,
        int? first,
        string? before,
        int? last)
    {
        var offset = after is null ? 0 : int.TryParse(after, out var parsedAfter) ? parsedAfter + 1 : 0;
        var count = first ?? Math.Max(events.Count - offset, 0);
        if (before is not null && int.TryParse(before, out var parsedBefore))
        {
            var endExclusive = Math.Clamp(parsedBefore, 0, events.Count);
            count = Math.Min(last ?? endExclusive, endExclusive);
            offset = Math.Max(endExclusive - count, 0);
        }

        var page = events.Skip(Math.Max(offset, 0)).Take(Math.Max(count, 0)).ToList();
        return new Connection<MarketplacePurchaseHistoryEventEdge>
        {
            Edges = page.Select((item, index) => new MarketplacePurchaseHistoryEventEdge(
                MarketplacePurchaseHistoryEventDetails.From(item), (offset + index).ToString())).ToList(),
            TotalCount = events.Count,
            PageInfo = new PageInfo
            {
                HasPreviousPage = offset > 0,
                HasNextPage = offset + page.Count < events.Count,
                StartCursor = page.Count == 0 ? null : offset.ToString(),
                EndCursor = page.Count == 0 ? null : (offset + page.Count - 1).ToString(),
            },
        };
    }

    [GraphQLDescription("Returns customer name for this EntitlementPurchase.")]
    public async Task<string?> CustomerNameAsync(
        [Service]
        ICachedCustomerService cachedCustomerService,
        CancellationToken cancellationToken)
    {
        var customer = await cachedCustomerService.GetByIdAsync(CustomerId, cancellationToken);
        return customer?.ToDisplayableName();
    }

    [GraphQLDescription("Returns entitlement for this EntitlementPurchase.")]
    public async Task<EntitlementDetails?> EntitlementAsync(
        [Service]
        IEntitlementReadService entitlementReadService,
        [Service]
        ICachedCustomerService cachedCustomerService,
        [Service]
        IGraphQlMapper graphQlMapper,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(EntitlementId))
        {
            return null;
        }

        var customerId = await cachedCustomerService.GetIdAsync(cancellationToken);
        EntitlementModel? entitlement;
        try
        {
            entitlement = await entitlementReadService.GetAuthorizedAsync(EntitlementId, customerId, cancellationToken);
        }
        catch (UnauthorizedAccessException)
        {
            entitlement = await entitlementReadService.GetAuthorizedForAdjustmentAsync(EntitlementId, customerId, cancellationToken);
        }

        return entitlement is null ? null : graphQlMapper.MapTo(entitlement);
    }

    [GraphQLDescription("Returns linked bookings for this EntitlementPurchase.")]
    public async Task<Connection<BookingEdge>> LinkedBookingsAsync(
        [GraphQLDescription("Cursor after which to continue the result set.")]
        string? after,
        [GraphQLDescription("Maximum number of results to return after the cursor.")]
        int? first,
        [GraphQLDescription("Cursor before which to continue the result set.")]
        string? before,
        [GraphQLDescription("Maximum number of results to return before the cursor.")]
        int? last,
        [Service]
        IEntitlementReadService entitlementReadService,
        [Service]
        ICachedCustomerService cachedCustomerService,
        [Service]
        IBookingService bookingService,
        [Service]
        IGraphQlMapper graphQlMapper,
        CancellationToken cancellationToken)
    {
        var entitlement = await GetAuthorizedEntitlementAsync(entitlementReadService, cachedCustomerService, cancellationToken);
        if (entitlement is null)
        {
            return new Connection<BookingEdge>
            {
                Edges = [],
                TotalCount = 0,
                PageInfo = new PageInfo
                {
                    HasPreviousPage = false,
                    HasNextPage = false,
                },
            };
        }

        var criteria = new BookingSearchCriteria(
            null, null, null, null, null, null, null, null, null, null, null, null, [], null, null,
            entitlement.OrganizationId, entitlement.OrganizationCustomDomain, [], [], [], [], EntitlementId);
        var (paginatedInfo, entries, totalCount) = await bookingService.GetPaginatedBookingsAsync(
            new PaginationInputParam(after, first, before, last),
            criteria,
            [new BookingOrder(OrderDirection.Ascending, BookingOrderField.From)],
            false,
            cancellationToken);

        return new Connection<BookingEdge>
        {
            Edges = entries.Select(item => new BookingEdge(graphQlMapper.MapTo(item.Node), item.Cursor)),
            TotalCount = totalCount,
            PageInfo = new PageInfo
            {
                HasPreviousPage = paginatedInfo.HasPreviousPage,
                HasNextPage = paginatedInfo.HasNextPage,
                StartCursor = paginatedInfo.StartCursor,
                EndCursor = paginatedInfo.EndCursor,
            },
        };
    }

    private async Task<EntitlementModel?> GetAuthorizedEntitlementAsync(
        IEntitlementReadService entitlementReadService,
        ICachedCustomerService cachedCustomerService,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(EntitlementId))
        {
            return null;
        }

        var customerId = await cachedCustomerService.GetIdAsync(cancellationToken);
        return await entitlementReadService.GetAuthorizedAsync(EntitlementId, customerId, cancellationToken);
    }
}

[ObjectType<EntitlementPurchaseDetails>]
public static partial class EntitlementPurchaseDetailsType
{
    static partial void Configure(IObjectTypeDescriptor<EntitlementPurchaseDetails> descriptor) => descriptor.Ignore(item => item.ProductVersionId);

    [GraphQLDescription("Returns product version for this EntitlementPurchase.")]
    public static ProductVersionDetails GetProductVersion([Parent] EntitlementPurchaseDetails item) => new(item.ProductVersionId);
}
