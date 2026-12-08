using HotChocolate;

namespace Booking.Api.GraphQL.ResourceAvailability;

[GraphQLName("AvailableResourcesWhereInput")]
[GraphQLDescription("Input values for available resources where operations.")]
public class AvailableResourcesWhereInput
{
    [GraphQLDescription("Identifiers for the related organization record.")]
    [GraphQLName("organizationId")]
    public string? OrganizationId { get; set; }


    [GraphQLDescription("Organization custom domain used to scope the request.")]
    [GraphQLName("organizationCustomDomain")]
    public string? OrganizationCustomDomain { get; set; }


    [GraphQLDescription("Identifiers for the related location record.")]
    [GraphQLName("locationId")]
    public string? LocationId { get; set; }


    [GraphQLDescription("Time boundary for from.")]
    [GraphQLName("from")]
    public DateTimeOffset From { get; set; }


    [GraphQLDescription("Time boundary for until.")]
    [GraphQLName("until")]
    public DateTimeOffset Until { get; set; }


    [GraphQLDescription("Identifiers for the related custom tag record.")]
    [GraphQLName("customTagIds")]
    public IEnumerable<string>? CustomTagIds { get; set; }


    [GraphQLDescription("Identifiers for the related zone record.")]
    [GraphQLName("zoneIds")]
    public IEnumerable<string>? ZoneIds { get; set; }


    [GraphQLDescription("Resource ids to include value to set on the available resources where request.")]
    [GraphQLName("resourceIdsToInclude")]
    public IEnumerable<string>? ResourceIdsToInclude { get; set; }


    [GraphQLDescription("Identifiers for the related product record.")]
    [GraphQLName("productId")]
    public string? ProductId { get; set; }
}
