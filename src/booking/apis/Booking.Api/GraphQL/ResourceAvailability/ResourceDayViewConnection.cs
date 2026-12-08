using HotChocolate;

namespace Booking.Api.GraphQL.ResourceAvailability;

[GraphQLName("ResourceDayViewConnection")]
[GraphQLDescription("Paginated resource day view results with page information.")]
public class ResourceDayViewConnection
{
    [GraphQLDescription("Items for the resource day view connection.")]
    [GraphQLName("items")]
    public IEnumerable<ResourceDayViewDetails> Items { get; set; } = [];


    [GraphQLDescription("Subscription key for the resource day view connection.")]
    [GraphQLName("subscriptionKey")]
    public string SubscriptionKey { get; set; } = string.Empty;
}
