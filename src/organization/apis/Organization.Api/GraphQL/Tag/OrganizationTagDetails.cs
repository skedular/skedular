using Api.Shared.Services.Models;
using Enterprise.Shared.GraphQL.Types;
using HotChocolate;
using HotChocolate.Types.Composite;

namespace Organization.Api.GraphQL.Tag;

[GraphQLName("OrganizationTagDetails")]
[EntityKey("id")]
[Shareable]
[GraphQLDescription("Detailed information about organization tag.")]
public class OrganizationTagDetails : Node
{
    [GraphQLDescription("Display name shown for the organization tag.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;


    [GraphQLDescription("Description of the organization tag.")]
    [GraphQLName("description")]
    public string? Description { get; set; }


    [GraphQLDescription("Classification used to distinguish this organization tag.")]
    [GraphQLName("type")]
    public OrganizationTagType Type { get; set; }


    [GraphQLDescription("Display color assigned to the organization tag.")]
    [GraphQLName("color")]
    public string? Color { get; set; }
}
