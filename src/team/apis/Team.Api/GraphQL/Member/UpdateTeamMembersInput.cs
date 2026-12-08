using HotChocolate;
using Team.Api.Models;

namespace Team.Api.GraphQL.Member;

[GraphQLName("UpdateTeamMembersInput")]
[GraphQLDescription("Team identifier and membership changes to apply.")]
public class UpdateTeamMembersInput
{
    [GraphQLName("clientMutationId")]
    [GraphQLDescription("Optional client-provided identifier echoed in the mutation payload.")]
    public string? ClientMutationId { get; set; }

    [GraphQLName("id")]
    [GraphQLDescription("Identifier of the team or invitation affected by this operation.")]
    public string Id { get; set; } = string.Empty;

    [GraphQLName("fieldsToUpdate")]
    [GraphQLDescription("Fields that should be applied from this patch input.")]
    public HashSet<TeamMembersPatchField> FieldsToUpdate { get; set; } = [];

    [GraphQLName("customerIds")]
    [GraphQLDescription("Customer identifiers to include in the team membership set.")]
    public IEnumerable<string> CustomerIds { get; set; } = [];

    [GraphQLName("organizationMemberIds")]
    [GraphQLDescription("Organization member identifiers to include in the team membership set.")]
    public IEnumerable<string> OrganizationMemberIds { get; set; } = [];
}
