using Api.Shared.Services.Models;
using HotChocolate;
using HotChocolate.Types.Composite;

namespace Marketplace.Api.GraphQL.Product;

[GraphQLName("CurrencyDetails")]
[Shareable]
[GraphQLDescription("A currency option and its display label.")]
public class CurrencyDetails
{
    [GraphQLName("type")]
    [GraphQLDescription("Currency code supported for product pricing.")]
    public Currency Type { get; set; }

    [GraphQLName("name")]
    [GraphQLDescription("Human-readable currency label.")]
    public string Name { get; set; } = string.Empty;
}
