using HotChocolate;

namespace Location.Api.GraphQL.Analytics;

[GraphQLName("ResourceAvailabilityDailySnapshot")]
[GraphQLDescription("Daily resource availability totals for a location.")]
public class ResourceAvailabilityDailySnapshot
{
    [GraphQLDescription("Date associated with the resource availability daily snapshot event.")]
    [GraphQLName("date")]
    public DateTimeOffset Date { get; set; }


    [GraphQLDescription("Resource category assigned to the resource availability daily snapshot.")]
    [GraphQLName("resourceType")]
    public string ResourceType { get; set; } = string.Empty;


    [GraphQLDescription("Available count for the resource availability daily snapshot.")]
    [GraphQLName("availableCount")]
    public int AvailableCount { get; set; }


    [GraphQLDescription("Unavailable count for the resource availability daily snapshot.")]
    [GraphQLName("unavailableCount")]
    public int UnavailableCount { get; set; }


    [GraphQLDescription("Booked count for the resource availability daily snapshot.")]
    [GraphQLName("bookedCount")]
    public int BookedCount { get; set; }


    [GraphQLDescription("Available resource names for the resource availability daily snapshot.")]
    [GraphQLName("availableResourceNames")]
    public IEnumerable<string> AvailableResourceNames { get; set; } = [];


    [GraphQLDescription("Unavailable resource names for the resource availability daily snapshot.")]
    [GraphQLName("unavailableResourceNames")]
    public IEnumerable<string> UnavailableResourceNames { get; set; } = [];


    [GraphQLDescription("Booked resource names for the resource availability daily snapshot.")]
    [GraphQLName("bookedResourceNames")]
    public IEnumerable<string> BookedResourceNames { get; set; } = [];
}
