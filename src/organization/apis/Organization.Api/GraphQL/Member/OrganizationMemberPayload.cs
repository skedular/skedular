using HotChocolate;

namespace Organization.Api.GraphQL.Member;

[GraphQLName("OrganizationMemberPayload")]
[GraphQLDescription("Result returned by organization member mutations, including any operation errors.")]
public class OrganizationMemberPayload
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }
}
