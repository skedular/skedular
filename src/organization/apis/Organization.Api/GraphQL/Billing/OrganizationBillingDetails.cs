using Enterprise.Shared.GraphQL.Types;
using HotChocolate;

namespace Organization.Api.GraphQL.Billing;

[GraphQLName("OrganizationBillingDetails")]
[GraphQLDescription("Detailed information about organization billing.")]
public class OrganizationBillingDetails : Node
{
    [GraphQLDescription("Company name for the organization billing.")]
    [GraphQLName("companyName")]
    public string? CompanyName { get; set; }


    [GraphQLDescription("Email address associated with the organization billing.")]
    [GraphQLName("email")]
    public string Email { get; set; } = string.Empty;


    [GraphQLDescription("Osm type for the organization billing.")]
    [GraphQLName("osmType")]
    public string? OsmType { get; set; }


    [GraphQLDescription("Osm id for the organization billing.")]
    [GraphQLName("osmId")]
    public string? OsmId { get; set; }


    [GraphQLDescription("Place id for the organization billing.")]
    [GraphQLName("placeId")]
    public string? PlaceId { get; set; }


    [GraphQLDescription("Longitude for the organization billing.")]
    [GraphQLName("longitude")]
    public double? Longitude { get; set; }


    [GraphQLDescription("Latitude for the organization billing.")]
    [GraphQLName("latitude")]
    public double? Latitude { get; set; }


    [GraphQLDescription("Formatted address for the organization billing.")]
    [GraphQLName("formattedAddress")]
    public string? FormattedAddress { get; set; }


    [GraphQLDescription("Multilines formatted address for the organization billing.")]
    [GraphQLName("multilinesFormattedAddress")]
    public string? MultilinesFormattedAddress { get; set; }


    [GraphQLDescription("Address line1 for the organization billing.")]
    [GraphQLName("addressLine1")]
    public string AddressLine1 { get; set; } = string.Empty;


    [GraphQLDescription("Address line2 for the organization billing.")]
    [GraphQLName("addressLine2")]
    public string? AddressLine2 { get; set; }


    [GraphQLDescription("Suburb for the organization billing.")]
    [GraphQLName("suburb")]
    public string? Suburb { get; set; }


    [GraphQLDescription("City for the organization billing.")]
    [GraphQLName("city")]
    public string? City { get; set; } = string.Empty;


    [GraphQLDescription("Province for the organization billing.")]
    [GraphQLName("province")]
    public string? Province { get; set; }


    [GraphQLDescription("Zipcode for the organization billing.")]
    [GraphQLName("zipcode")]
    public string Zipcode { get; set; } = string.Empty;


    [GraphQLDescription("Country in which the organization billing is located.")]
    [GraphQLName("country")]
    public string Country { get; set; } = string.Empty;


    [GraphQLDescription("Country code for the organization billing address.")]
    [GraphQLName("countryCode")]
    public string? CountryCode { get; set; }
}
