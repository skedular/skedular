using HotChocolate;

// ReSharper disable ClassNeverInstantiated.Global

namespace Organization.Api.GraphQL.Analytics;

[GraphQLName("OrganizationAnalytics")]
[GraphQLDescription("Booking and attendance metrics calculated for an organization and time range.")]
public class OrganizationAnalytics
{
    [GraphQLDescription("Attendance percentages for organization members during the selected period.")]
    [GraphQLName("memberAttendancePercentage")]
    public IEnumerable<OrganizationMemberAttendancePercentage> MemberAttendancePercentage { get; set; } = [];

    [GraphQLDescription("Daily booking totals for the requested period.")]
    [GraphQLName("dailyBookingsTotals")]
    public IEnumerable<OrganizationDailyBookingsTotal> DailyBookingsTotals { get; set; } = [];
}
