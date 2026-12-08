using HotChocolate;
using Organization.Api.Models;

namespace Organization.Api.GraphQL.Billing;

[GraphQLName("UpdateOrganizationBillingDetailsInput")]
[GraphQLDescription("Input values for update organization billing details operations.")]
public class UpdateOrganizationBillingDetailsInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Identifier of the organization to which the request applies.")]
    [GraphQLName("organizationId")]
    public string? OrganizationId { get; set; }


    [GraphQLDescription("Organization custom domain used to scope the request.")]
    [GraphQLName("organizationCustomDomain")]
    public string? OrganizationCustomDomain { get; set; }


    [GraphQLDescription("Fields to update; omitted fields retain their current values.")]
    [GraphQLName("fieldsToUpdate")]
    public HashSet<OrganizationBillingDetailsPatchField> FieldsToUpdate { get; set; } = [];


    [GraphQLDescription("Company name value to set on the update organization billing details request.")]
    [GraphQLName("companyName")]
    public string? CompanyName { get; set; }


    [GraphQLDescription("Email value to set on the update organization billing details request.")]
    [GraphQLName("email")]
    public string? Email { get; set; }


    [GraphQLDescription("OpenStreetMap feature type for the address.")]
    [GraphQLName("osmType")]
    public string? OsmType { get; set; }


    [GraphQLDescription("OpenStreetMap feature identifier for the address.")]
    [GraphQLName("osmId")]
    public string? OsmId { get; set; }


    [GraphQLDescription("Place identifier returned by the geocoding provider.")]
    [GraphQLName("placeId")]
    public string? PlaceId { get; set; }


    [GraphQLDescription("Longitude coordinate of the location.")]
    [GraphQLName("longitude")]
    public double? Longitude { get; set; }


    [GraphQLDescription("Latitude coordinate of the location.")]
    [GraphQLName("latitude")]
    public double? Latitude { get; set; }


    [GraphQLDescription("Formatted address returned by the address provider.")]
    [GraphQLName("formattedAddress")]
    public string? FormattedAddress { get; set; }


    [GraphQLDescription("First line of the street address.")]
    [GraphQLName("addressLine1")]
    public string? AddressLine1 { get; set; }


    [GraphQLDescription("Second line of the street address, if present.")]
    [GraphQLName("addressLine2")]
    public string? AddressLine2 { get; set; }


    [GraphQLDescription("Suburb or neighborhood for the address.")]
    [GraphQLName("suburb")]
    public string? Suburb { get; set; }


    [GraphQLDescription("City for the address.")]
    [GraphQLName("city")]
    public string? City { get; set; }


    [GraphQLDescription("State or province for the address.")]
    [GraphQLName("province")]
    public string? Province { get; set; }


    [GraphQLDescription("Postal code for the address.")]
    [GraphQLName("zipcode")]
    public string? Zipcode { get; set; }


    [GraphQLDescription("Country for the address.")]
    [GraphQLName("country")]
    public string? Country { get; set; }


    [GraphQLDescription("Country code for the address.")]
    [GraphQLName("countryCode")]
    public string? CountryCode { get; set; }
}
