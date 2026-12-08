using HotChocolate;

namespace Organization.Api.GraphQL.Offering;

[GraphQLName("UpdateOrganizationOfferingPayload")]
[GraphQLDescription("Result returned by update organization offering mutations, including any operation errors.")]
public class UpdateOrganizationOfferingPayload
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }
}
