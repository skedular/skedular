using Api.Shared.Services.Models;
using HotChocolate;

namespace Team.Api.GraphQL.Team;

[GraphQLName("AddTeamInput")]
[GraphQLDescription("Team details and optional initial members used to create a team.")]
public class AddTeamInput
{
    [GraphQLName("clientMutationId")]
    [GraphQLDescription("Optional client-provided identifier echoed in the mutation payload.")]
    public string? ClientMutationId { get; set; }

    [GraphQLName("id")]
    [GraphQLDescription("Identifier of the team or invitation affected by this operation.")]
    public string? Id { get; set; }

    [GraphQLName("name")]
    [GraphQLDescription("Display name of the team.")]
    public string Name { get; set; } = string.Empty;

    [GraphQLName("about")]
    [GraphQLDescription("Optional descriptive text about the team.")]
    public string? About { get; set; }

    [GraphQLName("organizationId")]
    [GraphQLDescription("Identifier of the organization that owns the team.")]
    public string? OrganizationId { get; set; }

    [GraphQLName("organizationCustomDomain")]
    [GraphQLDescription("Custom domain of the organization used to filter invitations.")]
    public string? OrganizationCustomDomain { get; set; }

    [GraphQLName("primaryLocationId")]
    [GraphQLDescription("Optional identifier of the team’s primary location.")]
    public string? PrimaryLocationId { get; set; }

    [GraphQLName("timezone")]
    [GraphQLDescription("Time zone identifier used for team-related scheduling.")]
    public string? Timezone { get; set; }

    [GraphQLName("customerIds")]
    [GraphQLDescription("Customer identifiers to include in the team membership set.")]
    public IEnumerable<string> CustomerIds { get; set; } = [];

    [GraphQLName("organizationMemberIds")]
    [GraphQLDescription("Organization member identifiers to include in the team membership set.")]
    public IEnumerable<string> OrganizationMemberIds { get; set; } = [];

    [GraphQLName("featureImages")]
    [GraphQLDescription("Image files displayed on the team profile.")]
    public IEnumerable<CdnImageFile>? FeatureImages { get; set; } = [];
}
