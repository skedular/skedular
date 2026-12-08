using Api.Shared.Services.Models;
using Enterprise.Shared.Sanitization;
using HotChocolate;
using HotChocolate.Types;
using Organization.Api.Mappers;
using Organization.Api.Models;
using Organization.Api.Services;

namespace Organization.Api.GraphQL.Tag;

[MutationType]
[GraphQLDescription("Organization GraphQL mutation operations.")]
public class RootMutation(IGraphQlMapper graphQlMapper)
{
    [UseResolverScope]
    [GraphQLDescription("Creates custom tag and returns the updated result with any validation errors.")]
    public async Task<OrganizationTagPayload> AddCustomTagAsync(
        [GraphQLDescription("Input values for the addCustomTag operation.")]
        AddCustomTagInput input,
        [Service]
        ITagService tagService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            OrganizationTag = graphQlMapper.MapTo(await tagService.AddAsync(graphQlMapper.MapTo(input), false, cancellationToken))!,
        };

    [UseResolverScope]
    [GraphQLDescription("Updates custom tag and returns the updated result with any validation errors.")]
    public async Task<OrganizationTagPayload> UpdateCustomTagAsync(
        [GraphQLDescription("Input values for the updateCustomTag operation.")]
        UpdateOrganizationTagInput input,
        [Service]
        ITagService tagService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            OrganizationTag = graphQlMapper.MapTo(await tagService.UpdatePatchAsync(
                new OrganizationTagPatchRequest(input.Id, OrganizationTagType.Custom, input.FieldsToUpdate, input.Name, input.Description,
                    input.Color),
                cancellationToken))!,
        };

    [UseResolverScope]
    [GraphQLDescription("Deletes custom tag and returns the updated result with any validation errors.")]
    public async Task<OrganizationTagPayload> DeleteCustomTagAsync(
        [GraphQLDescription("Input values for the deleteCustomTag operation.")]
        DeleteCustomTagInput input,
        [Service]
        ITagService tagService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            OrganizationTag = graphQlMapper.MapTo(await tagService.DeleteAsync(input.Id, cancellationToken))!,
        };

    [UseResolverScope]
    [GraphQLDescription("Deletes custom tags and returns the updated result with any validation errors.")]
    public async Task<OrganizationTagsPayload> DeleteCustomTagsAsync(
        [GraphQLDescription("Input values for the deleteCustomTags operation.")]
        DeleteCustomTagsInput input,
        [Service]
        ITagService tagService,
        CancellationToken cancellationToken)
    {
        var tags = await tagService.DeleteAsync([.. input.Ids.RemoveInvalidIds()], cancellationToken);
        return new OrganizationTagsPayload
        {
            ClientMutationId = input.ClientMutationId,
            OrganizationTags = [.. tags.Select(graphQlMapper.MapTo)!]!,
        };
    }

    [UseResolverScope]
    [GraphQLDescription("Creates zone and returns the updated result with any validation errors.")]
    public async Task<OrganizationTagPayload> AddZoneAsync(
        [GraphQLDescription("Input values for the addZone operation.")]
        AddZoneInput input,
        [Service]
        ITagService tagService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            OrganizationTag = graphQlMapper.MapTo(await tagService.AddAsync(graphQlMapper.MapTo(input), false, cancellationToken))!,
        };

    [UseResolverScope]
    [GraphQLDescription("Updates zone and returns the updated result with any validation errors.")]
    public async Task<OrganizationTagPayload> UpdateZoneAsync(
        [GraphQLDescription("Input values for the updateZone operation.")]
        UpdateOrganizationTagInput input,
        [Service]
        ITagService tagService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            OrganizationTag = graphQlMapper.MapTo(await tagService.UpdatePatchAsync(
                new OrganizationTagPatchRequest(input.Id, OrganizationTagType.Zone, input.FieldsToUpdate, input.Name, input.Description, input.Color),
                cancellationToken))!,
        };

    [UseResolverScope]
    [GraphQLDescription("Deletes zone and returns the updated result with any validation errors.")]
    public async Task<OrganizationTagPayload> DeleteZoneAsync(
        [GraphQLDescription("Input values for the deleteZone operation.")]
        DeleteZoneInput input,
        [Service]
        ITagService tagService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            OrganizationTag = graphQlMapper.MapTo(await tagService.DeleteAsync(input.Id, cancellationToken))!,
        };

    [UseResolverScope]
    [GraphQLDescription("Deletes zones and returns the updated result with any validation errors.")]
    public async Task<OrganizationTagsPayload> DeleteZonesAsync(
        [GraphQLDescription("Input values for the deleteZones operation.")]
        DeleteZonesInput input,
        [Service]
        ITagService tagService,
        CancellationToken cancellationToken)
    {
        var tags = await tagService.DeleteAsync([.. input.Ids.RemoveInvalidIds()], cancellationToken);
        return new OrganizationTagsPayload
        {
            ClientMutationId = input.ClientMutationId,
            OrganizationTags = tags.Select(item => graphQlMapper.MapTo(item)!),
        };
    }

    [UseResolverScope]
    [GraphQLDescription("Creates product tag and returns the updated result with any validation errors.")]
    public async Task<OrganizationTagPayload> AddProductTagAsync(
        [GraphQLDescription("Input values for the addProductTag operation.")]
        AddProductTagInput input,
        [Service]
        ITagService tagService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            OrganizationTag = graphQlMapper.MapTo(await tagService.AddAsync(graphQlMapper.MapTo(input), false, cancellationToken))!,
        };

    [UseResolverScope]
    [GraphQLDescription("Updates product tag and returns the updated result with any validation errors.")]
    public async Task<OrganizationTagPayload> UpdateProductTagAsync(
        [GraphQLDescription("Input values for the updateProductTag operation.")]
        UpdateOrganizationTagInput input,
        [Service]
        ITagService tagService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            OrganizationTag = graphQlMapper.MapTo(await tagService.UpdatePatchAsync(
                new OrganizationTagPatchRequest(input.Id, OrganizationTagType.Product, input.FieldsToUpdate, input.Name, input.Description,
                    input.Color),
                cancellationToken))!,
        };

    [UseResolverScope]
    [GraphQLDescription("Deletes product tag and returns the updated result with any validation errors.")]
    public async Task<OrganizationTagPayload> DeleteProductTagAsync(
        [GraphQLDescription("Input values for the deleteProductTag operation.")]
        DeleteProductTagInput input,
        [Service]
        ITagService tagService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            OrganizationTag = graphQlMapper.MapTo(await tagService.DeleteAsync(input.Id, cancellationToken))!,
        };

    [UseResolverScope]
    [GraphQLDescription("Deletes product tags and returns the updated result with any validation errors.")]
    public async Task<OrganizationTagsPayload> DeleteProductTagsAsync(
        [GraphQLDescription("Input values for the deleteProductTags operation.")]
        DeleteProductTagsInput input,
        [Service]
        ITagService tagService,
        CancellationToken cancellationToken)
    {
        var tags = await tagService.DeleteAsync([.. input.Ids.RemoveInvalidIds()], cancellationToken);
        return new OrganizationTagsPayload
        {
            ClientMutationId = input.ClientMutationId,
            OrganizationTags = tags.Select(item => graphQlMapper.MapTo(item)!),
        };
    }
}
