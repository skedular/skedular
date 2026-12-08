using HotChocolate;

namespace Booking.Api.GraphQL.ResourceAvailability;

[GraphQLName("BookingWindowDetails")]
[GraphQLDescription("Detailed information about booking window.")]
public class BookingWindowDetails
{
    [GraphQLDescription("Identifiers for the related booking record.")]
    [GraphQLName("bookingId")]
    public string BookingId { get; set; } = string.Empty;


    [GraphQLDescription("Time boundary for from.")]
    [GraphQLName("from")]
    public DateTimeOffset From { get; set; }


    [GraphQLDescription("Time boundary for until.")]
    [GraphQLName("until")]
    public DateTimeOffset Until { get; set; }


    [GraphQLDescription("Is recurring for the booking window.")]
    [GraphQLName("isRecurring")]
    public bool IsRecurring { get; set; }


    [GraphQLDescription("Is checked in for the booking window.")]
    [GraphQLName("isCheckedIn")]
    public bool IsCheckedIn { get; set; }


    [GraphQLDescription("Booked by name for the booking window.")]
    [GraphQLName("bookedByName")]
    public string? BookedByName { get; set; }


    [GraphQLDescription("Identifiers for the related booked by user record.")]
    [GraphQLName("bookedByUserId")]
    public string? BookedByUserId { get; set; }


    [GraphQLDescription("Notes for the booking window.")]
    [GraphQLName("notes")]
    public string? Notes { get; set; }
}
