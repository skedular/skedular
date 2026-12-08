using HotChocolate;

namespace Location.Api.GraphQL.Location;

[GraphQLName("DeleteLocationRestrictedInformationInput")]
[GraphQLDescription("Input values for delete location restricted information operations.")]
public class DeleteLocationRestrictedInformationInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Stable identifier for this record.")]
    [GraphQLName("id")]
    public string Id { get; set; } = string.Empty;
}
