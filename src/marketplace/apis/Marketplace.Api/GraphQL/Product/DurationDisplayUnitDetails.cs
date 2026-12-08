using Api.Shared.Services.Models;
using HotChocolate;

namespace Marketplace.Api.GraphQL.Product;

[GraphQLName("DurationDisplayUnitDetails")]
[GraphQLDescription("A duration display unit and its display label.")]
public sealed class DurationDisplayUnitDetails
{
    [GraphQLName("type")]
    [GraphQLDescription("Duration unit used to display a pricing duration.")]
    public DurationDisplayUnit Type { get; set; }

    [GraphQLName("name")]
    [GraphQLDescription("Human-readable duration unit label.")]
    public string Name { get; set; } = string.Empty;
}
