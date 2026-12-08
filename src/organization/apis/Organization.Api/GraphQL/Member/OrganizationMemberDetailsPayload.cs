using HotChocolate;

namespace Organization.Api.GraphQL.Member;

[GraphQLName("OrganizationMemberDetailsPayload")]
[GraphQLDescription("Result returned by organization member details mutations, including any operation errors.")]
public class OrganizationMemberDetailsPayload
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Member for the organization member details payload.")]
    [GraphQLName("member")]
    public OrganizationMemberDetails? Member { get; set; }
}
