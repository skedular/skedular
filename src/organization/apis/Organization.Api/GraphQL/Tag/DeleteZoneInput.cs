using HotChocolate;

namespace Organization.Api.GraphQL.Tag;

[GraphQLName("DeleteZoneInput")]
[GraphQLDescription("Input values for delete zone operations.")]
public class DeleteZoneInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Stable identifier for this record.")]
    [GraphQLName("id")]
    public string Id { get; set; } = string.Empty;
}
