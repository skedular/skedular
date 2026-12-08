using HotChocolate;

namespace Customer.Api.GraphQL.Payment;

[GraphQLName("RemoveCustomerPaymentMethodInput")]
[GraphQLDescription("The saved payment-method identifier to remove.")]
public class RemoveCustomerPaymentMethodInput
{
    [GraphQLName("clientMutationId")]
    [GraphQLDescription("The client-provided identifier echoed in the mutation payload, if supplied.")]
    public string? ClientMutationId { get; set; }

    [GraphQLName("id")]
    [GraphQLDescription("The identifier of the customer, billing record, payment method, or key targeted by this input.")]
    public string Id { get; set; } = string.Empty;
}
