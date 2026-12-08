using Enterprise.Shared.GraphQL.Types;
using HotChocolate;
using Location.Api.GraphQL.Resource;

namespace Location.Api.GraphQL.FloorPlan;

[GraphQLName("ResourcePositionDetails")]
[GraphQLDescription("A resource position on a floor plan.")]
public class ResourcePositionDetails : Node
{
    [GraphQLDescription("X for the resource position.")]
    [GraphQLName("x")]
    public int X { get; set; }


    [GraphQLDescription("Y for the resource position.")]
    [GraphQLName("y")]
    public int Y { get; set; }


    [GraphQLDescription("Resource assigned to the resource position.")]
    [GraphQLName("resource")]
    public ResourceDetails Resource { get; set; } = new();
}
