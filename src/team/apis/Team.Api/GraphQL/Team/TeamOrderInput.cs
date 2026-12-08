using Enterprise.Shared.Pagination;
using HotChocolate;
using Team.Shared.Models;

namespace Team.Api.GraphQL.Team;

[GraphQLName("TeamOrderInput")]
[GraphQLDescription("Sort direction and field for team results.")]
public class TeamOrderInput
{
    [GraphQLName("direction")]
    [GraphQLDescription("Sort direction for the selected field.")]
    public OrderDirection Direction { get; set; }

    [GraphQLName("field")]
    [GraphQLDescription("Field by which to sort the results.")]
    public TeamOrderField Field { get; set; }
}
