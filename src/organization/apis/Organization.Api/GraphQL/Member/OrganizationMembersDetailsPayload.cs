using HotChocolate;

namespace Organization.Api.GraphQL.Member;

[GraphQLName("OrganizationMembersDetailsPayload")]
[GraphQLDescription("Result returned by organization members details mutations, including any operation errors.")]
public class OrganizationMembersDetailsPayload
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Members for the organization members details payload.")]
    [GraphQLName("members")]
    public IEnumerable<OrganizationMemberDetails> Members { get; set; } = [];
}
