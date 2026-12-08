using HotChocolate;

namespace Location.Api.GraphQL.Resource;

[GraphQLName("ResourcePayload")]
[GraphQLDescription("Result containing the resource affected by a mutation.")]
public class ResourcePayload
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Resource assigned to the resource payload.")]
    [GraphQLName("resource")]
    public ResourceDetails Resource { get; set; } = new();
}
