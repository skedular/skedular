using HotChocolate;
using HotChocolate.Types.Composite;

namespace Api.Shared.Services.Models;

[GraphQLDescription("Customer-facing title, description, and included features for a product listing.")]
[Shareable]
public record ListingMetadata(
    [property: GraphQLDescription("Longer description shown on the product listing.")]
    string? About,
    [property: GraphQLDescription("Title shown on the product listing.")]
    string? Title,
    [property: GraphQLDescription("Optional subtitle shown below the listing title.")]
    string? SubTitle,
    [property: GraphQLDescription("Features included with the product, shown on the listing.")]
    IReadOnlyList<string>? IncludedFeatures)
{
    public static ListingMetadata Empty => new(string.Empty, string.Empty, string.Empty, []);
}
