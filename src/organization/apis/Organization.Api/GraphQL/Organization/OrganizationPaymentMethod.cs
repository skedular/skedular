using Enterprise.Shared.GraphQL.Types;
using HotChocolate;

namespace Organization.Api.GraphQL.Organization;

[GraphQLName("OrganizationPaymentMethod")]
[GraphQLDescription("Detailed information about organization payment method.")]
public class OrganizationPaymentMethod : Node
{
    [GraphQLDescription("Card brand for the organization payment method.")]
    [GraphQLName("cardBrand")]
    public string? CardBrand { get; set; }


    [GraphQLDescription("Card country for the organization payment method.")]
    [GraphQLName("cardCountry")]
    public string? CardCountry { get; set; }


    [GraphQLDescription("Card description for the organization payment method.")]
    [GraphQLName("cardDescription")]
    public string? CardDescription { get; set; }


    [GraphQLDescription("Card expiry month for the organization payment method.")]
    [GraphQLName("cardExpiryMonth")]
    public int? CardExpiryMonth { get; set; }


    [GraphQLDescription("Card expiry year for the organization payment method.")]
    [GraphQLName("cardExpiryYear")]
    public int? CardExpiryYear { get; set; }


    [GraphQLDescription("Card fingerprint for the organization payment method.")]
    [GraphQLName("cardFingerprint")]
    public string? CardFingerprint { get; set; }


    [GraphQLDescription("Card funding for the organization payment method.")]
    [GraphQLName("cardFunding")]
    public string? CardFunding { get; set; }


    [GraphQLDescription("Card issuer for the organization payment method.")]
    [GraphQLName("cardIssuer")]
    public string? CardIssuer { get; set; }


    [GraphQLDescription("Card last four digit for the organization payment method.")]
    [GraphQLName("cardLastFourDigit")]
    public string? CardLastFourDigit { get; set; }
}
