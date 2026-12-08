using HotChocolate;

namespace Organization.Api.GraphQL.Analytics;

[GraphQLName("OrganizationMemberAttendancePercentage")]
[GraphQLDescription("Member attendance percentage for a reporting date.")]
public class OrganizationMemberAttendancePercentage
{
    [GraphQLDescription("Date for which the attendance percentage was calculated.")]
    [GraphQLName("date")]
    public DateTimeOffset Date { get; set; }

    [GraphQLDescription("Percentage of the member's expected attendance completed on this date.")]
    [GraphQLName("percentage")]
    public float Percentage { get; set; }
}
