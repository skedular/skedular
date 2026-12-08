using Enterprise.Shared.Pagination;
using HotChocolate;

namespace Team.Shared.Models;

public record TeamMemberSearchCriteria(string TeamId, string? NameContains);

public record TeamMemberOrder(OrderDirection Direction, TeamMemberOrderField Field);

[GraphQLDescription("Team member fields that can be used to sort a team member list.")]
public enum TeamMemberOrderField
{
    [GraphQLDescription("Sort by the member's team role.")]
    Role,

    [GraphQLDescription("Sort by the member's team membership status.")]
    Status,

    [GraphQLDescription("Sort by the member's display name.")]
    Name,

    [GraphQLDescription("Sort by the member's given name.")]
    GivenName,

    [GraphQLDescription("Sort by the member's middle name.")]
    MiddleName,

    [GraphQLDescription("Sort by the member's family name.")]
    FamilyName,
}
