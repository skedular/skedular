using Api.Shared.Services.Models;
using HotChocolate;
using HotChocolate.Types;

namespace Organization.Api.GraphQL.Member;

[QueryType]
[GraphQLDescription("Organization GraphQL query operations.")]
public class RootQuery
{
    [GraphQLDescription("Lists the available organization member roles.")]
    public IEnumerable<OrganizationMemberRoleDetails> OrganizationMemberRoles() =>
    [
        new()
        {
            Type = OrganizationMemberRole.Owner,
            Name = OrganizationMemberRole.Owner.ToOrganizationMemberRoleName(),
        },
        new()
        {
            Type = OrganizationMemberRole.Administrator,
            Name = OrganizationMemberRole.Administrator.ToOrganizationMemberRoleName(),
        },
        new()
        {
            Type = OrganizationMemberRole.Member,
            Name = OrganizationMemberRole.Member.ToOrganizationMemberRoleName(),
        },
    ];

    [GraphQLDescription("Lists the available organization member statuses.")]
    public IEnumerable<OrganizationMemberStatusDetails> OrganizationMemberStatuses() =>
    [
        new()
        {
            Type = OrganizationMemberStatus.Active,
            Name = OrganizationMemberStatus.Active.ToOrganizationMemberStatusName(),
        },
        new()
        {
            Type = OrganizationMemberStatus.Inactive,
            Name = OrganizationMemberStatus.Inactive.ToOrganizationMemberStatusName(),
        },
    ];
}
