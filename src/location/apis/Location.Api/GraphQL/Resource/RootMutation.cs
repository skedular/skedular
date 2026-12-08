using Enterprise.Shared.Sanitization;
using HotChocolate;
using HotChocolate.Types;
using Location.Api.Mappers;
using Location.Api.Models;
using Location.Api.Services;

namespace Location.Api.GraphQL.Resource;

[MutationType]
[GraphQLDescription("Operations that manage locations, floor plans, resources, addresses, and contact settings.")]
public class RootMutation(IGraphQlMapper graphQlMapper)
{
    [UseResolverScope]
    [GraphQLDescription("Creates a resource at a location.")]
    public async Task<ResourcePayload> AddResourceAsync(
        [GraphQLDescription("Input values for the addResource operation.")]
        AddResourceInput input,
        [Service]
        IResourceService resourceService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            Resource = graphQlMapper.MapTo(await resourceService.AddAsync(graphQlMapper.MapTo(input), false, cancellationToken)),
        };

    [UseResolverScope]
    [GraphQLDescription("Updates the supplied resource fields.")]
    public async Task<ResourcePayload> UpdateResourceAsync(
        [GraphQLDescription("Input values for the updateResource operation.")]
        UpdateResourceInput input,
        [Service]
        IResourceService resourceService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            Resource = graphQlMapper.MapTo(
                await resourceService.UpdateAsync(
                    new ResourcePatchRequest(graphQlMapper.MapTo(input), input.FieldsToUpdate),
                    cancellationToken)),
        };

    [UseResolverScope]
    [GraphQLDescription("Deletes the specified resource.")]
    public async Task<ResourcePayload> DeleteResourceAsync(
        [GraphQLDescription("Input values for the deleteResource operation.")]
        DeleteResourceInput input,
        [Service]
        IResourceService resourceService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            Resource = graphQlMapper.MapTo(await resourceService.DeleteAsync(input.Id, cancellationToken)),
        };

    [UseResolverScope]
    [GraphQLDescription("Deletes multiple resources.")]
    public async Task<ResourcesPayload> DeleteResourcesAsync(
        [GraphQLDescription("Input values for the deleteResources operation.")]
        DeleteResourcesInput input,
        [Service]
        IResourceService resourceService,
        CancellationToken cancellationToken)
    {
        var resources = await resourceService.DeleteAsync([.. input.Ids.RemoveInvalidIds()], cancellationToken);
        return new ResourcesPayload
        {
            ClientMutationId = input.ClientMutationId,
            Resources = resources.Select(graphQlMapper.MapTo),
        };
    }

    [UseResolverScope]
    [GraphQLDescription("Marks the specified resources as active.")]
    public async Task<ResourcesPayload> ActivateResourcesAsync(
        [GraphQLDescription("Input values for the activateResources operation.")]
        ActivateResourcesInput input,
        [Service]
        IResourceService resourceService,
        CancellationToken cancellationToken)
    {
        var resources = await resourceService.ActivateAsync([.. input.Ids.RemoveInvalidIds()], cancellationToken);
        return new ResourcesPayload
        {
            ClientMutationId = input.ClientMutationId,
            Resources = resources.Select(graphQlMapper.MapTo),
        };
    }

    [UseResolverScope]
    [GraphQLDescription("Marks the specified resources as inactive.")]
    public async Task<ResourcesPayload> DeactivateResourcesAsync(
        [GraphQLDescription("Input values for the deactivateResources operation.")]
        DeactivateResourcesInput input,
        [Service]
        IResourceService resourceService,
        CancellationToken cancellationToken)
    {
        var resources = await resourceService.DeactivateAsync([.. input.Ids.RemoveInvalidIds()], cancellationToken);
        return new ResourcesPayload
        {
            ClientMutationId = input.ClientMutationId,
            Resources = resources.Select(graphQlMapper.MapTo),
        };
    }

    [UseResolverScope]
    [GraphQLDescription("Updates the available hours for a resource at a location.")]
    public async Task<ResourcePayload> UpdateLocationResourceAvailableHoursAsync(
        [GraphQLDescription("Input values for the updateLocationResourceAvailableHours operation.")]
        UpdateLocationResourceAvailableHoursInput input,
        [Service]
        IResourceAvailableHoursService resourceAvailableHoursService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            Resource = graphQlMapper.MapTo(
                await resourceAvailableHoursService.UpdateAvailableHoursAsync(
                    new ResourceAvailableHoursPatchRequest(
                        input.Id,
                        input.OverrideAvailableHours,
                        graphQlMapper.MapTo(input.AvailableHours),
                        input.FieldsToUpdate),
                    cancellationToken)),
        };

    [UseResolverScope]
    [GraphQLDescription("Creates multiple resources at a location from the supplied resource data.")]
    public async Task<BulkAddResourcesPayload> BulkAddResourcesAsync(
        [GraphQLDescription("Input values for the bulkAddResources operation.")]
        BulkAddResourcesInput input,
        [Service]
        IBulkAddResourcesService bulkAddResourcesService,
        CancellationToken cancellationToken)
    {
        var results = await bulkAddResourcesService.ImportAsync(graphQlMapper.MapTo(input), cancellationToken);
        return new BulkAddResourcesPayload
        {
            ClientMutationId = input.ClientMutationId,
            Results = results.Select(graphQlMapper.MapTo),
        };
    }
}
