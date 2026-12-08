using HotChocolate;
using HotChocolate.Types;
using Location.Api.GraphQL.Location;
using Location.Api.Mappers;
using Location.Api.Services;

namespace Location.Api.GraphQL.ContactedVia;

[MutationType]
[GraphQLDescription("Operations that manage locations, floor plans, resources, addresses, and contact settings.")]
public class RootMutation(IGraphQlMapper graphQlMapper)
{
    [UseResolverScope]
    [GraphQLDescription("Updates whether customers can contact the location by email.")]
    public async Task<LocationPayload> ToggleContactedViaEmailAsync(
        [GraphQLDescription("Input values for the toggleContactedViaEmail operation.")]
        ToggleContactedViaEmailInput input,
        [Service]
        ILocationContactedViaService locationContactedViaService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            Location = graphQlMapper.MapTo(await locationContactedViaService.ToggleContactedViaEmailAsync(input.LocationId, cancellationToken))!,
        };

    [UseResolverScope]
    [GraphQLDescription("Updates whether customers can contact the location by phone call.")]
    public async Task<LocationPayload> ToggleContactedViaCallAsync(
        [GraphQLDescription("Input values for the toggleContactedViaCall operation.")]
        ToggleContactedViaCallInput input,
        [Service]
        ILocationContactedViaService locationContactedViaService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            Location = graphQlMapper.MapTo(await locationContactedViaService.ToggleContactedViaCallAsync(input.LocationId, cancellationToken))!,
        };

    [UseResolverScope]
    [GraphQLDescription("Updates whether customers can contact the location by text message.")]
    public async Task<LocationPayload> ToggleContactedViaSmsAsync(
        [GraphQLDescription("Input values for the toggleContactedViaSms operation.")]
        ToggleContactedViaSmsInput input,
        [Service]
        ILocationContactedViaService locationContactedViaService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            Location = graphQlMapper.MapTo(await locationContactedViaService.ToggleContactedViaSmsAsync(input.LocationId, cancellationToken))!,
        };

    [UseResolverScope]
    [GraphQLDescription("Updates whether customers can contact the location by WhatsApp.")]
    public async Task<LocationPayload> ToggleContactedViaWhatsappAsync(
        [GraphQLDescription("Input values for the toggleContactedViaWhatsapp operation.")]
        ToggleContactedViaWhatsappInput input,
        [Service]
        ILocationContactedViaService locationContactedViaService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            Location =
                graphQlMapper.MapTo(await locationContactedViaService.ToggleContactedViaWhatsappAsync(input.LocationId, cancellationToken))!,
        };
}
