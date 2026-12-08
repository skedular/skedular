using Api.Shared.Services.Models;
using HotChocolate;

namespace Location.Api.GraphQL.Location;

[GraphQLName("LocationWhereInput")]
[GraphQLDescription("Input values for location where operations.")]
public class LocationWhereInput
{
    [GraphQLDescription("Organization custom domain used to scope the request.")]
    [GraphQLName("organizationCustomDomain")]
    public string? OrganizationCustomDomain { get; set; }


    [GraphQLDescription("Location ids value to set on the location where request.")]
    [GraphQLName("locationIds")]
    public IEnumerable<string>? LocationIds { get; set; } = [];


    [GraphQLDescription("Text that must appear in the record name.")]
    [GraphQLName("nameContains")]
    public string? NameContains { get; set; }


    [GraphQLDescription("Organization tag identifiers used to filter the results.")]
    [GraphQLName("customTagIds")]
    public IEnumerable<string>? CustomTagIds { get; set; }


    [GraphQLDescription("Zone identifiers used to filter the results.")]
    [GraphQLName("zoneIds")]
    public IEnumerable<string>? ZoneIds { get; set; }


    [GraphQLDescription("Types value to set on the location where request.")]
    [GraphQLName("types")]
    public IEnumerable<LocationType>? Types { get; set; }


    [GraphQLDescription("Search boundaries value to set on the location where request.")]
    [GraphQLName("searchBoundaries")]
    public Polygon? SearchBoundaries { get; set; }


    [GraphQLDescription("Not contacted yet value to set on the location where request.")]
    [GraphQLName("notContactedYet")]
    public bool? NotContactedYet { get; set; }


    [GraphQLDescription("Resource type value to set on the location where request.")]
    [GraphQLName("resourceType")]
    public OrganizationTagType? ResourceType { get; set; }


    [GraphQLDescription("Product ids value to set on the location where request.")]
    [GraphQLName("productIds")]
    public IEnumerable<string>? ProductIds { get; set; }
}
