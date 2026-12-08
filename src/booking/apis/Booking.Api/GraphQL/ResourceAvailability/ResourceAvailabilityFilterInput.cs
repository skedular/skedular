using Booking.Shared.Models;
using HotChocolate;

namespace Booking.Api.GraphQL.ResourceAvailability;

[GraphQLName("ResourceAvailabilityFilterInput")]
[GraphQLDescription("Input values for resource availability filter operations.")]
public class ResourceAvailabilityFilterInput
{
    [GraphQLDescription("Time boundary for date.")]
    [GraphQLName("date")]
    public required DateOnly Date { get; set; }


    [GraphQLDescription("Organization custom domain used to scope the request.")]
    [GraphQLName("organizationCustomDomain")]
    public string OrganizationCustomDomain { get; set; } = string.Empty;


    [GraphQLDescription("Identifiers for the related location record.")]
    [GraphQLName("locationIds")]
    public IEnumerable<string> LocationIds { get; set; } = [];


    [GraphQLDescription("Identifiers for the related floor record.")]
    [GraphQLName("floorId")]
    public string? FloorId { get; set; }


    [GraphQLDescription("Identifiers for the related zone record.")]
    [GraphQLName("zoneId")]
    public string? ZoneId { get; set; }


    [GraphQLDescription("Resource type value to set on the resource availability filter request.")]
    [GraphQLName("resourceType")]
    public string? ResourceType { get; set; }


    [GraphQLDescription("Statuses value to set on the resource availability filter request.")]
    [GraphQLName("statuses")]
    public IEnumerable<ResourceAvailabilityClassification> Statuses { get; set; } = [];
}
