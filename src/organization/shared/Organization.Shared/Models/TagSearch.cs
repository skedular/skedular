using Enterprise.Shared.Pagination;
using HotChocolate;

namespace Organization.Shared.Models;

public record TagSearchCriteria(string? OrganizationId, string? OrganizationCustomDomain, IReadOnlyList<string> Types, string? NameContains);

public record TagOrder(OrderDirection Direction, OrganizationTagOrderField Field);

[GraphQLDescription("Detailed information about organization tag order field.")]
public enum OrganizationTagOrderField
{
    [GraphQLDescription("Name.")]
    Name,

    [GraphQLDescription("Description.")]
    Description,

    [GraphQLDescription("Type.")]
    Type,
}
