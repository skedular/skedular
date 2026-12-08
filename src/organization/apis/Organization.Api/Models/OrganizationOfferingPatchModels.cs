using Api.Shared.Services.Offering;
using HotChocolate;

namespace Organization.Api.Models;

[GraphQLName("OrganizationOfferingPatchField")]
[GraphQLDescription("Detailed information about organization offering patch field.")]
public enum OrganizationOfferingPatchField
{
    [GraphQLDescription("Offering code.")]
    OfferingCode,
}

public record OrganizationOfferingPatchRequest(
    string? OrganizationId,
    string? OrganizationCustomDomain,
    IReadOnlySet<OrganizationOfferingPatchField> FieldsToUpdate,
    OfferingCode? OfferingCode);
