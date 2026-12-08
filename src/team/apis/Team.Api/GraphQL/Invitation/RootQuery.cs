using Api.Shared.Services.Models;
using Enterprise.Shared;
using Enterprise.Shared.GraphQL.Types;
using Enterprise.Shared.Pagination;
using HotChocolate;
using HotChocolate.Types;
using Team.Api.Mappers;
using Team.Api.Services;
using Team.Shared.Models;
using Team.Shared.Services.Cache;

namespace Team.Api.GraphQL.Invitation;

[QueryType]
[GraphQLDescription("Queries for team invitations and their statuses.")]
public class RootQuery(IGraphQlMapper graphQlMapper)
{
    [GraphQLDescription("Lists the available statuses for invitations to join a team.")]
    public IEnumerable<TeamInvitationStatusDetails> TeamInvitationStatuses() =>
    [
        new()
        {
            Type = InvitationStatus.Pending,
            Name = InvitationStatus.Pending.ToInvitationStatusName(),
        },
        new()
        {
            Type = InvitationStatus.Accepted,
            Name = InvitationStatus.Accepted.ToInvitationStatusName(),
        },
        new()
        {
            Type = InvitationStatus.Rejected,
            Name = InvitationStatus.Rejected.ToInvitationStatusName(),
        },
        new()
        {
            Type = InvitationStatus.Cancelled,
            Name = InvitationStatus.Cancelled.ToInvitationStatusName(),
        },
        new()
        {
            Type = InvitationStatus.Expired,
            Name = InvitationStatus.Expired.ToInvitationStatusName(),
        },
    ];

    [GraphQLDescription("Returns the number of pending invitations addressed to the current customer.")]
    [UseResolverScope]
    public async Task<int> PendingTeamInvitationsCountAsync(
        [Service]
        ICachedCustomerService cachedCustomerService,
        [Service]
        IInvitationService invitationService,
        CancellationToken cancellationToken) =>
        await cachedCustomerService.DoesCustomerExistAsync(cancellationToken)
            ? await invitationService.PendingInvitationsCountAsync(cancellationToken)
            : 0;

    [GraphQLDescription("Returns the current customer's paginated invitations to join teams, with optional filtering and ordering.")]
    [UseResolverScope]
    public async Task<Connection<TeamJoinInvitationEdge>> MyInvitationsToJoinTeamsAsync(
        [GraphQLDescription("Cursor after which to return invitations.")]
        string? after,
        [GraphQLDescription("Maximum number of invitations to return after the cursor.")]
        int? first,
        [GraphQLDescription("Cursor before which to return invitations.")]
        string? before,
        [GraphQLDescription("Maximum number of invitations to return before the cursor.")]
        int? last,
        [GraphQLDescription("Filters to apply to the current customer's invitation list.")]
        MyInvitationsToJoinTeamsWhereInput? where,
        [GraphQLDescription("Ordering rules for the invitation list.")]
        IEnumerable<JoinTeamInvitationOrder>? orderBy,
        [Service]
        IInvitationService invitationService,
        CancellationToken cancellationToken)
    {
        var (paginatedInfo, edges, totalCount) = await invitationService.GetMyPaginatedJoinInvitationsAsync(
            new PaginationInputParam(after, first, before, last),
            new JoinInvitationSearchCriteria(where?.OrganizationCustomDomain, where?.TeamId, where?.Status, null),
            [.. orderBy.ToSafeCollection().Select(item => new JoinTeamInvitationOrder(item.Direction, item.Field))],
            cancellationToken);

        return new Connection<TeamJoinInvitationEdge>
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
