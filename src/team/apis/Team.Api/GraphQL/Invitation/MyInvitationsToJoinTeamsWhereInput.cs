using Api.Shared.Services.Models;
using HotChocolate;

namespace Team.Api.GraphQL.Invitation;

[GraphQLName("MyInvitationsToJoinTeamsWhereInput")]
[GraphQLDescription("Filters for invitations addressed to the current customer.")]
public class MyInvitationsToJoinTeamsWhereInput
{
    [GraphQLName("organizationCustomDomain")]
    [GraphQLDescription("Custom domain of the organization used to filter invitations.")]
    public string? OrganizationCustomDomain { get; set; }

    [GraphQLName("teamId")]
    [GraphQLDescription("Identifier of the team associated with the invitation.")]
    public string? TeamId { get; set; }

    [GraphQLName("status")]
    [GraphQLDescription("Membership or invitation status to apply or filter by.")]
    public InvitationStatus? Status { get; set; }
}
