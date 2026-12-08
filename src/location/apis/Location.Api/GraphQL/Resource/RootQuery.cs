using HotChocolate;
using HotChocolate.Types;
using HotChocolate.Types.Composite;
using HotChocolate.Types.Relay;
using Location.Api.Mappers;
using Location.Api.Services;

namespace Location.Api.GraphQL.Resource;

[QueryType]
[GraphQLDescription("Queries for locations, floor plans, resources, analytics, and location choices.")]
public class RootQuery(IGraphQlMapper graphQlMapper)
{
    [UseResolverScope]
    [GraphQLDescription("Returns the resource matching the supplied resource ID.")]
    public async Task<ResourceDetails?> ResourceAsync([GraphQLDescription("Unique identifier of the record requested by this operation.")] string id,
        [Service] IResourceService resourceService, CancellationToken cancellationToken) =>
        graphQlMapper.MapTo(await resourceService.GetByIdAsync(id, false, cancellationToken));

    [UseResolverScope]
    [Lookup]
    [Internal]
    [GraphQLDescription("Resolves a resource entity by its global identifier for internal federated lookups.")]
    public async Task<ResourceDetails?> ResourceByIdAsync(
        [GraphQLDescription("Unique identifier of the record requested by this operation.")] [ID]
        string id,
        [Service]
        IResourceService resourceService,
        CancellationToken cancellationToken) =>
        graphQlMapper.MapTo(await resourceService.GetByIdAsync(id, true, cancellationToken));
}
