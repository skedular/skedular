using Api.Shared.Services.Models;
using HotChocolate;
using HotChocolate.Types;
using HotChocolate.Types.Composite;
using HotChocolate.Types.Relay;
using Organization.Api.Mappers;
using Organization.Api.Services;

namespace Organization.Api.GraphQL.Tag;

[QueryType]
[GraphQLDescription("Organization GraphQL query operations.")]
public class RootQuery(IGraphQlMapper graphQlMapper)
{
    [GraphQLDescription("Returns the configured desk resource type.")]
    public OrganizationTagType DeskResourceType() => OrganizationTagType.ResourceDesk;

    [GraphQLDescription("Returns the resource type used for meeting rooms.")]
    public OrganizationTagType RoomResourceType() => OrganizationTagType.ResourceRoom;

    [GraphQLDescription("Returns the configured parking resource type.")]
    public OrganizationTagType ParkingResourceType() => OrganizationTagType.ResourceParking;

    [GraphQLDescription("Returns the resource type used for other resources.")]
    public OrganizationTagType OtherResourceType() => OrganizationTagType.ResourceOthers;

    [GraphQLDescription("Returns the configured entire-location resource type.")]
    public OrganizationTagType EntireLocationResourceType() => OrganizationTagType.ResourceEntireLocation;

    [UseResolverScope]
    [GraphQLDescription("Returns the custom tag identified by the supplied ID.")]
    public async Task<OrganizationTagDetails?> CustomTagAsync(
        [GraphQLDescription("Unique identifier of the record requested by this operation.")] string id, [Service] ITagService tagService,
        CancellationToken cancellationToken) =>
        graphQlMapper.MapTo(await tagService.GetByIdAsync(id, false, cancellationToken));

    [UseResolverScope]
    [Lookup]
    [Internal]
    [GraphQLDescription("Returns custom tag by id using the supplied identifiers and current caller access.")]
    public async Task<OrganizationTagDetails?> CustomTagByIdAsync(
        [GraphQLDescription("Unique identifier of the record requested by this operation.")] [ID]
        string id,
        [Service]
        ITagService tagService,
        CancellationToken cancellationToken) =>
        await CustomTagAsync(id, tagService, cancellationToken);

    [UseResolverScope]
    [GraphQLDescription("Returns the zone identified by the supplied ID.")]
    public async Task<OrganizationTagDetails?> ZoneAsync(
        [GraphQLDescription("Unique identifier of the record requested by this operation.")] string id, [Service] ITagService tagService,
        CancellationToken cancellationToken) =>
        graphQlMapper.MapTo(await tagService.GetByIdAsync(id, false, cancellationToken));

    [UseResolverScope]
    [Lookup]
    [Internal]
    [GraphQLDescription("Returns zone by id using the supplied identifiers and current caller access.")]
    public async Task<OrganizationTagDetails?> ZoneByIdAsync(
        [GraphQLDescription("Unique identifier of the record requested by this operation.")] [ID]
        string id,
        [Service]
        ITagService tagService,
        CancellationToken cancellationToken) =>
        await ZoneAsync(id, tagService, cancellationToken);

    [UseResolverScope]
    [GraphQLDescription("Returns the product tag identified by the supplied ID.")]
    public async Task<OrganizationTagDetails?> ProductTagAsync(
        [GraphQLDescription("Unique identifier of the record requested by this operation.")] string id, [Service] ITagService tagService,
        CancellationToken cancellationToken) =>
        graphQlMapper.MapTo(await tagService.GetByIdAsync(id, false, cancellationToken));

    [UseResolverScope]
    [Lookup]
    [Internal]
    [GraphQLDescription("Returns product tag by id using the supplied identifiers and current caller access.")]
    public async Task<OrganizationTagDetails?> ProductTagByIdAsync(
        [GraphQLDescription("Unique identifier of the record requested by this operation.")] [ID]
        string id,
        [Service]
        ITagService tagService,
        CancellationToken cancellationToken) =>
        await ProductTagAsync(id, tagService, cancellationToken);
}
