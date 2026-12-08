using HotChocolate;
using Organization.Shared.Models;

namespace Organization.Api.Models;

[GraphQLName("OrganizationSsoSettingsPatchField")]
[GraphQLDescription("Detailed information about organization sso settings patch field.")]
public enum OrganizationSsoSettingsPatchField
{
    [GraphQLDescription("Sso settings.")]
    SsoSettings,
}

public record OrganizationSsoSettingsPatchRequest(
    string? OrganizationId,
    string? OrganizationCustomDomain,
    IReadOnlySet<OrganizationSsoSettingsPatchField> FieldsToUpdate,
    OrganizationSsoSettings SsoSettings);
