using HotChocolate;

namespace Location.Api.GraphQL.Resource;

[GraphQLName("BulkAddResourceRowResult")]
[GraphQLDescription("Outcome and resource details for one row in a bulk resource import.")]
public class BulkAddResourceRowResult
{
    [GraphQLDescription("Row index for the bulk add resource row result.")]
    [GraphQLName("rowIndex")]
    public int RowIndex { get; set; }


    [GraphQLDescription("Created resources for the bulk add resource row result.")]
    [GraphQLName("createdResources")]
    public IEnumerable<ResourceDetails> CreatedResources { get; set; } = [];


    [GraphQLDescription("Failure reason for the bulk add resource row result.")]
    [GraphQLName("failureReason")]
    public string? FailureReason { get; set; }
}
