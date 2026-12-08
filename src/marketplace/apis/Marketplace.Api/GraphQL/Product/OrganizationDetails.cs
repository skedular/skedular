using HotChocolate;

namespace Marketplace.Api.GraphQL.Product;

[GraphQLName("Marketplace_OrganizationDetails")]
[GraphQLDescription("Organization identity and public information displayed with a product.")]
public class OrganizationDetails
{
    [GraphQLName("uniqueId")]
    [GraphQLDescription("Unique identifier of the organization.")]
    public string Id { get; set; } = string.Empty;

    [GraphQLName("customDomain")]
    [GraphQLDescription("Custom domain used to identify the organization.")]
    public string? CustomDomain { get; set; }

    [GraphQLName("name")]
    [GraphQLDescription("Organization name shown with the product.")]
    public string Name { get; set; } = string.Empty;

    [GraphQLName("website")]
    [GraphQLDescription("Organization website URL.")]
    public string? Website { get; set; }

    [GraphQLName("customerFacingTermsAndConditionsUrl")]
    [GraphQLDescription("URL of the customer-facing terms and conditions.")]
    public string? CustomerFacingTermsAndConditionsUrl { get; set; }

    [GraphQLName("logoUrl")]
    [GraphQLDescription("URL of the organization logo.")]
    public string? LogoUrl { get; set; }
}
