using HotChocolate;

namespace Organization.Api.GraphQL.Analytics;

[GraphQLName("OrganizationDailyBookingsTotal")]
[GraphQLDescription("Detailed information about organization daily bookings total.")]
public class OrganizationDailyBookingsTotal
{
    [GraphQLDescription("Date associated with the organization daily bookings total event.")]
    [GraphQLName("date")]
    public DateTimeOffset Date { get; set; }


    [GraphQLDescription("Total for the organization daily bookings total.")]
    [GraphQLName("total")]
    public int Total { get; set; }
}
