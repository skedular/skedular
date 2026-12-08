using Api.Shared.Services.Models;
using HotChocolate;
using Team.Api.Models;

namespace Team.Api.GraphQL.Team;

[GraphQLName("UpdateTeamInput")]
[GraphQLDescription("Team identifier and fields to change.")]
public class UpdateTeamInput
{
    [GraphQLName("clientMutationId")]
    [GraphQLDescription("Optional client-provided identifier echoed in the mutation payload.")]
    public string? ClientMutationId { get; set; }

    [GraphQLName("id")]
    [GraphQLDescription("Identifier of the team or invitation affected by this operation.")]
    public string Id { get; set; } = string.Empty;

    [GraphQLName("fieldsToUpdate")]
    [GraphQLDescription("Fields that should be applied from this patch input.")]
    public HashSet<TeamPatchField> FieldsToUpdate { get; set; } = [];

    [GraphQLName("name")]
    [GraphQLDescription("Display name of the team.")]
    public string Name { get; set; } = string.Empty;

    [GraphQLName("about")]
    [GraphQLDescription("Optional descriptive text about the team.")]
    public string? About { get; set; }

    [GraphQLName("primaryLocationId")]
    [GraphQLDescription("Optional identifier of the team’s primary location.")]
    public string? PrimaryLocationId { get; set; }

    [GraphQLName("timezone")]
    [GraphQLDescription("Time zone identifier used for team-related scheduling.")]
    public string? Timezone { get; set; }

    [GraphQLName("featureImages")]
    [GraphQLDescription("Image files displayed on the team profile.")]
    public IEnumerable<CdnImageFile>? FeatureImages { get; set; } = [];
}
