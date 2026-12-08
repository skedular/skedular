using HotChocolate;
using Marketplace.Shared.Models;

namespace Marketplace.Api.Models;

[GraphQLName("ProductPatchField")]
[GraphQLDescription("Product fields that can be updated.")]
public enum ProductPatchField
{
    [GraphQLDescription("Update the product type.")]
    Type,

    [GraphQLDescription("Update the product currency.")]
    Currency,

    [GraphQLDescription("Update product tags.")]
    Tags,

    [GraphQLDescription("Update product listing images.")]
    FeatureImages,

    [GraphQLDescription("Update product pricing options.")]
    PricingOptions,

    [GraphQLDescription("Update customer-facing listing information.")]
    ListingMetadata,
}

public record ProductPatchRequest(
    string Id,
    IReadOnlySet<ProductPatchField> FieldsToUpdate,
    ProductVersion ProductVersion,
    string? ExpectedProductVersionId = null);
