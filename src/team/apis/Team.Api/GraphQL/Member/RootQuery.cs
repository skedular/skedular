using Api.Shared.Services.Models;
using HotChocolate;
using HotChocolate.Types;

namespace Team.Api.GraphQL.Member;

[QueryType]
[GraphQLDescription("Queries for team member roles and membership statuses.")]
public class RootQuery
{
    [GraphQLDescription("Lists the roles that can be assigned to a team member.")]
    public IEnumerable<TeamMemberRoleDetails> TeamMemberRoles() =>
    [
        new()
        {
            Type = TeamMemberRole.Owner,
            Name = TeamMemberRole.Owner.ToTeamMemberRoleName(),
        },
        new()
        {
            Type = TeamMemberRole.Administrator,
            Name = TeamMemberRole.Administrator.ToTeamMemberRoleName(),
        },
        new()
        {
            Type = TeamMemberRole.Member,
            Name = TeamMemberRole.Member.ToTeamMemberRoleName(),
        },
    ];

    [GraphQLDescription("Lists the statuses that can be assigned to a team membership.")]
    public IEnumerable<TeamMemberStatusDetails> TeamMemberStatuses() =>
    [
        new()
        {
            Type = TeamMemberStatus.Active,
            Name = TeamMemberStatus.Active.ToTeamMemberStatusName(),
        },
        new()
        {
            Type = TeamMemberStatus.Inactive,
            Name = TeamMemberStatus.Inactive.ToTeamMemberStatusName(),
        },
    ];
}
