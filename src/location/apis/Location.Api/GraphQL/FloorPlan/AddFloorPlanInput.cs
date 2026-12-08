using Api.Shared.Services.Models;
using HotChocolate;

// ReSharper disable ClassNeverInstantiated.Global

namespace Location.Api.GraphQL.FloorPlan;

[GraphQLName("AddFloorPlanInput")]
[GraphQLDescription("Input values for add floor plan operations.")]
public class AddFloorPlanInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Stable identifier for this record.")]
    [GraphQLName("id")]
    public string? Id { get; set; }


    [GraphQLDescription("Identifier of the location to which the request applies.")]
    [GraphQLName("locationId")]
    public string LocationId { get; set; } = string.Empty;


    [GraphQLDescription("Display name to assign to the record.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;


    [GraphQLDescription("Image value to set on the add floor plan request.")]
    [GraphQLName("image")]
    public required CdnImageFile Image { get; set; }


    [GraphQLDescription("Resource positions value to set on the add floor plan request.")]
    [GraphQLName("resourcePositions")]
    public IEnumerable<ResourcePositionInput>? ResourcePositions { get; set; }
}
