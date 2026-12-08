using Enterprise.Shared.Pagination;
using HotChocolate;

namespace Marketplace.Shared.Models;

public record ProductSearchCriteria(
    IReadOnlyList<string> OrganizationIds,
    IReadOnlyList<string> OrganizationCustomDomains,
    IReadOnlyList<string> ProductIds,
    bool IncludeInactive,
    bool IncludeUnverifiedHost = false);

public record ProductOrder(OrderDirection Direction, ProductOrderField Field);

[GraphQLDescription("Fields that can be used to sort products.")]
public enum ProductOrderField
{
    [GraphQLDescription("Sort by product name.")]
    Name,
}
