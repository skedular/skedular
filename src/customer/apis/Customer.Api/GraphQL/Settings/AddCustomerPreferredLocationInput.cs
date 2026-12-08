using HotChocolate;

// ReSharper disable ClassNeverInstantiated.Global

namespace Customer.Api.GraphQL.Settings;

[GraphQLName("AddCustomerPreferredLocationInput")]
[GraphQLDescription("The location to add to the signed-in customer’s preferred locations.")]
public class AddCustomerPreferredLocationInput
{
    [GraphQLName("clientMutationId")]
    [GraphQLDescription("The client-provided identifier echoed in the mutation payload, if supplied.")]
    public string? ClientMutationId { get; set; }

    [GraphQLName("locationId")]
    [GraphQLDescription("The identifier of the location to add, remove, or search for.")]
    public string LocationId { get; set; } = string.Empty;
}
