using HotChocolate;

namespace Location.Api.GraphQL.Location;

[GraphQLName("OpeningHoursDetails")]
[GraphQLDescription("A day of the week and its opening and closing times.")]
public class OpeningHoursDetails
{
    [GraphQLDescription("Closed for the opening hours.")]
    [GraphQLName("closed")]
    public bool Closed { get; set; }


    [GraphQLDescription("Open all day for the opening hours.")]
    [GraphQLName("openAllDay")]
    public bool OpenAllDay { get; set; }


    [GraphQLDescription("Start of the opening hours time range.")]
    [GraphQLName("from")]
    public string? From { get; set; }


    [GraphQLDescription("End of the opening hours time range.")]
    [GraphQLName("until")]
    public string? Until { get; set; }
}
