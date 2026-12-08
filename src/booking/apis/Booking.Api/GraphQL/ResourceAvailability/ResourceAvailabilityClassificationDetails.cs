using Booking.Shared.Models;
using HotChocolate;

namespace Booking.Api.GraphQL.ResourceAvailability;

[GraphQLName("ResourceAvailabilityClassificationDetails")]
[GraphQLDescription("Detailed information about resource availability classification.")]
public class ResourceAvailabilityClassificationDetails
{
    [GraphQLDescription("Classification used to distinguish this resource availability classification.")]
    [GraphQLName("type")]
    public ResourceAvailabilityClassification Type { get; set; }


    [GraphQLDescription("Display name shown for the resource availability classification.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;
}
