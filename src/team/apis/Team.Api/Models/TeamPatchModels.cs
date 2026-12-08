using HotChocolate;

namespace Team.Api.Models;

[GraphQLName("TeamPatchField")]
[GraphQLDescription("Team fields that can be changed by the team update mutation.")]
public enum TeamPatchField
{
    [GraphQLDescription("Update the team name.")]
    Name,

    [GraphQLDescription("Update the team's descriptive text.")]
    About,

    [GraphQLDescription("Update the team's primary location.")]
    PrimaryLocation,

    [GraphQLDescription("Update the team's time zone.")]
    Timezone,

    [GraphQLDescription("Update the team's profile images.")]
    FeatureImages,
}

[GraphQLName("TeamMembersPatchField")]
[GraphQLDescription("Team member collections that can be changed by the member update mutation.")]
public enum TeamMembersPatchField
{
    [GraphQLDescription("Replace the team member collection.")]
    Members,
}

[GraphQLName("TeamAndMembersPatchField")]
[GraphQLDescription("Team and member sections that can be changed together.")]
public enum TeamAndMembersPatchField
{
    [GraphQLDescription("Apply team profile changes.")]
    Team,

    [GraphQLDescription("Apply team membership changes.")]
    Members,
}

public record TeamPatchRequest(
    Shared.Models.Team Team,
    IReadOnlySet<TeamPatchField> FieldsToUpdate);

public record TeamAndMembersPatchRequest(
    Shared.Models.Team Team,
    IReadOnlySet<TeamAndMembersPatchField> FieldsToUpdate);
