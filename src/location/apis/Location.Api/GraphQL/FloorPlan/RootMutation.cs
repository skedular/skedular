using HotChocolate;
using HotChocolate.Types;
using Location.Api.Mappers;
using Location.Api.Models;
using Location.Api.Services;

namespace Location.Api.GraphQL.FloorPlan;

[MutationType]
[GraphQLDescription("Operations that manage locations, floor plans, resources, addresses, and contact settings.")]
public class RootMutation(IGraphQlMapper graphQlMapper)
{
    [UseResolverScope]
    [GraphQLDescription("Creates a floor plan for a location.")]
    public async Task<FloorPlanPayload> AddFloorPlanAsync(
        [GraphQLDescription("Input values for the addFloorPlan operation.")]
        AddFloorPlanInput input,
        [Service]
        IFloorPlanService floorPlanService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            FloorPlan =
                graphQlMapper.MapTo(await floorPlanService.AddAsync(graphQlMapper.MapTo(input), input.ResourcePositions is not null,
                    cancellationToken))!,
        };

    [UseResolverScope]
    [GraphQLDescription("Updates the supplied floor plan fields.")]
    public async Task<FloorPlanPayload> UpdateFloorPlanAsync(
        [GraphQLDescription("Input values for the updateFloorPlan operation.")]
        UpdateFloorPlanInput input,
        [Service]
        IFloorPlanService floorPlanService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            FloorPlan = graphQlMapper.MapTo(
                await floorPlanService.UpdateAsync(
                    new FloorPlanPatchRequest(graphQlMapper.MapTo(input), input.FieldsToUpdate),
                    cancellationToken))!,
        };

    [UseResolverScope]
    [GraphQLDescription("Deletes the specified floor plan.")]
    public async Task<FloorPlanPayload> DeleteFloorPlanAsync(
        [GraphQLDescription("Input values for the deleteFloorPlan operation.")]
        DeleteFloorPlanInput input,
        [Service]
        IFloorPlanService floorPlanService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            FloorPlan = graphQlMapper.MapTo(await floorPlanService.DeleteAsync(input.Id, cancellationToken))!,
        };

    [UseResolverScope]
    [GraphQLDescription("Updates the positions of resources on a floor plan.")]
    public async Task<FloorPlanPayload> UpdateResourcePositionsAsync(
        [GraphQLDescription("Input values for the updateResourcePositions operation.")]
        UpdateResourcePositionsInput input,
        [Service]
        IFloorPlanService floorPlanService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            FloorPlan = graphQlMapper.MapTo(
                await floorPlanService.UpdateResourcePositionsAsync(
                    new ResourcePositionsPatchRequest(input.FloorPlanId, [.. graphQlMapper.MapTo(input)], input.FieldsToUpdate),
                    cancellationToken))!,
        };
}
