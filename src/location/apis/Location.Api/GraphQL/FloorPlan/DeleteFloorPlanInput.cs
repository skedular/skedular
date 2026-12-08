using HotChocolate;

namespace Location.Api.GraphQL.FloorPlan;

[GraphQLName("DeleteFloorPlanInput")]
[GraphQLDescription("Input values for delete floor plan operations.")]
public class DeleteFloorPlanInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Stable identifier for this record.")]
    [GraphQLName("id")]
    public string Id { get; set; } = string.Empty;
}
