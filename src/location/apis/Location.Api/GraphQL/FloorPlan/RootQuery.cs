using Enterprise.Shared;
using Enterprise.Shared.GraphQL.Types;
using Enterprise.Shared.Pagination;
using HotChocolate;
using HotChocolate.Types;
using HotChocolate.Types.Composite;
using HotChocolate.Types.Relay;
using Location.Api.Mappers;
using Location.Api.Services;
using Location.Shared.Models;

namespace Location.Api.GraphQL.FloorPlan;

[QueryType]
[GraphQLDescription("Queries for locations, floor plans, resources, analytics, and location choices.")]
public class RootQuery(IGraphQlMapper graphQlMapper)
{
    [UseResolverScope]
    [GraphQLDescription("Returns a floor plan by its identifier.")]
    public async Task<FloorPlanDetails?> FloorPlanAsync(
        [GraphQLDescription("Unique identifier of the record requested by this operation.")]
        string id,
        [Service]
        IFloorPlanService floorPlanService,
        CancellationToken cancellationToken) =>
        graphQlMapper.MapTo(await floorPlanService.GetByIdAsync(id, cancellationToken));

    [UseResolverScope]
    [Lookup]
    [Internal]
    [GraphQLDescription("Resolves a floor plan entity by its global identifier for internal federated lookups.")]
    public async Task<FloorPlanDetails?> FloorPlanByIdAsync(
        [GraphQLDescription("Unique identifier of the record requested by this operation.")] [ID]
        string id,
        [Service]
        IFloorPlanService floorPlanService,
        CancellationToken cancellationToken) =>
        await FloorPlanAsync(id, floorPlanService, cancellationToken);

    [UseResolverScope]
    [GraphQLDescription("Returns a paginated list of floor plans matching the supplied filters and ordering.")]
    public async Task<Connection<FloorPlanEdge>> FloorPlansAsync(
        [GraphQLDescription("Pagination cursor after which to return results.")]
        string? after,
        [GraphQLDescription("Maximum number of results to return after the cursor.")]
        int? first,
        [GraphQLDescription("Pagination cursor before which to return results.")]
        string? before,
        [GraphQLDescription("Maximum number of results to return before the cursor.")]
        int? last,
        [GraphQLDescription("Filters to apply to the results.")]
        FloorPlanWhereInput where,
        [GraphQLDescription("Ordering rules for the results.")]
        IEnumerable<FloorPlanOrderInput>? orderBy,
        [Service]
        IFloorPlanService floorPlanService,
        CancellationToken cancellationToken)
    {
        var (paginatedInfo, edges, totalCount) = await floorPlanService.GetPaginatedFloorPlansAsync(
            new PaginationInputParam(after, first, before, last),
            new FloorPlanSearchCriteria(where.LocationId),
            [.. orderBy.ToSafeCollection().Select(item => new FloorPlanOrder(item.Direction, item.Field))],
            cancellationToken);

        return new Connection<FloorPlanEdge>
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
