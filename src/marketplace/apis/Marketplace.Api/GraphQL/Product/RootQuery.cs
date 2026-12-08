using Enterprise.Shared;
using Enterprise.Shared.GraphQL.Types;
using Enterprise.Shared.Pagination;
using HotChocolate;
using HotChocolate.Types;
using HotChocolate.Types.Composite;
using HotChocolate.Types.Relay;
using Marketplace.Api.Mappers;
using Marketplace.Api.Services;
using Marketplace.Shared.Models;

namespace Marketplace.Api.GraphQL.Product;

[QueryType]
[GraphQLDescription("Queries for products and product versions.")]
public class RootQuery(IGraphQlMapper graphQlMapper)
{
    [GraphQLDescription("Returns a product by its identifier when it is available to the current caller.")]
    [UseResolverScope]
    public async Task<ProductDetails?> ProductAsync([GraphQLDescription("Identifier of the product to retrieve.")] string id,
        [Service] IProductService productService, CancellationToken cancellationToken) =>
        graphQlMapper.MapTo(await productService.GetByIdAsync(id, cancellationToken));

    [GraphQLDescription("Resolves a product entity by its global identifier for internal federated lookups.")]
    [UseResolverScope]
    [Lookup]
    [Internal]
    public async Task<ProductDetails?> ProductByIdAsync(
        [GraphQLDescription("Global identifier of the product to resolve.")] [ID]
        string id,
        [Service]
        IProductService productService,
        CancellationToken cancellationToken) =>
        await ProductAsync(id, productService, cancellationToken);

    [GraphQLDescription("Returns a product version by its identifier.")]
    [UseResolverScope]
    public async Task<ProductVersionDetails?> ProductVersionAsync(
        [GraphQLDescription("Identifier of the product version to retrieve.")]
        string id,
        [Service]
        IProductVersionService productVersionService,
        CancellationToken cancellationToken) =>
        graphQlMapper.MapTo(await productVersionService.GetByIdAsync(id, cancellationToken));

    [GraphQLDescription("Resolves a product version entity by its global identifier for internal federated lookups.")]
    [UseResolverScope]
    [Lookup]
    [Internal]
    public async Task<ProductVersionDetails?> ProductVersionByIdAsync(
        [GraphQLDescription("Global identifier of the product version to resolve.")] [ID]
        string id,
        [Service]
        IProductVersionService productVersionService,
        CancellationToken cancellationToken) =>
        await ProductVersionAsync(id, productVersionService, cancellationToken);

    [GraphQLDescription("Returns a paginated list of products matching the supplied filters and ordering.")]
    [UseResolverScope]
    public async Task<Connection<ProductEdge>> ProductsAsync(
        [GraphQLDescription("Cursor after which to return products.")]
        string? after,
        [GraphQLDescription("Maximum number of products to return after the cursor.")]
        int? first,
        [GraphQLDescription("Cursor before which to return products.")]
        string? before,
        [GraphQLDescription("Maximum number of products to return before the cursor.")]
        int? last,
        [GraphQLDescription("Filters to apply to the product list.")]
        ProductWhereInput where,
        [GraphQLDescription("Ordering rules for the product list.")]
        IEnumerable<ProductOrderInput>? orderBy,
        [Service]
        IProductService productService,
        CancellationToken cancellationToken)
    {
        var (paginatedInfo, edges, totalCount) = await productService.GetPaginatedProductsAsync(
            new PaginationInputParam(after, first, before, last),
            new ProductSearchCriteria(
                where.OrganizationIds.ToSafeCollection(),
                where.OrganizationCustomDomains.ToSafeCollection(),
                where.ProductIds.ToSafeCollection(),
                where.IncludeInactive),
            [.. orderBy.ToSafeCollection().Select(item => new ProductOrder(item.Direction, item.Field))],
            cancellationToken);

        return new Connection<ProductEdge>
        {
            PageInfo = new PageInfo
            {
                HasNextPage = paginatedInfo.HasNextPage,
                HasPreviousPage = paginatedInfo.HasPreviousPage,
                StartCursor = paginatedInfo.StartCursor,
                EndCursor = paginatedInfo.EndCursor,
            },
            Edges = edges.Select(graphQlMapper.MapTo),
            TotalCount = totalCount,
        };
    }
}
