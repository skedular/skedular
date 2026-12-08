using HotChocolate;

namespace Location.Api.GraphQL.Location;

[GraphQLName("HostListingProductReadyProduct")]
[GraphQLDescription("Product information included in a host listing readiness notification.")]
public class HostListingProductReadyProductDetails
{
    [GraphQLName("id")]
    [GraphQLDescription("Identifier of the product.")]
    public string Id { get; set; } = string.Empty;

    [GraphQLName("inactive")]
    [GraphQLDescription("Whether the product is inactive and unavailable for new purchases.")]
    public bool Inactive { get; set; }
}
