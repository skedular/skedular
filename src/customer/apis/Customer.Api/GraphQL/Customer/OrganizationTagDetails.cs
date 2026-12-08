using Api.Shared.Services.Models;
using Enterprise.Shared.GraphQL.Types;
using HotChocolate;
using HotChocolate.Types.Composite;

namespace Customer.Api.GraphQL.Customer;

[GraphQLName("OrganizationTagDetails")]
[EntityKey("id")]
[Shareable]
[GraphQLDescription("A customer preference tag with its display name, category, and color.")]
public class OrganizationTagDetails : Node
{
    [GraphQLName("name")]
    [GraphQLDescription("The display name of the organization tag.")]
    public string Name { get; set; } = string.Empty;

    [GraphQLName("type")]
    [GraphQLDescription("The category that identifies the kind of organization tag.")]
    public OrganizationTagType? Type { get; set; }

    [GraphQLName("color")]
    [GraphQLDescription("The tag's display color, when one is configured.")]
    public string? Color { get; set; }
}
