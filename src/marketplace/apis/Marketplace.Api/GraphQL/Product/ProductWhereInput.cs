using HotChocolate;

namespace Marketplace.Api.GraphQL.Product;

[GraphQLName("ProductWhereInput")]
[GraphQLDescription("Filters for listing products by organization, product, and active status.")]
public class ProductWhereInput
{
    [GraphQLName("organizationIds")]
    [GraphQLDescription("Organization identifiers used to filter products.")]
    public IEnumerable<string>? OrganizationIds { get; set; }

    [GraphQLName("organizationCustomDomains")]
    [GraphQLDescription("Organization custom domains used to filter products.")]
    public IEnumerable<string>? OrganizationCustomDomains { get; set; }

    [GraphQLName("productIds")]
    [GraphQLDescription("Product identifiers to include in the results.")]
    public IEnumerable<string>? ProductIds { get; set; } = [];

    [GraphQLName("includeInactive")]
    [GraphQLDescription("Whether inactive products should be included.")]
    public bool IncludeInactive { get; set; }
}
