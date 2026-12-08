using Enterprise.Shared.Pagination;
using HotChocolate;
using Location.Shared.Models;

namespace Location.Api.GraphQL.FloorPlan;

[GraphQLName("FloorPlanOrderInput")]
[GraphQLDescription("Input values for floor plan order operations.")]
public class FloorPlanOrderInput
{
    [GraphQLDescription("Direction in which to sort the results.")]
    [GraphQLName("direction")]
    public OrderDirection Direction { get; set; }


    [GraphQLDescription("Field by which to sort the results.")]
    [GraphQLName("field")]
    public FloorPlanOrderField Field { get; set; }
}
