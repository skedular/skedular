using Customer.Api.GraphQL.Customer;
using Customer.Api.Mappers;
using Customer.Api.Services;
using Customer.Shared.Models;
using Enterprise.Shared;
using Enterprise.Shared.GraphQL.Types;
using Enterprise.Shared.Pagination;
using HotChocolate;
using HotChocolate.Types;

namespace Customer.Api.GraphQL.Settings;

[QueryType]
[GraphQLDescription("Customer search queries for customers associated with a preferred location.")]
public class RootQuery(IGraphQlMapper graphQlMapper)
{
    [GraphQLDescription("Returns a paginated list of customers who prefer the specified location, with optional name filtering and ordering.")]
    [UseResolverScope]
    public async Task<Connection<CustomerEdge>> CustomersByPreferredLocationAsync(
        [GraphQLDescription("Cursor after which to return results.")]
        string? after,
        [GraphQLDescription("Maximum number of results to return after the cursor.")]
        int? first,
        [GraphQLDescription("Cursor before which to return results.")]
        string? before,
        [GraphQLDescription("Maximum number of results to return before the cursor.")]
        int? last,
        [GraphQLDescription("Location identifier and optional customer-name filter.")]
        CustomersByPreferredLocationWhereInput where,
        [GraphQLDescription("Optional fields and directions used to order the matching customers.")]
        IEnumerable<CustomerOrderInput>? orderBy,
        [Service]
        ICustomerService customerService,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(where.LocationId);

        var (paginatedInfo, edges, totalCount) = await customerService.GetPaginatedCustomersAsync(
            new PaginationInputParam(after, first, before, last),
            new CustomerSearchCriteria(where.NameContains, where.LocationId),
            [.. orderBy.ToSafeCollection().Select(item => new CustomerOrder(item.Direction, item.Field))],
            cancellationToken);

        return new Connection<CustomerEdge>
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
