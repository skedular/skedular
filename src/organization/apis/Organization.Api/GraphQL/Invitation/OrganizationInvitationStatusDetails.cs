using Api.Shared.Services.Models;
using HotChocolate;

namespace Organization.Api.GraphQL.Invitation;

[GraphQLName("OrganizationInvitationStatusDetails")]
[GraphQLDescription("Organization invitation status value and display label.")]
public class OrganizationInvitationStatusDetails
{
    [GraphQLDescription("Classification used to distinguish this organization invitation status.")]
    [GraphQLName("type")]
    public InvitationStatus Type { get; set; }


    [GraphQLDescription("Display name shown for the organization invitation status.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;
}
