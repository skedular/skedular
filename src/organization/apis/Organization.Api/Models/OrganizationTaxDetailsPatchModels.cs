using HotChocolate;

namespace Organization.Api.Models;

[GraphQLName("OrganizationTaxDetailsPatchField")]
[GraphQLDescription("Detailed information about organization tax details patch field.")]
public enum OrganizationTaxDetailsPatchField
{
    [GraphQLDescription("Is registered.")]
    IsRegistered,

    [GraphQLDescription("Tax id.")]
    TaxId,

    [GraphQLDescription("Tax rate percentage.")]
    TaxRatePercentage,
}

public record OrganizationTaxDetailsPatchRequest(
    string? OrganizationId,
    string? OrganizationCustomDomain,
    IReadOnlySet<OrganizationTaxDetailsPatchField> FieldsToUpdate,
    bool? IsRegistered,
    string? TaxId,
    decimal? TaxRatePercentage);
