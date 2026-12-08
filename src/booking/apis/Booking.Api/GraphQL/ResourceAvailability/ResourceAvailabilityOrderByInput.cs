using Booking.Shared.Models;
using Enterprise.Shared.Pagination;
using HotChocolate;

namespace Booking.Api.GraphQL.ResourceAvailability;

[GraphQLName("ResourceAvailabilityOrderByInput")]
[GraphQLDescription("Input values for resource availability order by operations.")]
public class ResourceAvailabilityOrderByInput
{
    [GraphQLDescription("Direction in which to sort the results.")]
    [GraphQLName("direction")]
    public OrderDirection Direction { get; set; }


    [GraphQLDescription("Field by which to sort the results.")]
    [GraphQLName("field")]
    public ResourceAvailabilityOrderByField Field { get; set; }
}
