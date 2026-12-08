using Booking.Api.Mappers;
using Booking.Api.Services;
using Booking.Shared.Models;
using Enterprise.Shared;
using Enterprise.Shared.GraphQL.Types;
using Enterprise.Shared.Pagination;
using Enterprise.Shared.Sanitization;
using HotChocolate;
using HotChocolate.Types;
using HotChocolate.Types.Composite;
using HotChocolate.Types.Relay;

namespace Booking.Api.GraphQL.RecurringBooking;

[QueryType]
[GraphQLDescription("Queries for bookings, refunds, entitlements, subscriptions, payments, and resource availability.")]
public class RootQuery(IGraphQlMapper graphQlMapper)
{
    [UseResolverScope]
    [GraphQLDescription("Returns the recurring booking identified by the supplied booking ID.")]
    public async Task<RecurringBookingDetails?> RecurringBookingAsync(
        [GraphQLDescription("Unique identifier of the record requested by this operation.")] string id,
        [Service] IRecurringBookingService recurringBookingService,
        CancellationToken cancellationToken) =>
        graphQlMapper.MapTo(await recurringBookingService.GetByIdAsync(id, cancellationToken));

    [UseResolverScope]
    [Lookup]
    [Internal]
    [GraphQLDescription("Returns recurring booking by id matching the supplied criteria.")]
    public async Task<RecurringBookingDetails?> RecurringBookingByIdAsync(
        [ID] [GraphQLDescription("Identifier of the item to retrieve or modify.")]
        string id,
        [Service]
        IRecurringBookingService recurringBookingService,
        CancellationToken cancellationToken) =>
        await RecurringBookingAsync(id, recurringBookingService, cancellationToken);

    [UseResolverScope]
    [GraphQLDescription("Returns recurring bookings matching the supplied criteria.")]
    public async Task<Connection<RecurringBookingEdge>> RecurringBookingsAsync(
        [GraphQLDescription("Cursor after which to return results.")]
        string? after,
        [GraphQLDescription("Maximum number of results to return after the cursor.")]
        int? first,
        [GraphQLDescription("Cursor before which to return results.")]
        string? before,
        [GraphQLDescription("Maximum number of results to return before the cursor.")]
        int? last,
        [GraphQLDescription("Filters to apply to the results.")]
        RecurringBookingWhereInput where,
        [GraphQLDescription("Ordering rules for the results.")]
        IEnumerable<RecurringBookingOrderInput>? orderBy,
        [Service]
        IRecurringBookingService recurringBookingService,
        CancellationToken cancellationToken)
    {
        where.TeamIds = where.TeamIds.RemoveInvalidIds();
        where.CustomerIds = where.CustomerIds.RemoveInvalidIds();

        var (paginatedInfo, edges, totalCount) = await recurringBookingService.GetPaginatedRecurringBookingsAsync(
            new PaginationInputParam(after, first, before, last),
            new RecurringBookingSearchCriteria(
                where.FromGt,
                where.FromGte,
                where.FromLt,
                where.FromLte,
                where.ToGt,
                where.ToGte,
                where.ToLt,
                where.ToLte,
                where.NameContains,
                where.Category,
                where.Channel,
                where.IncludeMineOnly,
                where.IncludeFutureBookingsOnly,
                where.OrganizationId,
                where.OrganizationCustomDomain,
                where.TeamIds.ToSafeCollection(),
                where.CustomerIds.ToSafeCollection()),
            [.. orderBy.ToSafeCollection().Select(item => new RecurringBookingOrder(item.Direction, item.Field))],
            false,
            cancellationToken);

        return new Connection<RecurringBookingEdge>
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
    [GraphQLDescription("Returns all recurring bookings matching the supplied criteria.")]
    public async Task<IEnumerable<RecurringBookingDetails>> AllRecurringBookingsAsync(
        [GraphQLDescription("Filters to apply to the results.")]
        RecurringBookingWhereInput where,
        [Service]
        IRecurringBookingService recurringBookingService,
        CancellationToken cancellationToken)
    {
        var result = await RecurringBookingsAsync(null, null, null, null, where, [], recurringBookingService, cancellationToken);
        return result.Edges.Select(item => item.Node);
    }
}
