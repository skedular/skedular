using HotChocolate;

namespace Organization.Api.GraphQL.TaxDetails;

[GraphQLName("RemoveOrganizationTaxDetailsInput")]
[GraphQLDescription("Input values for remove organization tax details operations.")]
public class RemoveOrganizationTaxDetailsInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Identifier of the organization to which the request applies.")]
    [GraphQLName("organizationId")]
    public string? OrganizationId { get; set; }


    [GraphQLDescription("Organization custom domain used to scope the request.")]
    [GraphQLName("organizationCustomDomain")]
    public string? OrganizationCustomDomain { get; set; }
}
