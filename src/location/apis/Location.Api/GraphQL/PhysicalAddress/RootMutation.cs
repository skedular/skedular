using HotChocolate;
using HotChocolate.Types;
using Location.Api.GraphQL.Location;
using Location.Api.Mappers;
using Location.Api.Models;
using Location.Api.Services;

namespace Location.Api.GraphQL.PhysicalAddress;

[MutationType]
[GraphQLDescription("Operations that manage locations, floor plans, resources, addresses, and contact settings.")]
public class RootMutation(IGraphQlMapper graphQlMapper)
{
    [UseResolverScope]
    [GraphQLDescription("Adds a physical address to a location.")]
    public async Task<LocationPayload> AddLocationPhysicalAddressAsync(
        [GraphQLDescription("Input values for the addLocationPhysicalAddress operation.")]
        AddLocationPhysicalAddressInput input,
        [Service]
        ILocationPhysicalAddressService organizationPhysicalAddressService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            Location = graphQlMapper.MapTo(await organizationPhysicalAddressService.AddAsync(graphQlMapper.MapTo(input), cancellationToken))!,
        };

    [UseResolverScope]
    [GraphQLDescription("Updates the physical address of a location.")]
    public async Task<LocationPayload> UpdateLocationPhysicalAddressAsync(
        [GraphQLDescription("Input values for the updateLocationPhysicalAddress operation.")]
        UpdateLocationPhysicalAddressInput input,
        [Service]
        ILocationPhysicalAddressService organizationPhysicalAddressService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            Location = graphQlMapper.MapTo(
                await organizationPhysicalAddressService.UpdateAsync(
                    new LocationPhysicalAddressPatchRequest(graphQlMapper.MapTo(input), input.FieldsToUpdate),
                    cancellationToken))!,
        };
}
