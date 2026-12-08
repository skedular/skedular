using HotChocolate;

namespace Booking.Api.GraphQL.ResourceAvailability;

[GraphQLName("OrganizationAvailableResources")]
[GraphQLDescription("Detailed information about organization available resources.")]
public class OrganizationAvailableResources
{
    [GraphQLDescription("Resources count for the organization available resources.")]
    [GraphQLName("resourcesCount")]
    public int ResourcesCount { get; set; }


    [GraphQLDescription("Available resources count for the organization available resources.")]
    [GraphQLName("availableResourcesCount")]
    public int AvailableResourcesCount { get; set; }
}
