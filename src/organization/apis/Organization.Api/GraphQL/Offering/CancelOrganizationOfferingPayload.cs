using HotChocolate;

namespace Organization.Api.GraphQL.Offering;

[GraphQLName("CancelOrganizationOfferingPayload")]
[GraphQLDescription("Result returned by cancel organization offering mutations, including any operation errors.")]
public class CancelOrganizationOfferingPayload
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }
}
