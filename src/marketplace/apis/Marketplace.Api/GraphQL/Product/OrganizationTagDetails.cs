using Api.Shared.Services.Models;
using Enterprise.Shared.GraphQL.Types;
using HotChocolate;
using HotChocolate.Types.Composite;

namespace Marketplace.Api.GraphQL.Product;

[GraphQLName("OrganizationTagDetails")]
[EntityKey("id")]
[Shareable]
[GraphQLDescription("A labeled organization tag used to categorize a product.")]
public class OrganizationTagDetails : Node
{
    [GraphQLName("name")]
    [GraphQLDescription("Tag label.")]
    public string Name { get; set; } = string.Empty;

    [GraphQLName("type")]
    [GraphQLDescription("Tag category.")]
    public OrganizationTagType? Type { get; set; }

    [GraphQLName("color")]
    [GraphQLDescription("Color used to display the tag.")]
    public string? Color { get; set; }
}
