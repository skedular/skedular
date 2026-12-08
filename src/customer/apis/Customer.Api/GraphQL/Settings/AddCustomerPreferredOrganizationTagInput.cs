using HotChocolate;

namespace Customer.Api.GraphQL.Settings;

[GraphQLName("AddCustomerPreferredOrganizationTagInput")]
[GraphQLDescription("The organization tag to add to the signed-in customer’s preferred tags.")]
public class AddCustomerPreferredOrganizationTagInput
{
    [GraphQLName("clientMutationId")]
    [GraphQLDescription("The client-provided identifier echoed in the mutation payload, if supplied.")]
    public string? ClientMutationId { get; set; }

    [GraphQLName("organizationTagId")]
    [GraphQLDescription("The identifier of the organization tag to add or remove.")]
    public string OrganizationTagId { get; set; } = string.Empty;
}
