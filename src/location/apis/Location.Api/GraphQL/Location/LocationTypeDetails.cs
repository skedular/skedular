using Api.Shared.Services.Models;
using HotChocolate;

namespace Location.Api.GraphQL.Location;

[GraphQLName("LocationTypeDetails")]
[GraphQLDescription("A location type and its display label.")]
public class LocationTypeDetails
{
    [GraphQLDescription("Classification used to distinguish this location type.")]
    [GraphQLName("type")]
    public LocationType Type { get; set; }


    [GraphQLDescription("Display name shown for the location type.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;
}
