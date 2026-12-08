using HotChocolate;
using HotChocolate.Types;

namespace Booking.Api.GraphQL.Booking;

[GraphQLName("BookingResourceDetails")]
[GraphQLDescription("Detailed information about booking resource.")]
public class BookingResourceDetails
{
    [GraphQLDescription("Resource assigned to the booking resource.")]
    [GraphQLName("resource")]
    public ResourceDetails Resource { get; set; } = new();


    [GraphQLDescription("Location for the booking resource.")]
    [GraphQLName("location")]
    public LocationDetails? Location { get; set; }

    [GraphQLName("customerIds")]
    public IEnumerable<string> CustomerIds { get; set; } = [];
}

[ObjectType<BookingResourceDetails>]
public static partial class BookingResourceDetailsType
{
    static partial void Configure(IObjectTypeDescriptor<BookingResourceDetails> descriptor) => descriptor.Ignore(item => item.CustomerIds);

    [GraphQLDescription("Returns customers for this BookingResource.")]
    public static IEnumerable<CustomerDetails> GetCustomers([Parent] BookingResourceDetails item) =>
        item.CustomerIds.Select(id => new CustomerDetails(id));
}
