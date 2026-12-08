using Enterprise.Shared.Pagination;
using HotChocolate;

namespace Team.Shared.Models;

public record TeamSearchCriteria(
    string? OrganizationId,
    string? OrganizationCustomDomain,
    string? CustomerId,
    string? NameContains,
    IReadOnlyList<string> PrimaryLocationIds);

public record TeamOrder(OrderDirection Direction, TeamOrderField Field);

[GraphQLDescription("Team fields that can be used to sort a team list.")]
public enum TeamOrderField
{
    [GraphQLDescription("Sort by the team name.")]
    Name,

    [GraphQLDescription("Sort by the team descriptive text.")]
    About,
}
