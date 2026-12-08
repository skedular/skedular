using HotChocolate;
using HotChocolate.Types;
using Location.Api.Mappers;
using Location.Api.Models;
using Location.Api.Services;

namespace Location.Api.GraphQL.Location;

[MutationType]
[GraphQLDescription("Operations that manage locations, floor plans, resources, addresses, and contact settings.")]
public class RootMutation(IGraphQlMapper graphQlMapper)
{
    [UseResolverScope]
    [GraphQLDescription("Creates a location with the supplied details.")]
    public async Task<LocationPayload> AddLocationAsync(
        [GraphQLDescription("Input values for the addLocation operation.")]
        AddLocationInput input,
        [Service]
        ILocationService locationService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            Location = graphQlMapper.MapTo(await locationService.AddAsync(graphQlMapper.MapTo(input), false, cancellationToken))!,
        };

    [UseResolverScope]
    [GraphQLDescription("Updates the supplied location fields.")]
    public async Task<LocationPayload> UpdateLocationAsync(
        [GraphQLDescription("Input values for the updateLocation operation.")]
        UpdateLocationInput input,
        [Service]
        ILocationService locationService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            Location = graphQlMapper.MapTo(
                await locationService.UpdateAsync(
                    new LocationPatchRequest(graphQlMapper.MapTo(input), input.FieldsToUpdate),
                    false,
                    cancellationToken))!,
        };

    [UseResolverScope]
    [GraphQLDescription("Deletes the specified location.")]
    public async Task<LocationPayload> DeleteLocationAsync(
        [GraphQLDescription("Input values for the deleteLocation operation.")]
        DeleteLocationInput input,
        [Service]
        ILocationService locationService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            Location = graphQlMapper.MapTo(await locationService.DeleteAsync(input.Id, cancellationToken))!,
        };

    [UseResolverScope]
    [GraphQLDescription("Updates the opening hours for a location.")]
    public async Task<LocationPayload> UpdateLocationOpeningHoursAsync(
        [GraphQLDescription("Input values for the updateLocationOpeningHours operation.")]
        UpdateLocationOpeningHoursInput input,
        [Service]
        ILocationOpeningHoursService locationOpeningHoursService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            Location = graphQlMapper.MapTo(
                await locationOpeningHoursService.UpdateOpeningHoursAsync(
                    new LocationOpeningHoursPatchRequest(input.Id, graphQlMapper.MapTo(input.WeekOpeningHours)!, input.FieldsToUpdate),
                    cancellationToken))!,
        };

    [UseResolverScope]
    [GraphQLDescription("Adds restricted information to a location.")]
    public async Task<LocationPayload> AddLocationRestrictedInformationAsync(
        [GraphQLDescription("Input values for the addLocationRestrictedInformation operation.")]
        AddLocationRestrictedInformationInput input,
        [Service]
        ILocationRestrictedInformationService locationRestrictedInformationService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            Location = graphQlMapper.MapTo(await locationRestrictedInformationService.AddAsync(graphQlMapper.MapTo(input), cancellationToken))!,
        };

    [UseResolverScope]
    [GraphQLDescription("Updates restricted information for a location.")]
    public async Task<LocationPayload> UpdateLocationRestrictedInformationAsync(
        [GraphQLDescription("Input values for the updateLocationRestrictedInformation operation.")]
        UpdateLocationRestrictedInformationInput input,
        [Service]
        ILocationRestrictedInformationService locationRestrictedInformationService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            Location = graphQlMapper.MapTo(
                await locationRestrictedInformationService.UpdateAsync(
                    new LocationRestrictedInformationPatchRequest(graphQlMapper.MapTo(input), input.FieldsToUpdate),
                    cancellationToken))!,
        };

    [UseResolverScope]
    [GraphQLDescription("Deletes restricted information from a location.")]
    public async Task<LocationPayload> DeleteLocationRestrictedInformationAsync(
        [GraphQLDescription("Input values for the deleteLocationRestrictedInformation operation.")]
        DeleteLocationRestrictedInformationInput input,
        [Service]
        ILocationRestrictedInformationService locationRestrictedInformationService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            Location = graphQlMapper.MapTo(await locationRestrictedInformationService.DeleteAsync(input.Id, cancellationToken))!,
        };
}
