using HotChocolate;

namespace Customer.Api.GraphQL.Payment;

[GraphQLName("RemoveCustomerPaymentMethodPayload")]
[GraphQLDescription("The result of removing a saved payment method.")]
public class RemoveCustomerPaymentMethodPayload
{
    [GraphQLName("clientMutationId")]
    [GraphQLDescription("The client-provided identifier returned with this mutation, if supplied.")]
    public string? ClientMutationId { get; set; }
}
