using HotChocolate;

namespace Team.Api.GraphQL.Team;

[GraphQLName("AddTeamMemberInput")]
[GraphQLDescription("Identifies the team and customer or organization member to add.")]
public class AddTeamMemberInput
{
    [GraphQLName("clientMutationId")]
    [GraphQLDescription("Optional client-provided identifier echoed in the mutation payload.")]
    public string? ClientMutationId { get; set; }

    [GraphQLName("id")]
    [GraphQLDescription("Identifier of the team or invitation affected by this operation.")]
    public string Id { get; set; } = string.Empty;

    [GraphQLName("customerId")]
    [GraphQLDescription("Identifier of the customer associated with this membership.")]
    public string? CustomerId { get; set; }

    [GraphQLName("organizationMemberId")]
    [GraphQLDescription("Identifier of the organization membership associated with this team member.")]
    public string? OrganizationMemberId { get; set; }
}
