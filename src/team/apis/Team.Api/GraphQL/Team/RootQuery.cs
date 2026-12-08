using Enterprise.Shared;
using Enterprise.Shared.GraphQL.Types;
using Enterprise.Shared.Pagination;
using HotChocolate;
using HotChocolate.Types;
using HotChocolate.Types.Composite;
using HotChocolate.Types.Relay;
using Team.Api.Mappers;
using Team.Api.Services;
using Team.Shared.Models;

namespace Team.Api.GraphQL.Team;

[QueryType]
[GraphQLDescription("Queries for teams and the current customer's team memberships.")]
public class RootQuery(IGraphQlMapper graphQlMapper)
{
    [GraphQLDescription("Returns a team by its identifier when it is visible to the current caller.")]
    [UseResolverScope]
    public async Task<TeamDetails?> TeamAsync([GraphQLDescription("The team identifier.")] string id, [Service] ITeamService teamService,
        CancellationToken cancellationToken) =>
        graphQlMapper.MapTo(await teamService.GetByIdAsync(id, false, cancellationToken));

    [GraphQLDescription("Resolves a team by its global identifier for internal federated entity lookups.")]
    [UseResolverScope]
    [Lookup]
    [Internal]
    public async Task<TeamDetails?> TeamByIdAsync(
        [GraphQLDescription("The global identifier of the team to resolve.")] [ID]
        string id,
        [Service]
        ITeamService teamService,
        CancellationToken cancellationToken) =>
        graphQlMapper.MapTo(await teamService.GetByIdAsync(id, true, cancellationToken));

    [GraphQLDescription("Returns a paginated list of teams matching the supplied filters and ordering.")]
    [UseResolverScope]
    public async Task<Connection<TeamEdge>> TeamsAsync(
        [GraphQLDescription("Cursor after which to return teams.")]
        string? after,
        [GraphQLDescription("Maximum number of teams to return after the cursor.")]
        int? first,
        [GraphQLDescription("Cursor before which to return teams.")]
        string? before,
        [GraphQLDescription("Maximum number of teams to return before the cursor.")]
        int? last,
        [GraphQLDescription("Filters to apply to the team list.")]
        TeamWhereInput? where,
        [GraphQLDescription("Ordering rules for the team list.")]
        IEnumerable<TeamOrderInput>? orderBy,
        [Service]
        ITeamService teamService,
        CancellationToken cancellationToken)
    {
        var (paginatedInfo, edges, totalCount) = await teamService.GetPaginatedTeamsAsync(
            new PaginationInputParam(after, first, before, last),
            new TeamSearchCriteria(
                where?.OrganizationId,
                where?.OrganizationCustomDomain,
                null,
                where?.NameContains,
                where is null ? [] : where.PrimaryLocationIds.ToSafeCollection()),
            [.. orderBy.ToSafeCollection().Select(item => new TeamOrder(item.Direction, item.Field))],
            cancellationToken);

        return new Connection<TeamEdge>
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

    [GraphQLDescription("Returns teams visible to a customer, optionally filtered by customer and team criteria.")]
    [UseResolverScope]
    public async Task<Connection<TeamEdge>> CustomerTeamsAsync(
        [GraphQLDescription("Cursor after which to return teams.")]
        string? after,
        [GraphQLDescription("Maximum number of teams to return after the cursor.")]
        int? first,
        [GraphQLDescription("Cursor before which to return teams.")]
        string? before,
        [GraphQLDescription("Maximum number of teams to return before the cursor.")]
        int? last,
        [GraphQLDescription("Filters to apply to the customer's team list.")]
        CustomerTeamWhereInput? where,
        [GraphQLDescription("Ordering rules for the team list.")]
        IEnumerable<TeamOrderInput>? orderBy,
        [Service]
        ITeamService teamService,
        CancellationToken cancellationToken)
    {
        var (paginatedInfo, edges, totalCount) = await teamService.GetPaginatedTeamsAsync(
            new PaginationInputParam(after, first, before, last),
            new TeamSearchCriteria(
                where?.OrganizationId,
                where?.OrganizationCustomDomain,
                where?.CustomerId,
                where?.NameContains,
                where is null ? [] : where.PrimaryLocationIds.ToSafeCollection()),
            [.. orderBy.ToSafeCollection().Select(item => new TeamOrder(item.Direction, item.Field))],
            cancellationToken);

        return new Connection<TeamEdge>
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

    [GraphQLDescription("Returns the teams associated with the current customer, optionally scoped to an organization.")]
    [UseResolverScope]
    public async Task<IEnumerable<TeamDetails>> MyTeamsAsync(
        [GraphQLDescription("Optional organization identifier used to scope the current customer's teams.")]
        string? organizationId,
        [GraphQLDescription("Optional organization custom domain used to scope the current customer's teams.")]
        string? organizationCustomDomain,
        [Service]
        ITeamService teamService,
        CancellationToken cancellationToken) =>
        graphQlMapper.MapTo(await teamService.GetMyTeamsAsync(organizationId, organizationCustomDomain, cancellationToken));
}
