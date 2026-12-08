using HotChocolate;

namespace Location.Api.GraphQL.Location;

[GraphQLName("LocationPayload")]
[GraphQLDescription("Result containing the location affected by a mutation.")]
public class LocationPayload
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Location for the location payload.")]
    [GraphQLName("location")]
    public LocationDetails Location { get; set; } = new();
}
