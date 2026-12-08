using HotChocolate;

namespace Location.Api.GraphQL.Location;

[GraphQLName("OpeningHours")]
[GraphQLDescription("Opening hours for a location on a given day.")]
public class OpeningHours
{
    [GraphQLDescription("Week opening hours for the opening hours.")]
    [GraphQLName("weekOpeningHours")]
    public WeekOpeningHours WeekOpeningHours { get; set; } = new();


    [GraphQLDescription("Closed dates for the opening hours.")]
    [GraphQLName("closedDates")]
    public IEnumerable<DateTimeOffset> ClosedDates { get; set; } = [];


    [GraphQLDescription("Dates with varied opening hours for the opening hours.")]
    [GraphQLName("datesWithVariedOpeningHours")]
    public IEnumerable<VariedDateOpeningHours> DatesWithVariedOpeningHours { get; set; } = [];
}
