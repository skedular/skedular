using Booking.Shared.Models;
using HotChocolate;

namespace Booking.Api.GraphQL.RecurringBooking;

[GraphQLName("BookingFrequencyDetails")]
[GraphQLDescription("Booking frequency value and display label.")]
public class BookingFrequencyDetails
{
    [GraphQLDescription("Frequency for the booking frequency.")]
    [GraphQLName("frequency")]
    public BookingFrequency Frequency { get; set; }


    [GraphQLDescription("Display name shown for the booking frequency.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;
}
