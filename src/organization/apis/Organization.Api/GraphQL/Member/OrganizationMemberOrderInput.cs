using Enterprise.Shared.Pagination;
using HotChocolate;
using Organization.Shared.Models;

namespace Organization.Api.GraphQL.Member;

[GraphQLName("OrganizationMemberOrderInput")]
[GraphQLDescription("Input values for organization member order operations.")]
public class OrganizationMemberOrderInput
{
    [GraphQLDescription("Direction in which to sort the results.")]
    [GraphQLName("direction")]
    public OrderDirection Direction { get; set; }


    [GraphQLDescription("Field by which to sort the results.")]
    [GraphQLName("field")]
    public OrganizationMemberOrderField Field { get; set; }
}
