using Enterprise.Shared.Pagination;
using HotChocolate;
using Organization.Shared.Models;

namespace Organization.Api.GraphQL.Organization;

[GraphQLName("OrganizationOrderInput")]
[GraphQLDescription("Input values for organization order operations.")]
public class OrganizationOrderInput
{
    [GraphQLDescription("Direction in which to sort the results.")]
    [GraphQLName("direction")]
    public OrderDirection Direction { get; set; }


    [GraphQLDescription("Field by which to sort the results.")]
    [GraphQLName("field")]
    public OrganizationOrderField Field { get; set; }
}
