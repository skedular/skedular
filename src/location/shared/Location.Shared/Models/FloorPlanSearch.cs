using Enterprise.Shared.Pagination;
using HotChocolate;

namespace Location.Shared.Models;

public record FloorPlanSearchCriteria(string LocationId);

public record FloorPlanOrder(OrderDirection Direction, FloorPlanOrderField Field);

[GraphQLDescription("Fields that can be used to sort floor plans.")]
public enum FloorPlanOrderField
{
    [GraphQLDescription("Sort floor plans by name.")]
    Name,
}
