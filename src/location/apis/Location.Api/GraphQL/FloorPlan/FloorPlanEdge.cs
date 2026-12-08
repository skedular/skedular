using HotChocolate;
using HotChocolate.Types.Pagination;

namespace Location.Api.GraphQL.FloorPlan;

[GraphQLName("FloorPlanEdge")]
[GraphQLDescription("A cursor-bearing edge containing a floor plan.")]
public class FloorPlanEdge(FloorPlanDetails node, string cursor) : Edge<FloorPlanDetails>(node, cursor);
