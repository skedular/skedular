using Enterprise.Shared.GraphQL.Types;
using HotChocolate;

namespace Organization.Api.GraphQL.TaxDetails;

[GraphQLName("OrganizationTaxDetails")]
[GraphQLDescription("Detailed information about organization tax.")]
public class OrganizationTaxDetails : Node
{
    [GraphQLDescription("Is registered for the organization tax.")]
    [GraphQLName("isRegistered")]
    public bool IsRegistered { get; set; }


    [GraphQLDescription("Tax id for the organization tax.")]
    [GraphQLName("taxId")]
    public string TaxId { get; set; } = string.Empty;


    [GraphQLDescription("Tax rate percentage for the organization tax.")]
    [GraphQLName("taxRatePercentage")]
    public decimal TaxRatePercentage { get; set; }
}
