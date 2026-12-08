using Api.Shared.Services.Models;
using HotChocolate;

namespace Marketplace.Api.GraphQL.Product;

[GraphQLName("ProductTypeDetails")]
[GraphQLDescription("A product type and its display label.")]
public class ProductTypeDetails
{
    [GraphQLName("type")]
    [GraphQLDescription("Product type identifier.")]
    public ProductType Type { get; set; }

    [GraphQLName("name")]
    [GraphQLDescription("Human-readable product type label.")]
    public string Name { get; set; } = string.Empty;
}
