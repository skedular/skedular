using HotChocolate;
using Location.Api.Models;

namespace Location.Api.GraphQL.FloorPlan;

[GraphQLName("UpdateResourcePositionsInput")]
[GraphQLDescription("Input values for update resource positions operations.")]
public class UpdateResourcePositionsInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Floor plan id value to set on the update resource positions request.")]
    [GraphQLName("floorPlanId")]
    public string FloorPlanId { get; set; } = string.Empty;


    [GraphQLDescription("Fields to update; omitted fields retain their current values.")]
    [GraphQLName("fieldsToUpdate")]
    public HashSet<ResourcePositionsPatchField> FieldsToUpdate { get; set; } = [];


    [GraphQLDescription("Resource positions value to set on the update resource positions request.")]
    [GraphQLName("resourcePositions")]
    public IEnumerable<ResourcePositionInput> ResourcePositions { get; set; } = [];
}
