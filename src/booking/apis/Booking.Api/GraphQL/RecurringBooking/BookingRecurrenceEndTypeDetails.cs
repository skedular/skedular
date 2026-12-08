using Booking.Shared.Models;
using HotChocolate;

namespace Booking.Api.GraphQL.RecurringBooking;

[GraphQLName("BookingRecurrenceEndTypeDetails")]
[GraphQLDescription("Booking recurrence end type value and display label.")]
public class BookingRecurrenceEndTypeDetails
{
    [GraphQLDescription("End type for the booking recurrence end type.")]
    [GraphQLName("endType")]
    public RecurringBookingEndType EndType { get; set; }


    [GraphQLDescription("Display name shown for the booking recurrence end type.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;
}
