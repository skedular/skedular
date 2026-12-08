using HotChocolate;

namespace Location.Api.GraphQL.FloorPlan;

[GraphQLName("ResourcePositionInput")]
[GraphQLDescription("Input values for resource position operations.")]
public class ResourcePositionInput
{
    [GraphQLDescription("Resource id value to set on the resource position request.")]
    [GraphQLName("resourceId")]
    public string ResourceId { get; set; } = string.Empty;


    [GraphQLDescription("X value to set on the resource position request.")]
    [GraphQLName("x")]
    public int X { get; set; }


    [GraphQLDescription("Y value to set on the resource position request.")]
    [GraphQLName("y")]
    public int Y { get; set; }
}
