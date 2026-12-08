using HotChocolate;

namespace Location.Api.GraphQL.Location;

[GraphQLName("HostListingProductReady")]
[GraphQLDescription("A host listing notification that a product is ready.")]
public class HostListingProductReadyDetails
{
    [GraphQLName("locationId")]
    [GraphQLDescription("Identifier of the location whose listing product is ready.")]
    public string LocationId { get; set; } = string.Empty;

    [GraphQLName("product")]
    [GraphQLDescription("Product included in the listing readiness notification, when available.")]
    public HostListingProductReadyProductDetails? Product { get; set; }
}
