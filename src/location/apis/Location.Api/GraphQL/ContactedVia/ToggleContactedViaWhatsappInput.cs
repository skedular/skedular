using HotChocolate;

// ReSharper disable ClassNeverInstantiated.Global

namespace Location.Api.GraphQL.ContactedVia;

[GraphQLName("ToggleContactedViaWhatsappInput")]
[GraphQLDescription("Input values for toggle contacted via whatsapp operations.")]
public class ToggleContactedViaWhatsappInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Identifier of the location to which the request applies.")]
    [GraphQLName("locationId")]
    public string LocationId { get; set; } = string.Empty;
}
