using HotChocolate;

namespace Customer.Api.GraphQL.Settings;

[GraphQLName("RemoveCustomerFavouriteLocationInput")]
[GraphQLDescription("The location to remove from the signed-in customer’s favorites.")]
public class RemoveCustomerFavouriteLocationInput
{
    [GraphQLName("clientMutationId")]
    [GraphQLDescription("The client-provided identifier echoed in the mutation payload, if supplied.")]
    public string? ClientMutationId { get; set; }

    [GraphQLName("locationId")]
    [GraphQLDescription("The identifier of the location to add, remove, or search for.")]
    public string LocationId { get; set; } = string.Empty;
}
