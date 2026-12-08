using HotChocolate;
using Organization.Api.Models;

namespace Organization.Api.GraphQL.TaxDetails;

[GraphQLName("UpdateOrganizationTaxDetailsInput")]
[GraphQLDescription("Input values for update organization tax details operations.")]
public class UpdateOrganizationTaxDetailsInput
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


    [GraphQLDescription("Fields to update; omitted fields retain their current values.")]
    [GraphQLName("fieldsToUpdate")]
    public IEnumerable<OrganizationTaxDetailsPatchField> FieldsToUpdate { get; set; } = [];


    [GraphQLDescription("Is registered value to set on the update organization tax details request.")]
    [GraphQLName("isRegistered")]
    public bool? IsRegistered { get; set; }


    [GraphQLDescription("Tax id value to set on the update organization tax details request.")]
    [GraphQLName("taxId")]
    public string? TaxId { get; set; }


    [GraphQLDescription("Tax rate percentage value to set on the update organization tax details request.")]
    [GraphQLName("taxRatePercentage")]
    public decimal? TaxRatePercentage { get; set; }
}
