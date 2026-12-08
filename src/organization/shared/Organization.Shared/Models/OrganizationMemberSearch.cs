using Enterprise.Shared.Pagination;
using HotChocolate;

namespace Organization.Shared.Models;

public record OrganizationMemberSearchCriteria(
    string? OrganizationId,
    string? OrganizationCustomDomain,
    string? NameContains,
    string? CustomerId);

public record OrganizationMemberOrder(OrderDirection Direction, OrganizationMemberOrderField Field);

[GraphQLDescription("Detailed information about organization member order field.")]
public enum OrganizationMemberOrderField
{
    [GraphQLDescription("Role.")]
    Role,

    [GraphQLDescription("Status.")]
    Status,

    [GraphQLDescription("Name.")]
    Name,

    [GraphQLDescription("Given name.")]
    GivenName,

    [GraphQLDescription("Middle name.")]
    MiddleName,

    [GraphQLDescription("Family name.")]
    FamilyName,

    [GraphQLDescription("Phone number.")]
    PhoneNumber,
}
