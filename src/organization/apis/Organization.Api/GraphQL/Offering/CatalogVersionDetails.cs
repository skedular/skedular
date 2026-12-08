using HotChocolate;
using HotChocolate.Types.Composite;
using Organization.Shared.Models.PricingCatalog;

namespace Organization.Api.GraphQL.Offering;

[GraphQLName("CatalogVersionDetails")]
[Shareable]
[GraphQLDescription("Detailed information about catalog version.")]
public class CatalogVersionDetails
{
    [GraphQLDescription("Classification used to distinguish this catalog version.")]
    [GraphQLName("type")]
    public CatalogVersion Type { get; set; }


    [GraphQLDescription("Display name shown for the catalog version.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;
}
