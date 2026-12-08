using Enterprise.Shared.Pagination;
using HotChocolate;

namespace Location.Shared.Models;

public record ResourceSearchCriteria(string LocationId, string? NameContains, IReadOnlyList<string> TagIds, string? FloorPlanId);

public record ResourceOrder(OrderDirection Direction, ResourceOrderField Field);

[GraphQLDescription("Fields that can be used to sort resources.")]
public enum ResourceOrderField
{
    [GraphQLDescription("Sort resources by name.")]
    Name,
}
