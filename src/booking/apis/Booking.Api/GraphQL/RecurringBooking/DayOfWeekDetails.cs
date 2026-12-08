using HotChocolate;

namespace Booking.Api.GraphQL.RecurringBooking;

[GraphQLName("DayOfWeekDetails")]
[GraphQLDescription("Detailed information about day of week.")]
public class DayOfWeekDetails
{
    [GraphQLDescription("Day of week for the day of week.")]
    [GraphQLName("dayOfWeek")]
    public DayOfWeek DayOfWeek { get; set; }


    [GraphQLDescription("Display name shown for the day of week.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;
}
