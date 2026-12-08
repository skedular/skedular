using HotChocolate;

// ReSharper disable ClassNeverInstantiated.Global

namespace Customer.Api.GraphQL.Settings;

[GraphQLName("AddCustomerFavouriteLocationInput")]
[GraphQLDescription("The location to mark as a favorite for the signed-in customer.")]
public class AddCustomerFavouriteLocationInput
{
    [GraphQLName("clientMutationId")]
    [GraphQLDescription("The client-provided identifier echoed in the mutation payload, if supplied.")]
    public string? ClientMutationId { get; set; }

    [GraphQLName("locationId")]
    [GraphQLDescription("The identifier of the location to add, remove, or search for.")]
    public string LocationId { get; set; } = string.Empty;
}
