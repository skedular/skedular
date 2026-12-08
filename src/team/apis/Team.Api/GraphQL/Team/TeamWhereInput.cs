using HotChocolate;

namespace Team.Api.GraphQL.Team;

[GraphQLName("TeamWhereInput")]
[GraphQLDescription("Filters for teams in an organization.")]
public class TeamWhereInput
{
    [GraphQLName("organizationId")]
    [GraphQLDescription("Identifier of the organization that owns the team.")]
    public string? OrganizationId { get; set; }

    [GraphQLName("organizationCustomDomain")]
    [GraphQLDescription("Custom domain of the organization used to filter invitations.")]
    public string? OrganizationCustomDomain { get; set; }

    [GraphQLName("nameContains")]
    [GraphQLDescription("Optional text used to match team or member names.")]
    public string? NameContains { get; set; }

    [GraphQLName("primaryLocationIds")]
    [GraphQLDescription("Optional location identifiers used to filter teams.")]
    public IEnumerable<string>? PrimaryLocationIds { get; set; }
}
