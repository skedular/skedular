using HotChocolate;

namespace Customer.Api.GraphQL.Settings;

[GraphQLName("RemoveCustomerPreferredResourceInput")]
[GraphQLDescription("The resource to remove from the signed-in customer’s preferred resources.")]
public class RemoveCustomerPreferredResourceInput
{
    [GraphQLName("clientMutationId")]
    [GraphQLDescription("The client-provided identifier echoed in the mutation payload, if supplied.")]
    public string? ClientMutationId { get; set; }

    [GraphQLName("resourceId")]
    [GraphQLDescription("The identifier of the resource to add or remove.")]
    public string ResourceId { get; set; } = string.Empty;
}
