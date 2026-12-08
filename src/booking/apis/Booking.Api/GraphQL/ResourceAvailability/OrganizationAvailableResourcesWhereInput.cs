using HotChocolate;

namespace Booking.Api.GraphQL.ResourceAvailability;

[GraphQLName("OrganizationAvailableResourcesWhereInput")]
[GraphQLDescription("Input values for organization available resources where operations.")]
public class OrganizationAvailableResourcesWhereInput
{
    [GraphQLDescription("Identifiers for the related organization record.")]
    [GraphQLName("organizationId")]
    public string? OrganizationId { get; set; }


    [GraphQLDescription("Organization custom domain used to scope the request.")]
    [GraphQLName("organizationCustomDomain")]
    public string? OrganizationCustomDomain { get; set; }


    [GraphQLDescription("Time boundary for from.")]
    [GraphQLName("from")]
    public DateTimeOffset From { get; set; }


    [GraphQLDescription("Time boundary for until.")]
    [GraphQLName("until")]
    public DateTimeOffset Until { get; set; }
}
