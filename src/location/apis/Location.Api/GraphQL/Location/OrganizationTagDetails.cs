using Api.Shared.Services.Models;
using Enterprise.Shared.GraphQL.Types;
using HotChocolate;
using HotChocolate.Types.Composite;

namespace Location.Api.GraphQL.Location;

[GraphQLName("OrganizationTagDetails")]
[EntityKey("id")]
[Shareable]
[GraphQLDescription("A tag associated with a location or resource.")]
public class OrganizationTagDetails : Node
{
    [GraphQLDescription("Display name shown for the organization tag.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;


    [GraphQLDescription("Classification used to distinguish this organization tag.")]
    [GraphQLName("type")]
    public OrganizationTagType? Type { get; set; }


    [GraphQLDescription("Display color assigned to the organization tag.")]
    [GraphQLName("color")]
    public string? Color { get; set; }
}
