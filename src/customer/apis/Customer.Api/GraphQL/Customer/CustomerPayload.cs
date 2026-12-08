using HotChocolate;

namespace Customer.Api.GraphQL.Customer;

[GraphQLName("CustomerPayload")]
[GraphQLDescription("The updated customer record and optional client mutation identifier.")]
public class CustomerPayload
{
    [GraphQLName("clientMutationId")]
    [GraphQLDescription("The client-provided identifier returned with the mutation, if supplied.")]
    public string? ClientMutationId { get; set; }

    [GraphQLName("customer")]
    [GraphQLDescription("The customer profile after the requested update.")]
    public CustomerDetails Customer { get; set; } = new();
}
