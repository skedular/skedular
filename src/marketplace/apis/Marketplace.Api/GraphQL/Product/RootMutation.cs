using Enterprise.Shared.Sanitization;
using HotChocolate;
using HotChocolate.Types;
using Marketplace.Api.Mappers;
using Marketplace.Api.Models;
using Marketplace.Api.Services;

namespace Marketplace.Api.GraphQL.Product;

[MutationType]
[GraphQLDescription("Operations that create, duplicate, update, and manage Marketplace products.")]
public class RootMutation(IGraphQlMapper graphQlMapper)
{
    [GraphQLDescription("Creates a copy of an existing product.")]
    [UseResolverScope]
    public async Task<ProductPayload> DuplicateProductAsync(
        [GraphQLDescription("Identifier of the product to duplicate and values for its new copy.")]
        DuplicateProductInput input,
        [Service]
        IProductService productService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            Product = graphQlMapper.MapTo(await productService.DuplicateAsync(input.Id, cancellationToken))!,
        };

    [GraphQLDescription("Creates a product with the supplied details and pricing options.")]
    [UseResolverScope]
    public async Task<ProductPayload> AddProductAsync(
        [GraphQLDescription("Organization and product details used to create the product.")]
        AddProductInput input,
        [Service]
        IProductService productService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            Product = graphQlMapper.MapTo(
                await productService.AddAsync(
                    input.Id,
                    input.OrganizationId,
                    input.OrganizationCustomDomain,
                    graphQlMapper.MapTo(input),
                    cancellationToken))!,
        };

    [GraphQLDescription("Updates the supplied product fields and returns the updated product.")]
    [UseResolverScope]
    public async Task<ProductPayload> UpdateProductAsync(
        [GraphQLDescription("Product identifier, patch values, and fields to update.")]
        UpdateProductInput input,
        [Service]
        IProductService productService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            Product = graphQlMapper.MapTo(
                await productService.UpdateAsync(
                    new ProductPatchRequest(input.Id, input.FieldsToUpdate, graphQlMapper.MapTo(input), input.ExpectedProductVersionId),
                    cancellationToken))!,
        };

    [GraphQLDescription("Deletes the specified products.")]
    [UseResolverScope]
    public async Task<ProductsPayload> DeleteProductsAsync(
        [GraphQLDescription("Product identifiers to delete.")]
        DeleteProductsInput input,
        [Service]
        IProductService productService,
        CancellationToken cancellationToken)
    {
        var products = await productService.DeleteAsync([.. input.Ids.RemoveInvalidIds()], cancellationToken);
        return new ProductsPayload
        {
            ClientMutationId = input.ClientMutationId,
            Products = products.Select(graphQlMapper.MapTo)!,
        };
    }

    [GraphQLDescription("Marks the specified products as active.")]
    [UseResolverScope]
    public async Task<ProductsPayload> ActivateProductsAsync(
        [GraphQLDescription("Product identifiers to activate.")]
        ActivateProductsInput input,
        [Service]
        IProductService productService,
        CancellationToken cancellationToken)
    {
        var products = await productService.ActivateAsync([.. input.Ids.RemoveInvalidIds()], cancellationToken);
        return new ProductsPayload
        {
            ClientMutationId = input.ClientMutationId,
            Products = products.Select(graphQlMapper.MapTo)!,
        };
    }

    [GraphQLDescription("Marks the specified products as inactive.")]
    [UseResolverScope]
    public async Task<ProductsPayload> DeactivateProductsAsync(
        [GraphQLDescription("Product identifiers to deactivate.")]
        DeactivateProductsInput input,
        [Service]
        IProductService productService,
        CancellationToken cancellationToken)
    {
        var products = await productService.DeactivateAsync([.. input.Ids.RemoveInvalidIds()], cancellationToken);
        return new ProductsPayload
        {
            ClientMutationId = input.ClientMutationId,
            Products = products.Select(graphQlMapper.MapTo)!,
        };
    }
}
