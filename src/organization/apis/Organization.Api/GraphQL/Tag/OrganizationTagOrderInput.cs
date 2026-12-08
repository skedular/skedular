using Enterprise.Shared.Pagination;
using HotChocolate;
using Organization.Shared.Models;

namespace Organization.Api.GraphQL.Tag;

[GraphQLName("OrganizationTagOrderInput")]
[GraphQLDescription("Input values for organization tag order operations.")]
public class OrganizationTagOrderInput
{
    [GraphQLDescription("Direction in which to sort the results.")]
    [GraphQLName("direction")]
    public OrderDirection Direction { get; set; }


    [GraphQLDescription("Field by which to sort the results.")]
    [GraphQLName("field")]
    public OrganizationTagOrderField Field { get; set; }
}
