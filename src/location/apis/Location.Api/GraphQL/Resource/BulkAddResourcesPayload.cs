using HotChocolate;

namespace Location.Api.GraphQL.Resource;

[GraphQLName("BulkAddResourcesPayload")]
[GraphQLDescription("Result containing the outcome of a bulk resource creation request.")]
public class BulkAddResourcesPayload
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Results for the bulk add resources payload.")]
    [GraphQLName("results")]
    public IEnumerable<BulkAddResourceRowResult> Results { get; set; } = [];
}
