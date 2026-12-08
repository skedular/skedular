using HotChocolate;

namespace Location.Api.GraphQL.Location;

[GraphQLName("VariedDateOpeningHours")]
[GraphQLDescription("Opening hours that apply to a specific date or date range.")]
public class VariedDateOpeningHours
{
    [GraphQLDescription("Date associated with the varied date opening hours event.")]
    [GraphQLName("date")]
    public DateTimeOffset Date { get; set; }


    [GraphQLDescription("Opening hours details for the varied date opening hours.")]
    [GraphQLName("openingHoursDetails")]
    public OpeningHoursDetails OpeningHoursDetails { get; set; } = new();
}
