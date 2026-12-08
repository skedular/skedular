using Enterprise.Shared.GraphQL.Types;
using HotChocolate;

namespace Customer.Api.GraphQL.Billing;

[GraphQLName("CustomerBillingDetails")]
[GraphQLDescription("Billing contact and address information associated with a customer.")]
public class CustomerBillingDetails : Node
{
    [GraphQLName("companyName")]
    [GraphQLDescription("The company name used for billing, when provided.")]
    public string? CompanyName { get; set; }

    [GraphQLName("email")]
    [GraphQLDescription("The billing contact email address.")]
    public string Email { get; set; } = string.Empty;

    [GraphQLName("osmType")]
    [GraphQLDescription("The OpenStreetMap object type for the selected billing address.")]
    public string? OsmType { get; set; }

    [GraphQLName("osmId")]
    [GraphQLDescription("The OpenStreetMap identifier for the selected billing address.")]
    public string? OsmId { get; set; }

    [GraphQLName("placeId")]
    [GraphQLDescription("The place-provider identifier for the selected billing address.")]
    public string? PlaceId { get; set; }

    [GraphQLName("longitude")]
    [GraphQLDescription("The longitude coordinate of the billing address.")]
    public double? Longitude { get; set; }

    [GraphQLName("latitude")]
    [GraphQLDescription("The latitude coordinate of the billing address.")]
    public double? Latitude { get; set; }

    [GraphQLName("formattedAddress")]
    [GraphQLDescription("The billing address formatted as a single line.")]
    public string? FormattedAddress { get; set; }

    [GraphQLName("multilinesFormattedAddress")]
    [GraphQLDescription("The billing address formatted across multiple lines.")]
    public string? MultilinesFormattedAddress { get; set; }

    [GraphQLName("addressLine1")]
    [GraphQLDescription("The first line of the billing street address.")]
    public string AddressLine1 { get; set; } = string.Empty;

    [GraphQLName("addressLine2")]
    [GraphQLDescription("The second line of the billing street address, if needed.")]
    public string? AddressLine2 { get; set; }

    [GraphQLName("suburb")]
    [GraphQLDescription("The billing address suburb or district.")]
    public string? Suburb { get; set; }

    [GraphQLName("city")]
    [GraphQLDescription("The city for the billing address.")]
    public string? City { get; set; } = string.Empty;

    [GraphQLName("province")]
    [GraphQLDescription("The state, province, or region for the billing address.")]
    public string? Province { get; set; }

    [GraphQLName("zipcode")]
    [GraphQLDescription("The postal or ZIP code for the billing address.")]
    public string Zipcode { get; set; } = string.Empty;

    [GraphQLName("country")]
    [GraphQLDescription("The country name for the billing address.")]
    public string Country { get; set; } = string.Empty;

    [GraphQLName("countryCode")]
    [GraphQLDescription("The country code for the billing address, when available.")]
    public string? CountryCode { get; set; }
}
