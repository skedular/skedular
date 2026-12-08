using System.Text;
using Booking.Api.GraphQL.Booking;
using Booking.Api.GraphQL.MarketplacePurchaseHistory;
using Booking.Api.GraphQL.RecurringBooking;
using Booking.Api.Mappers;
using Booking.Api.Services;
using Booking.Shared.Models;
using Booking.Shared.Services;
using Enterprise.Shared.GraphQL.Types;
using Enterprise.Shared.Pagination;
using HotChocolate;
using HotChocolate.Types;
using IMarketplaceBookingSubscriptionService = Booking.Api.Services.IMarketplaceBookingSubscriptionService;

namespace Booking.Api.GraphQL.MarketplaceBookingSubscription;

[GraphQLName("MarketplaceBookingSubscriptionDetails")]
[GraphQLDescription("Detailed information about marketplace booking subscription.")]
public class MarketplaceBookingSubscriptionDetails : Node
{
    [GraphQLDescription("Time boundary for started at.")]
    [GraphQLName("startedAt")]
    public DateTimeOffset StartedAt { get; set; }


    [GraphQLDescription("Cancelled at for the marketplace booking subscription.")]
    [GraphQLName("cancelledAt")]
    public DateTimeOffset? CancelledAt { get; set; }


    [GraphQLDescription("Next renewal at for the marketplace booking subscription.")]
    [GraphQLName("nextRenewalAt")]
    public DateTimeOffset? NextRenewalAt { get; set; }


    [GraphQLDescription("Current lifecycle status of the marketplace booking subscription.")]
    [GraphQLName("status")]
    public MarketplaceBookingSubscriptionStatusDetails Status { get; set; } = new();


    [GraphQLDescription("Whether the marketplace booking subscription renews automatically.")]
    [GraphQLName("autoRenew")]
    public bool AutoRenew { get; set; }


    [GraphQLDescription("Cancel at period end for the marketplace booking subscription.")]
    [GraphQLName("cancelAtPeriodEnd")]
    public bool CancelAtPeriodEnd { get; set; }


    [GraphQLDescription("Cancellation policy overridden for the marketplace booking subscription.")]
    [GraphQLName("cancellationPolicyOverridden")]
    public bool CancellationPolicyOverridden { get; set; }


    [GraphQLDescription("Cancellation override reason for the marketplace booking subscription.")]
    [GraphQLName("cancellationOverrideReason")]
    public string? CancellationOverrideReason { get; set; }


    [GraphQLDescription("Weekly selected days for the marketplace booking subscription.")]
    [GraphQLName("weeklySelectedDays")]
    public IEnumerable<DayOfWeek> WeeklySelectedDays { get; set; } = [];


    [GraphQLDescription("Marketplace booking linked to the marketplace booking subscription.")]
    [GraphQLName("marketplaceBooking")]
    public MarketplaceBookingDetails MarketplaceBooking { get; set; } = new();


    [GraphQLDescription("Recurring bookings for the marketplace booking subscription.")]
    [GraphQLName("recurringBookings")]
    public IEnumerable<RecurringBookingDetails> RecurringBookings { get; set; } = [];

    [GraphQLName("involvedCustomerIds")]
    public IEnumerable<string> InvolvedCustomerIds { get; set; } = [];

    [GraphQLName("involvedOrganizationIds")]
    public IEnumerable<(string Id, string CustomDomain)> InvolvedOrganizationIds { get; set; } = [];

    [GraphQLName("involvedTeamIds")]
    public IEnumerable<string> InvolvedTeamIds { get; set; } = [];

    [GraphQLName("createdByCustomerId")]
    public string? CreatedByCustomerId { get; set; }

    [GraphQLName("lastModifiedByCustomerId")]
    public string? LastModifiedByCustomerId { get; set; }

    [GraphQLName("deletedByCustomerId")]
    public string? DeletedByCustomerId { get; set; }

