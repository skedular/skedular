using Api.Shared.Services.Models;
using HotChocolate;
using Location.Api.Models;

namespace Location.Api.GraphQL.FloorPlan;

[GraphQLName("UpdateFloorPlanInput")]
[GraphQLDescription("Input values for update floor plan operations.")]
public class UpdateFloorPlanInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Stable identifier for this record.")]
    [GraphQLName("id")]
    public string Id { get; set; } = string.Empty;


    [GraphQLDescription("Fields to update; omitted fields retain their current values.")]
    [GraphQLName("fieldsToUpdate")]
    public HashSet<FloorPlanPatchField> FieldsToUpdate { get; set; } = [];


    [GraphQLDescription("Display name to assign to the record.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;


    [GraphQLDescription("Image value to set on the update floor plan request.")]
    [GraphQLName("image")]
    public required CdnImageFile Image { get; set; }


    [GraphQLDescription("Resource positions value to set on the update floor plan request.")]
    [GraphQLName("resourcePositions")]
    public IEnumerable<ResourcePositionInput>? ResourcePositions { get; set; }
}
