using Api.Shared.Services.Models;
using Enterprise.Shared.GraphQL.Types;
using HotChocolate;

namespace Location.Api.GraphQL.FloorPlan;

[GraphQLName("FloorPlanDetails")]
[GraphQLDescription("A floor plan image and its resource positions.")]
public class FloorPlanDetails : Node
{
    [GraphQLDescription("Display name shown for the floor plan.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;


    [GraphQLDescription("Image for the floor plan.")]
    [GraphQLName("image")]
    public CdnImageFile Image { get; set; } = new(null, null);


    [GraphQLDescription("Resource positions for the floor plan.")]
    [GraphQLName("resourcePositions")]
    public IEnumerable<ResourcePositionDetails> ResourcePositions { get; set; } = [];


    [GraphQLDescription("Resource count for the floor plan.")]
    [GraphQLName("resourceCount")]
    public int ResourceCount { get; set; }
}
