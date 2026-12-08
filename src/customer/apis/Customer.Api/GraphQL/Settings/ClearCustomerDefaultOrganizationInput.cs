using HotChocolate;

namespace Customer.Api.GraphQL.Settings;

[GraphQLName("ClearCustomerDefaultOrganizationInput")]
[GraphQLDescription("Client mutation metadata for clearing the signed-in customer’s default organization.")]
public class ClearCustomerDefaultOrganizationInput
{
    [GraphQLName("clientMutationId")]
    [GraphQLDescription("The client-provided identifier echoed in the mutation payload, if supplied.")]
    public string? ClientMutationId { get; set; }
}
