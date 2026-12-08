using Enterprise.Shared.GraphQL.Types;
using HotChocolate;
using Organization.Api.GraphQL.Organization;

namespace Organization.Api.GraphQL.PhysicalAddress;

[GraphQLName("OrganizationPhysicalAddressDetails")]
[GraphQLDescription("Detailed information about organization physical address.")]
public class OrganizationPhysicalAddressDetails : Node
{
    [GraphQLDescription("Osm type for the organization physical address.")]
    [GraphQLName("osmType")]
    public string? OsmType { get; set; }


    [GraphQLDescription("Osm id for the organization physical address.")]
    [GraphQLName("osmId")]
    public string? OsmId { get; set; }


    [GraphQLDescription("Place id for the organization physical address.")]
    [GraphQLName("placeId")]
    public string? PlaceId { get; set; }


    [GraphQLDescription("Longitude for the organization physical address.")]
    [GraphQLName("longitude")]
    public double? Longitude { get; set; }


    [GraphQLDescription("Latitude for the organization physical address.")]
    [GraphQLName("latitude")]
    public double? Latitude { get; set; }


    [GraphQLDescription("Formatted address for the organization physical address.")]
    [GraphQLName("formattedAddress")]
    public string? FormattedAddress { get; set; }


    [GraphQLDescription("Multilines formatted address for the organization physical address.")]
    [GraphQLName("multilinesFormattedAddress")]
    public string? MultilinesFormattedAddress { get; set; }


    [GraphQLDescription("Address line1 for the organization physical address.")]
    [GraphQLName("addressLine1")]
    public string AddressLine1 { get; set; } = string.Empty;


    [GraphQLDescription("Address line2 for the organization physical address.")]
    [GraphQLName("addressLine2")]
    public string? AddressLine2 { get; set; }


    [GraphQLDescription("Suburb for the organization physical address.")]
    [GraphQLName("suburb")]
    public string? Suburb { get; set; }


    [GraphQLDescription("City for the organization physical address.")]
    [GraphQLName("city")]
    public string? City { get; set; } = string.Empty;


    [GraphQLDescription("Province for the organization physical address.")]
    [GraphQLName("province")]
    public string? Province { get; set; }


    [GraphQLDescription("Zipcode for the organization physical address.")]
    [GraphQLName("zipcode")]
    public string Zipcode { get; set; } = string.Empty;


    [GraphQLDescription("Country in which the organization physical address is located.")]
    [GraphQLName("country")]
    public string Country { get; set; } = string.Empty;


    [GraphQLDescription("Country code for the organization physical address address.")]
    [GraphQLName("countryCode")]
    public string? CountryCode { get; set; }


    [GraphQLDescription("Organization that owns or scopes the organization physical address.")]
    [GraphQLName("organization")]
    public OrganizationDetails Organization { get; set; } = new();
}
