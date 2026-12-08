using Api.Shared.Services.Models;
using HotChocolate;

namespace Team.Api.GraphQL.Invitation;

[GraphQLName("TeamInvitationStatusDetails")]
[GraphQLDescription("A team invitation status and its display label.")]
public class TeamInvitationStatusDetails
{
    [GraphQLName("type")]
    [GraphQLDescription("Invitation status value used in the API.")]
    public InvitationStatus Type { get; set; }

    [GraphQLName("name")]
    [GraphQLDescription("Human-readable label for the invitation status.")]
    public string Name { get; set; } = string.Empty;
}
