using HotChocolate;

namespace Organization.Api.GraphQL.Organization;

[GraphQLName("DeleteOrganizationInput")]
[GraphQLDescription("Input values for delete organization operations.")]
public class DeleteOrganizationInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Stable identifier for this record.")]
    [GraphQLName("id")]
    public string? Id { get; set; }


    [GraphQLDescription("Custom domain value to set on the delete organization request.")]
    [GraphQLName("customDomain")]
    public string? CustomDomain { get; set; }
}
