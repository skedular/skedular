using HotChocolate;

namespace Organization.Api.GraphQL.Payment;

[GraphQLName("RemoveOrganizationPaymentMethodPayload")]
[GraphQLDescription("Result returned by remove organization payment method mutations, including any operation errors.")]
public class RemoveOrganizationPaymentMethodPayload
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }
}
