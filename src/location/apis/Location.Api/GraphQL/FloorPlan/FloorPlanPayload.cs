using HotChocolate;

namespace Location.Api.GraphQL.FloorPlan;

[GraphQLName("FloorPlanPayload")]
[GraphQLDescription("Result containing the floor plan affected by a mutation.")]
public class FloorPlanPayload
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Floor plan for the floor plan payload.")]
    [GraphQLName("floorPlan")]
    public FloorPlanDetails FloorPlan { get; set; } = new();
}
