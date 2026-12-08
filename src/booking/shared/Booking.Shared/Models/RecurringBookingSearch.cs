using Api.Shared.Services.Models;
using Enterprise.Shared.Pagination;
using HotChocolate;

namespace Booking.Shared.Models;

public record RecurringBookingSearchCriteria(
    DateTimeOffset? FromGt,
    DateTimeOffset? FromGte,
    DateTimeOffset? FromLt,
    DateTimeOffset? FromLte,
    DateTimeOffset? ToGt,
    DateTimeOffset? ToGte,
    DateTimeOffset? ToLt,
    DateTimeOffset? ToLte,
    string? NameContains,
    BookingCategory? Category,
    BookingChannel? Channel,
    bool? IncludeMineOnly,
    bool? IncludeFutureBookingsOnly,
    string? OrganizationId,
    string? OrganizationCustomDomain,
    IReadOnlyList<string> TeamIds,
    IReadOnlyList<string> CustomerIds);

public record RecurringBookingAccessScope(
    IReadOnlyList<string> OrganizationIds,
    IReadOnlyList<string> TeamIds);

public record RecurringBookingOrder(OrderDirection Direction, RecurringBookingOrderField Field);

[GraphQLDescription("Values that describe recurring booking in the Booking API.")]
public enum RecurringBookingOrderField
{
    [GraphQLDescription("Sort results by from.")]
    From,

    [GraphQLDescription("To.")]
    To,

    [GraphQLDescription("Category.")]
    Category,

    [GraphQLDescription("Channel.")]
    Channel,
}
