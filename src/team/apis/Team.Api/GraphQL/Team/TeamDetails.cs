using Api.Shared.Services.Models;
using Enterprise.Shared;
using Enterprise.Shared.GraphQL.Types;
using Enterprise.Shared.Pagination;
using HotChocolate;
using HotChocolate.Types;
using HotChocolate.Types.Composite;
using Team.Api.GraphQL.Member;
using Team.Api.Mappers;
using Team.Api.Services;
using Team.Shared.Models;

namespace Team.Api.GraphQL.Team;

[GraphQLName("TeamDetails")]
[GraphQLDescription("A team profile, including its organization, optional primary location, members, and available actions.")]
[EntityKey("id")]
public class TeamDetails : Node
{
    [GraphQLName("name")]
    [GraphQLDescription("The display name of the team.")]
    public string Name { get; set; } = string.Empty;

    [GraphQLName("about")]
    [GraphQLDescription("Optional descriptive text about the team.")]
    public string? About { get; set; }

    [GraphQLName("organizationId")]
    [GraphQLDescription("Identifier of the organization that owns the team.")]
    public string OrganizationId { get; set; } = string.Empty;

    [GraphQLName("organizationCustomDomain")]
    [GraphQLDescription("Custom domain of the organization used to filter invitations.")]
    public string OrganizationCustomDomain { get; set; } = string.Empty;

    [GraphQLName("primaryLocationId")]
    [GraphQLDescription("Optional identifier of the team’s primary location.")]
    public string? PrimaryLocationId { get; set; }

    [GraphQLName("timezone")]
    [GraphQLDescription("The team's time zone identifier, when configured.")]
    public string? Timezone { get; set; }

    [GraphQLName("canModify")]
    [GraphQLDescription("Whether the current caller can modify this team.")]
    public bool CanModify { get; set; }

    [GraphQLName("canDelete")]
    [GraphQLDescription("Whether the current caller can delete this team.")]
    public bool CanDelete { get; set; }

    [GraphQLName("canInvitePeople")]
    [GraphQLDescription("Whether the current caller can invite people to this team.")]
    public bool CanInvitePeople { get; set; }

    [GraphQLName("featureImages")]
    [GraphQLDescription("Images displayed as part of the team's profile.")]
    public IEnumerable<CdnImageFile> FeatureImages { get; set; } = [];

    [GraphQLDescription("Returns a paginated list of members belonging to this team.")]
    [UseResolverScope]
    public async Task<Connection<TeamMemberEdge>> MembersAsync(
        [GraphQLDescription("Cursor after which to return members.")]
        string? after,
        [GraphQLDescription("Maximum number of members to return after the cursor.")]
        int? first,
        [GraphQLDescription("Cursor before which to return members.")]
        string? before,
        [GraphQLDescription("Maximum number of members to return before the cursor.")]
        int? last,
        [GraphQLDescription("Filters to apply to the team member list.")]
        TeamMemberWhereInput? where,
        [GraphQLDescription("Ordering rules for the team member list.")]
        IEnumerable<TeamMemberOrderInput>? orderBy,
        [Parent]
        TeamDetails team,
        [Service]
        ITeamMemberService teamMemberService,
        [Service]
        IGraphQlMapper graphQlMapper,
        CancellationToken cancellationToken)
    {
        var (paginatedInfo, edges, totalCount) = await teamMemberService.GetPaginatedMembersAsync(
            new PaginationInputParam(after, first, before, last),
            new TeamMemberSearchCriteria(team.Id, where?.NameContains),
            [.. orderBy.ToSafeCollection().Select(item => new TeamMemberOrder(item.Direction, item.Field))],
            cancellationToken);

        return new Connection<TeamMemberEdge>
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

[ObjectType<TeamDetails>]
public static partial class TeamDetailsType
{
    static partial void Configure(IObjectTypeDescriptor<TeamDetails> descriptor)
    {
        descriptor.Ignore(item => item.OrganizationId);
        descriptor.Ignore(item => item.OrganizationCustomDomain);
        descriptor.Ignore(item => item.PrimaryLocationId);
    }

    [GraphQLDescription("Organization that owns this team.")]
    public static OrganizationDetails GetOrganization([Parent] TeamDetails item) => new(item.OrganizationId, item.OrganizationCustomDomain);

    [GraphQLDescription("Primary location associated with this team, when configured.")]
    public static LocationDetails? GetPrimaryLocation([Parent] TeamDetails item) => string.IsNullOrWhiteSpace(item.PrimaryLocationId)
        ? null
        : new LocationDetails(item.PrimaryLocationId);
}
