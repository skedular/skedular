using HotChocolate;

namespace Customer.Api.GraphQL.Settings;

[GraphQLName("RemoveCustomerPreferredOrganizationTagInput")]
[GraphQLDescription("The organization tag to remove from the signed-in customer’s preferred tags.")]
public class RemoveCustomerPreferredOrganizationTagInput
{
    [GraphQLName("clientMutationId")]
    [GraphQLDescription("The client-provided identifier echoed in the mutation payload, if supplied.")]
    public string? ClientMutationId { get; set; }

    [GraphQLName("organizationTagId")]
    [GraphQLDescription("The identifier of the organization tag to add or remove.")]
    public string OrganizationTagId { get; set; } = string.Empty;
}
