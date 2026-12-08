using HotChocolate;

namespace Customer.Api.GraphQL.Payment;

[GraphQLName("AddCustomerPaymentMethodIntentPayload")]
[GraphQLDescription("The published payment-provider configuration needed to set up a saved payment method.")]
public class AddCustomerPaymentMethodIntentPayload
{
    [GraphQLName("clientMutationId")]
    [GraphQLDescription("The client-provided identifier returned with the mutation, if supplied.")]
    public string? ClientMutationId { get; set; }

    [GraphQLName("publishedKeys")]
    [GraphQLDescription("Public payment-provider configuration used by the client SDK.")]
    public string PublishedKeys { get; set; } = string.Empty;

    [GraphQLName("clientSecret")]
    [GraphQLDescription("The one-time setup intent secret used by the payment-provider client SDK to collect card details.")]
    public string ClientSecret { get; set; } = string.Empty;
}
