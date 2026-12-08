using Enterprise.Shared.Pagination;
using HotChocolate;

namespace Organization.Shared.Models;

public record OrganizationSearchCriteria(string? NameContains, string? CustomerId);

public record OrganizationOrder(OrderDirection Direction, OrganizationOrderField Field);

[GraphQLDescription("Detailed information about organization order field.")]
public enum OrganizationOrderField
{
    [GraphQLDescription("Name.")]
    Name,
}
