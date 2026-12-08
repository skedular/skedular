using HotChocolate;

namespace Location.Api.GraphQL.Location;

[GraphQLName("WeekOpeningHours")]
[GraphQLDescription("Opening hours for each day of a week.")]
public class WeekOpeningHours
{
    [GraphQLDescription("Monday for the week opening hours.")]
    [GraphQLName("monday")]
    public OpeningHoursDetails Monday { get; set; } = new();


    [GraphQLDescription("Tuesday for the week opening hours.")]
    [GraphQLName("tuesday")]
    public OpeningHoursDetails Tuesday { get; set; } = new();


    [GraphQLDescription("Wednesday for the week opening hours.")]
    [GraphQLName("wednesday")]
    public OpeningHoursDetails Wednesday { get; set; } = new();


    [GraphQLDescription("Thursday for the week opening hours.")]
    [GraphQLName("thursday")]
    public OpeningHoursDetails Thursday { get; set; } = new();


    [GraphQLDescription("Friday for the week opening hours.")]
    [GraphQLName("friday")]
    public OpeningHoursDetails Friday { get; set; } = new();


    [GraphQLDescription("Saturday for the week opening hours.")]
    [GraphQLName("saturday")]
    public OpeningHoursDetails Saturday { get; set; } = new();


    [GraphQLDescription("Sunday for the week opening hours.")]
    [GraphQLName("sunday")]
    public OpeningHoursDetails Sunday { get; set; } = new();
}
