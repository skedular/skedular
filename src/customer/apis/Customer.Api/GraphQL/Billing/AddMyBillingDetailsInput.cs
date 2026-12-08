using HotChocolate;

// ReSharper disable ClassNeverInstantiated.Global

namespace Customer.Api.GraphQL.Billing;

[GraphQLName("AddMyBillingDetailsInput")]
[GraphQLDescription("Billing contact and address details to add to the signed-in customer’s profile.")]
public class AddMyBillingDetailsInput
{
    [GraphQLName("clientMutationId")]
    [GraphQLDescription("The client-provided identifier echoed in the mutation payload, if supplied.")]
    public string? ClientMutationId { get; set; }

    [GraphQLName("id")]
    [GraphQLDescription("Optional identifier for the billing record.")]
    public string? Id { get; set; }

    [GraphQLName("companyName")]
    [GraphQLDescription("The company name to use for billing.")]
    public string? CompanyName { get; set; }

    [GraphQLName("email")]
    [GraphQLDescription("The billing contact email address.")]
    public string Email { get; set; } = string.Empty;

    [GraphQLName("osmType")]
    [GraphQLDescription("The OpenStreetMap object type for the selected address.")]
    public string? OsmType { get; set; }

    [GraphQLName("osmId")]
    [GraphQLDescription("The OpenStreetMap object identifier for the selected address.")]
    public string? OsmId { get; set; }

    [GraphQLName("placeId")]
    [GraphQLDescription("The place-provider identifier for the selected address.")]
    public string? PlaceId { get; set; }

    [GraphQLName("longitude")]
    [GraphQLDescription("The longitude coordinate of the address.")]
    public double? Longitude { get; set; }

    [GraphQLName("latitude")]
    [GraphQLDescription("The latitude coordinate of the address.")]
    public double? Latitude { get; set; }

    [GraphQLName("formattedAddress")]
    [GraphQLDescription("The address formatted as a single line.")]
    public string? FormattedAddress { get; set; }

    [GraphQLName("addressLine1")]
    [GraphQLDescription("The first line of the street address.")]
    public string AddressLine1 { get; set; } = string.Empty;

    [GraphQLName("addressLine2")]
    [GraphQLDescription("The second line of the street address, if needed.")]
    public string? AddressLine2 { get; set; }

    [GraphQLName("suburb")]
    [GraphQLDescription("The suburb or district of the address.")]
    public string? Suburb { get; set; }

    [GraphQLName("city")]
    [GraphQLDescription("The city of the address.")]
    public string? City { get; set; }

    [GraphQLName("province")]
    [GraphQLDescription("The state, province, or region of the address.")]
    public string? Province { get; set; }

    [GraphQLName("zipcode")]
    [GraphQLDescription("The postal or ZIP code of the address.")]
    public string Zipcode { get; set; } = string.Empty;

    [GraphQLName("country")]
    [GraphQLDescription("The country name of the address.")]
    public string Country { get; set; } = string.Empty;

    [GraphQLName("countryCode")]
    [GraphQLDescription("The country code of the address, when available.")]
    public string? CountryCode { get; set; }
}
