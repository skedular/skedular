using HotChocolate;
using HotChocolate.Types;
using Location.Api.GraphQL.Location;
using Location.Api.Mappers;
using Location.Api.Services;

namespace Location.Api.GraphQL.Ownership;

[MutationType]
[GraphQLDescription("Operations that manage locations, floor plans, resources, addresses, and contact settings.")]
public class RootMutation(IGraphQlMapper graphQlMapper)
{
    [UseResolverScope]
    [GraphQLDescription("Claims ownership of a location for the current organization.")]
    public async Task<LocationPayload> ClaimLocationOwnershipAsync(
        [GraphQLDescription("Input values for the claimLocationOwnership operation.")]
        ClaimLocationOwnershipInput input,
        [Service]
        ILocationOwnershipService locationOwnershipService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            Location = graphQlMapper.MapTo(await locationOwnershipService.ClaimOwnershipAsync(
                input.UniqueClaimCode,
                input.OrganizationId,
                input.OrganizationCustomDomain,
                cancellationToken))!,
        };
}
