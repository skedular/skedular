using HotChocolate;

namespace Location.Api.GraphQL.Resource;

[GraphQLName("ResourcesPayload")]
[GraphQLDescription("Result containing resources affected by a bulk mutation.")]
public class ResourcesPayload
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Resources for the resources payload.")]
    [GraphQLName("resources")]
    public IEnumerable<ResourceDetails> Resources { get; set; } = [];
}
