using Api.Shared.Services.Models;
using Enterprise.Shared.Pagination;
using HotChocolate;

namespace Booking.Shared.Models;

public record BookingSearchCriteria(
    DateTimeOffset? FromGt,
    DateTimeOffset? FromGte,
    DateTimeOffset? FromLt,
    DateTimeOffset? FromLte,
    DateTimeOffset? ToGt,
    DateTimeOffset? ToGte,
    DateTimeOffset? ToLt,
    DateTimeOffset? ToLte,
    string? NotesContains,
    string? NameContains,
    BookingCategory? Category,
    BookingChannel? Channel,
    IReadOnlyList<PaymentStatus> PaymentStatuses,
    bool? IncludeMineOnly,
    bool? IncludeFutureBookingsOnly,
    string? OrganizationId,
    string? OrganizationCustomDomain,
    IReadOnlyList<string> LocationIds,
    IReadOnlyList<string> TeamIds,
    IReadOnlyList<string> CustomerIds,
    IReadOnlyList<string> RecurringBookingIds,
    string? EntitlementId)
{
    public bool UpcomingAtLocation { get; init; }
    public bool LocationTimeZoneUnresolved { get; init; }
}

public record BookingAccessScope(
    IReadOnlyList<string> OrganizationIds,
    IReadOnlyList<string> LocationIds,
    IReadOnlyList<string> TeamIds);

public record BookingOrder(OrderDirection Direction, BookingOrderField Field);

[GraphQLDescription("Values that describe booking in the Booking API.")]
public enum BookingOrderField
{
    [GraphQLDescription("Sort results by from.")]
    From,

    [GraphQLDescription("To.")]
    To,

    [GraphQLDescription("Notes.")]
    Notes,

    [GraphQLDescription("Sort results by category.")]
    Category,

    [GraphQLDescription("Channel.")]
    Channel,
}
