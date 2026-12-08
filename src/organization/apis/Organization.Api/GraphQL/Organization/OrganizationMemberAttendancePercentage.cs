using HotChocolate;

namespace Organization.Api.GraphQL.Organization;

[GraphQLName("OrganizationMemberAttendancePercentage")]
[GraphQLDescription("Detailed information about organization member attendance percentage.")]
public class OrganizationMemberAttendancePercentage
{
    [GraphQLDescription("Date associated with the organization member attendance percentage event.")]
    [GraphQLName("date")]
    public DateTimeOffset Date { get; set; }


    [GraphQLDescription("Percentage for the organization member attendance percentage.")]
    [GraphQLName("percentage")]
    public float Percentage { get; set; }
}
