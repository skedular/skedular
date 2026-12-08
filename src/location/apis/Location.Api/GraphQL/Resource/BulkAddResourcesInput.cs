using HotChocolate;

// ReSharper disable ClassNeverInstantiated.Global

namespace Location.Api.GraphQL.Resource;

[GraphQLName("BulkAddResourcesInput")]
[GraphQLDescription("Input values for bulk add resources operations.")]
public class BulkAddResourcesInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Identifier of the location to which the request applies.")]
    [GraphQLName("locationId")]
    public string LocationId { get; set; } = string.Empty;


    [GraphQLDescription("Rows value to set on the bulk add resources request.")]
    [GraphQLName("rows")]
    public IReadOnlyList<BulkAddResourceRowInput> Rows { get; set; } = [];
}
