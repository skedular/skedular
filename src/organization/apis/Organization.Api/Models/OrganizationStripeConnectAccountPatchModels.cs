using HotChocolate;

namespace Organization.Api.Models;

[GraphQLName("OrganizationStripeConnectAccountPatchField")]
[GraphQLDescription("Detailed information about organization stripe connect account patch field.")]
public enum OrganizationStripeConnectAccountPatchField
{
    [GraphQLDescription("Name.")]
    Name,
}

public record OrganizationStripeConnectAccountPatchRequest(
    string Id,
    IReadOnlySet<OrganizationStripeConnectAccountPatchField> FieldsToUpdate,
    string? Name);
