using Enterprise.Shared.Pagination;
using HotChocolate;
using Team.Shared.Models;

namespace Team.Api.GraphQL.Member;

[GraphQLName("TeamMemberOrderInput")]
[GraphQLDescription("Sort direction and field for team member results.")]
public class TeamMemberOrderInput
{
    [GraphQLName("direction")]
    [GraphQLDescription("Sort direction for the selected field.")]
    public OrderDirection Direction { get; set; }

    [GraphQLName("field")]
    [GraphQLDescription("Field by which to sort the results.")]
    public TeamMemberOrderField Field { get; set; }
}
