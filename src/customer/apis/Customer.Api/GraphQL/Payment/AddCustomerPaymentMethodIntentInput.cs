using HotChocolate;

// ReSharper disable ClassNeverInstantiated.Global

namespace Customer.Api.GraphQL.Payment;

[GraphQLName("AddCustomerPaymentMethodIntentInput")]
[GraphQLDescription("Client mutation metadata for creating a payment-method setup intent.")]
public class AddCustomerPaymentMethodIntentInput
{
    [GraphQLName("clientMutationId")]
    [GraphQLDescription("The client-provided identifier echoed in the mutation payload, if supplied.")]
    public string? ClientMutationId { get; set; }
}
