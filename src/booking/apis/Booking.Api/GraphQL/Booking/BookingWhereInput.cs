using Api.Shared.Services.Models;
using HotChocolate;

namespace Booking.Api.GraphQL.Booking;

[GraphQLName("BookingWhereInput")]
[GraphQLDescription("Input values for booking where operations.")]
public class BookingWhereInput
{
    [GraphQLDescription("Upcoming at location value to set on the booking where request.")]
    [GraphQLName("upcomingAtLocation")]
    public bool? UpcomingAtLocation { get; set; }


    [GraphQLDescription("Location time zone unresolved value to set on the booking where request.")]
    [GraphQLName("locationTimeZoneUnresolved")]
    public bool? LocationTimeZoneUnresolved { get; set; }


    [GraphQLDescription("From gt value to set on the booking where request.")]
    [GraphQLName("fromGt")]
    public DateTimeOffset? FromGt { get; set; }


    [GraphQLDescription("From gte value to set on the booking where request.")]
    [GraphQLName("fromGte")]
    public DateTimeOffset? FromGte { get; set; }


    [GraphQLDescription("From lt value to set on the booking where request.")]
    [GraphQLName("fromLt")]
    public DateTimeOffset? FromLt { get; set; }


    [GraphQLDescription("From lte value to set on the booking where request.")]
    [GraphQLName("fromLte")]
    public DateTimeOffset? FromLte { get; set; }


    [GraphQLDescription("To gt value to set on the booking where request.")]
    [GraphQLName("toGt")]
    public DateTimeOffset? ToGt { get; set; }


    [GraphQLDescription("To gte value to set on the booking where request.")]
    [GraphQLName("toGte")]
    public DateTimeOffset? ToGte { get; set; }


    [GraphQLDescription("To lt value to set on the booking where request.")]
    [GraphQLName("toLt")]
    public DateTimeOffset? ToLt { get; set; }


    [GraphQLDescription("To lte value to set on the booking where request.")]
    [GraphQLName("toLte")]
    public DateTimeOffset? ToLte { get; set; }


    [GraphQLDescription("Notes contains value to set on the booking where request.")]
    [GraphQLName("notesContains")]
    public string? NotesContains { get; set; }


    [GraphQLDescription("Booking category for the requested booking.")]
    [GraphQLName("category")]
    public BookingCategory? Category { get; set; }


    [GraphQLDescription("Channel value to set on the booking where request.")]
    [GraphQLName("channel")]
    public BookingChannel? Channel { get; set; }


    [GraphQLDescription("Payment statuses value to set on the booking where request.")]
    [GraphQLName("paymentStatuses")]
    public IEnumerable<PaymentStatus>? PaymentStatuses { get; set; }


    [GraphQLDescription("Text that must appear in the record name.")]
    [GraphQLName("nameContains")]
    public string? NameContains { get; set; }


    [GraphQLDescription("Identifiers for the related organization record.")]
    [GraphQLName("organizationId")]
    public string? OrganizationId { get; set; }


    [GraphQLDescription("Organization custom domain used to scope the request.")]
    [GraphQLName("organizationCustomDomain")]
    public string? OrganizationCustomDomain { get; set; }


    [GraphQLDescription("Identifiers for the related location record.")]
    [GraphQLName("locationIds")]
    public IEnumerable<string>? LocationIds { get; set; }


    [GraphQLDescription("Identifiers for the related team record.")]
    [GraphQLName("teamIds")]
    public IEnumerable<string>? TeamIds { get; set; }


    [GraphQLDescription("Identifiers for the related customer record.")]
    [GraphQLName("customerIds")]
    public IEnumerable<string>? CustomerIds { get; set; }


    [GraphQLDescription("Identifiers for the related recurring booking record.")]
    [GraphQLName("recurringBookingIds")]
    public IEnumerable<string>? RecurringBookingIds { get; set; }


    [GraphQLDescription("Whether to limit results to records belonging to the current customer.")]
    [GraphQLName("includeMineOnly")]
    public bool? IncludeMineOnly { get; set; }


    [GraphQLDescription("Include future bookings only value to set on the booking where request.")]
    [GraphQLName("includeFutureBookingsOnly")]
    public bool? IncludeFutureBookingsOnly { get; set; }
}
