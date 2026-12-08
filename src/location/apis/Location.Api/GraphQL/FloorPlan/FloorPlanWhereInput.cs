using HotChocolate;

namespace Location.Api.GraphQL.FloorPlan;

[GraphQLName("FloorPlanWhereInput")]
[GraphQLDescription("Input values for floor plan where operations.")]
public class FloorPlanWhereInput
{
    [GraphQLDescription("Identifier of the location to which the request applies.")]
    [GraphQLName("locationId")]
    public string LocationId { get; set; } = string.Empty;
}