    [GraphQLDescription("Returns automatic payment status for this MarketplaceBookingSubscription.")]
    [GraphQLName("automaticPaymentStatus")]
    public async Task<MarketplaceAutomaticPaymentStatusDetails?> GetAutomaticPaymentStatusAsync(
        [Service]
        IMarketplaceAutomaticPaymentStatusService automaticPaymentStatusService,
        CancellationToken cancellationToken) =>
        await automaticPaymentStatusService.GetForSubscriptionAsync(Id, cancellationToken) is { } status
            ? MarketplaceAutomaticPaymentStatusDetails.From(status)
            : null;

    [GraphQLDescription("Returns history for this MarketplaceBookingSubscription.")]
    [GraphQLName("history")]
    public async Task<Connection<MarketplacePurchaseHistoryEventEdge>> GetHistoryAsync(
        [GraphQLDescription("Cursor after which to continue the subscription result set.")]
        string? after,
        [GraphQLDescription("Maximum number of results to return after the cursor.")]
        int? first,
        [GraphQLDescription("Cursor before which to continue the subscription result set.")]
        string? before,
        [GraphQLDescription("Maximum number of results to return before the cursor.")]
        int? last,
        [Service]
        IMarketplacePurchaseHistoryService historyService,
        CancellationToken cancellationToken) =>
        ToConnection(await historyService.GetEventsAsync(MarketplacePurchaseHistoryEligibleSourceType.Subscription, Id, cancellationToken), after,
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

    [GraphQLDescription("Returns booking instances for this MarketplaceBookingSubscription.")]
    [GraphQLName("bookingInstances")]
    [UseResolverScope]
    public async Task<Connection<MarketplaceBookingInstanceEdge>> GetBookingInstances(
        [GraphQLDescription("Cursor after which to continue the subscription result set.")]
        string? after,
        [GraphQLDescription("Maximum number of results to return after the cursor.")]
        int? first,
        [GraphQLDescription("Cursor before which to continue the subscription result set.")]
        string? before,
        [GraphQLDescription("Maximum number of results to return before the cursor.")]
        int? last,
        [GraphQLDescription("Start of the date range for booking instances.")]
        DateTimeOffset? from,
        [GraphQLDescription("End of the date range for booking instances.")]
        DateTimeOffset? until,
        [Service]
        IMarketplaceBookingSubscriptionService service,
        [Service]
        IGraphQlMapper graphQlMapper,
        CancellationToken cancellationToken)
    {
        var (paginatedInfo, entries, totalCount) = await service.GetPaginatedBookingInstancesAsync(
            Id, new PaginationInputParam(after, first, before, last), from, until, cancellationToken);
        var edges = entries.Select(item => new MarketplaceBookingInstanceEdge(graphQlMapper.MapTo(item.Node)!, item.Cursor)).ToList();
        return new Connection<MarketplaceBookingInstanceEdge>
        {
            Edges = edges,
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

    [GraphQLDescription("Returns linked bookings for this MarketplaceBookingSubscription.")]
    [GraphQLName("linkedBookings")]
    [UseResolverScope]
    public async Task<Connection<BookingEdge>> GetLinkedBookingsAsync(
        [GraphQLDescription("Cursor after which to continue the subscription result set.")]
        string? after,
        [GraphQLDescription("Maximum number of results to return after the cursor.")]
        int? first,
        [GraphQLDescription("Cursor before which to continue the subscription result set.")]
        string? before,
        [GraphQLDescription("Maximum number of results to return before the cursor.")]
        int? last,
        [Service]
        IBookingService bookingService,
        [Service]
        IGraphQlMapper graphQlMapper,
        CancellationToken cancellationToken)
    {
        var organization = InvolvedOrganizationIds.FirstOrDefault();
        var recurringBookingIds = RecurringBookings
            .Select(item => item.Id)
            .Where(id => !string.IsNullOrWhiteSpace(id))
            .Distinct()
            .ToArray();

        if (recurringBookingIds.Length == 0)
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

        var (paginatedInfo, entries, totalCount) = await bookingService.GetPaginatedBookingsAsync(
            new PaginationInputParam(after, first, before, last),
            new BookingSearchCriteria(
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                [],
                null,
                null,
                organization.Id,
                organization.CustomDomain,
                [],
                [],
                [],
                recurringBookingIds,
                null),
            [new BookingOrder(OrderDirection.Ascending, BookingOrderField.From)],
            false,
            cancellationToken);

        return new Connection<BookingEdge>
        {
            Edges = entries.Select(graphQlMapper.MapTo),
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

    // Kept as a non-GraphQL compatibility helper for callers that construct this
    // details object directly. The GraphQL field above always uses the repository.
    [GraphQLIgnore]
    public Connection<MarketplaceBookingInstanceEdge> GetBookingInstances(
        string? after, int? first, string? before, int? last, DateTimeOffset? from, DateTimeOffset? until)
    {
        var entries = RecurringBookings
            .Where(item => !from.HasValue || item.EndDate >= from || item.StartDate >= from)
            .Where(item => !until.HasValue || item.StartDate <= until)
            .ToList();
        var start = string.IsNullOrWhiteSpace(after)
            ? 0
            : Math.Clamp(int.TryParse(Encoding.UTF8.GetString(Convert.FromBase64String(after)), out var index) ? index + 1 : 0, 0, entries.Count);
        var count = first ?? last ?? entries.Count;
        var page = entries.Skip(start).Take(count).ToList();
        var edges = page.Select((item, index) =>
            new MarketplaceBookingInstanceEdge(item, Convert.ToBase64String(Encoding.UTF8.GetBytes((start + index).ToString())))).ToList();
        return new Connection<MarketplaceBookingInstanceEdge>
        {
            Edges = edges,
            TotalCount = entries.Count,
            PageInfo = new PageInfo
            {
                HasPreviousPage = start > 0,
                HasNextPage = start + page.Count < entries.Count,
                StartCursor = edges.FirstOrDefault()?.Cursor,
                EndCursor = edges.LastOrDefault()?.Cursor,
            },
        };
    }

    [GraphQLDescription("Returns arrears invoices for this MarketplaceBookingSubscription.")]
    [UseResolverScope]
    public async Task<IReadOnlyList<OrganizationArrearsInvoiceDetails>> GetArrearsInvoices(
        [Service]
        SubscriptionArrearsInvoicesDataLoader dataLoader,
        CancellationToken cancellationToken) =>
        await dataLoader.LoadAsync(Id, cancellationToken) ?? [];
}

[ObjectType<MarketplaceBookingSubscriptionDetails>]
public static partial class MarketplaceBookingSubscriptionDetailsType
{
    static partial void Configure(IObjectTypeDescriptor<MarketplaceBookingSubscriptionDetails> descriptor)
    {
        descriptor.Ignore(item => item.InvolvedCustomerIds);
        descriptor.Ignore(item => item.CreatedByCustomerId);
        descriptor.Ignore(item => item.LastModifiedByCustomerId);
        descriptor.Ignore(item => item.DeletedByCustomerId);
        descriptor.Ignore(item => item.InvolvedOrganizationIds);
        descriptor.Ignore(item => item.InvolvedTeamIds);
    }

    [GraphQLDescription("Returns involved customers for this MarketplaceBookingSubscription.")]
    public static IEnumerable<CustomerDetails> GetInvolvedCustomers([Parent] MarketplaceBookingSubscriptionDetails item) =>
        item.InvolvedCustomerIds.Select(id => new CustomerDetails(id));

    [GraphQLDescription("Returns created by customer for this MarketplaceBookingSubscription.")]
    public static CustomerDetails? GetCreatedByCustomer([Parent] MarketplaceBookingSubscriptionDetails item) =>
        string.IsNullOrWhiteSpace(item.CreatedByCustomerId) ? null : new CustomerDetails(item.CreatedByCustomerId);

    [GraphQLDescription("Returns last modified by customer for this MarketplaceBookingSubscription.")]
    public static CustomerDetails? GetLastModifiedByCustomer([Parent] MarketplaceBookingSubscriptionDetails item) =>
        string.IsNullOrWhiteSpace(item.LastModifiedByCustomerId) ? null : new CustomerDetails(item.LastModifiedByCustomerId);

    [GraphQLDescription("Returns deleted by customer for this MarketplaceBookingSubscription.")]
    public static CustomerDetails? GetDeletedByCustomer([Parent] MarketplaceBookingSubscriptionDetails item) =>
        string.IsNullOrWhiteSpace(item.DeletedByCustomerId) ? null : new CustomerDetails(item.DeletedByCustomerId);

    [GraphQLDescription("Returns involved organizations for this MarketplaceBookingSubscription.")]
    public static IEnumerable<OrganizationDetails> GetInvolvedOrganizations([Parent] MarketplaceBookingSubscriptionDetails item) =>
        item.InvolvedOrganizationIds.Select(tuple => new OrganizationDetails(tuple.Id, tuple.CustomDomain));

    [GraphQLDescription("Returns involved teams for this MarketplaceBookingSubscription.")]
    public static IEnumerable<TeamDetails> GetInvolvedTeams([Parent] MarketplaceBookingSubscriptionDetails item) =>
        item.InvolvedTeamIds.Select(id => new TeamDetails(id));

    [GraphQLDescription("Returns refund for this MarketplaceBookingSubscription.")]
    [UseResolverScope]
    public static Task<MarketplaceRefundDetails?> GetRefund(
        [Parent]
        MarketplaceBookingSubscriptionDetails item,
        [Service]
        MarketplaceBookingSubscriptionRefundDataLoader dataLoader,
        CancellationToken cancellationToken) =>
        dataLoader.LoadAsync(item.Id, cancellationToken);

    [GraphQLDescription("Returns failure for this MarketplaceBookingSubscription.")]
    [UseResolverScope]
    public static Task<MarketplaceBookingFailureDetails?> GetFailure(
        [Parent]
        MarketplaceBookingSubscriptionDetails item,
        [Service]
        SubscriptionFailureDataLoader dataLoader,
        CancellationToken cancellationToken) =>
        dataLoader.LoadAsync(item.Id, cancellationToken);

    [GraphQLDescription("Returns cancellation availability for this MarketplaceBookingSubscription.")]
    [UseResolverScope]
    public static async Task<MarketplaceSubscriptionCancellationAvailabilityDetails> GetCancellationAvailabilityAsync(
        [Parent]
        MarketplaceBookingSubscriptionDetails item,
        [Service]
        SubscriptionCancellationAvailabilityDataLoader dataLoader,
        CancellationToken cancellationToken)
    {
        var unavailable = new MarketplaceCancellationAvailability(false, false, false, "This subscription is not available for cancellation.");
        var availability = await dataLoader.LoadAsync(item.Id, cancellationToken) ??
                           new MarketplaceSubscriptionCancellationAvailability(unavailable, unavailable);
        return new MarketplaceSubscriptionCancellationAvailabilityDetails
        {
            Immediate = new MarketplaceCancellationAvailabilityDetails
            {
                CanCancel = availability.Immediate.CanCancel,
                RequiresReason = availability.Immediate.RequiresReason,
                IsPolicyOverride = availability.Immediate.IsPolicyOverride,
                UnavailableReason = availability.Immediate.UnavailableReason,
            },
            AtPeriodEnd = new MarketplaceCancellationAvailabilityDetails
            {
                CanCancel = availability.AtPeriodEnd.CanCancel,
                RequiresReason = availability.AtPeriodEnd.RequiresReason,
                IsPolicyOverride = availability.AtPeriodEnd.IsPolicyOverride,
                UnavailableReason = availability.AtPeriodEnd.UnavailableReason,
            },
        };
    }
}
