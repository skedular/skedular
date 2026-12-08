using Enterprise.Shared.GraphQL.Types;
using HotChocolate;

namespace Customer.Api.GraphQL.Payment;

[GraphQLName("CustomerPaymentMethod")]
[GraphQLDescription("Non-sensitive card details for a saved customer payment method.")]
public class CustomerPaymentMethod : Node
{
    [GraphQLName("cardBrand")]
    [GraphQLDescription("The card network or brand, when available.")]
    public string? CardBrand { get; set; }

    [GraphQLName("cardCountry")]
    [GraphQLDescription("The country where the card was issued.")]
    public string? CardCountry { get; set; }

    [GraphQLName("cardDescription")]
    [GraphQLDescription("The payment provider's display description of the card.")]
    public string? CardDescription { get; set; }

    [GraphQLName("cardExpiryMonth")]
    [GraphQLDescription("The card expiration month, from 1 through 12.")]
    public int? CardExpiryMonth { get; set; }

    [GraphQLName("cardExpiryYear")]
    [GraphQLDescription("The card expiration year.")]
    public int? CardExpiryYear { get; set; }

    [GraphQLName("cardFingerprint")]
    [GraphQLDescription("A payment-provider fingerprint used to identify the card without exposing its number.")]
    public string? CardFingerprint { get; set; }

    [GraphQLName("cardFunding")]
    [GraphQLDescription("The card funding type, such as credit, debit, or prepaid.")]
    public string? CardFunding { get; set; }

    [GraphQLName("cardIssuer")]
    [GraphQLDescription("The issuing bank or financial institution, when available.")]
    public string? CardIssuer { get; set; }

    [GraphQLName("cardLastFourDigit")]
    [GraphQLDescription("The last four digits of the card number.")]
    public string? CardLastFourDigit { get; set; }
}
