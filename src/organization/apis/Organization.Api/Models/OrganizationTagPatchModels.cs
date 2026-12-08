using Api.Shared.Services.Models;
using HotChocolate;

namespace Organization.Api.Models;

[GraphQLName("OrganizationTagPatchField")]
[GraphQLDescription("Detailed information about organization tag patch field.")]
public enum OrganizationTagPatchField
{
    [GraphQLDescription("Name.")]
    Name,

    [GraphQLDescription("Description.")]
    Description,

    [GraphQLDescription("Color.")]
    Color,
}

public record OrganizationTagPatchRequest(
    string Id,
    OrganizationTagType Type,
    IReadOnlySet<OrganizationTagPatchField> FieldsToUpdate,
    string? Name,
    string? Description,
    string? Color);
