using HotChocolate;

namespace Customer.Api.GraphQL.Settings;

[GraphQLName("SetCustomerDefaultOrganizationInput")]
[GraphQLDescription("The organization identifier or custom domain to set as the signed-in customer’s default.")]
public class SetCustomerDefaultOrganizationInput
{
    [GraphQLName("clientMutationId")]
    [GraphQLDescription("The client-provided identifier echoed in the mutation payload, if supplied.")]
    public string? ClientMutationId { get; set; }

    [GraphQLName("organizationId")]
    [GraphQLDescription("The identifier of the organization to set as the default.")]
    public string? OrganizationId { get; set; }

    [GraphQLName("organizationCustomDomain")]
    [GraphQLDescription("The custom domain of the organization to set as the default.")]
    public string? OrganizationCustomDomain { get; set; }
}
