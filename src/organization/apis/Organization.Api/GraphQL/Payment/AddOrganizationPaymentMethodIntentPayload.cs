using HotChocolate;

namespace Organization.Api.GraphQL.Payment;

[GraphQLName("AddOrganizationPaymentMethodIntentPayload")]
[GraphQLDescription("Result returned by add organization payment method intent mutations, including any operation errors.")]
public class AddOrganizationPaymentMethodIntentPayload
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Published keys for the add organization payment method intent payload.")]
    [GraphQLName("publishedKeys")]
    public string PublishedKeys { get; set; } = string.Empty;


    [GraphQLDescription("Client secret for the add organization payment method intent payload.")]
    [GraphQLName("clientSecret")]
    public string ClientSecret { get; set; } = string.Empty;
}
