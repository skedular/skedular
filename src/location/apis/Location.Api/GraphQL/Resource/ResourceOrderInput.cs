using Enterprise.Shared.Pagination;
using HotChocolate;
using Location.Shared.Models;

namespace Location.Api.GraphQL.Resource;

[GraphQLName("ResourceOrderInput")]
[GraphQLDescription("Input values for resource order operations.")]
public class ResourceOrderInput
{
    [GraphQLDescription("Direction in which to sort the results.")]
    [GraphQLName("direction")]
    public OrderDirection Direction { get; set; }


    [GraphQLDescription("Field by which to sort the results.")]
    [GraphQLName("field")]
    public ResourceOrderField Field { get; set; }
}
