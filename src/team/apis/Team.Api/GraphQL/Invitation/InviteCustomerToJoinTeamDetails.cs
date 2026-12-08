using Api.Shared.Services.Models;
using Enterprise.Shared.GraphQL.Types;
using HotChocolate;
using HotChocolate.Types;
using Team.Api.GraphQL.Member;
using Team.Api.GraphQL.Team;

namespace Team.Api.GraphQL.Invitation;

[GraphQLName("InviteCustomerToJoinTeamDetails")]
[GraphQLDescription("An invitation for a customer to join a team, including its status and assigned role.")]
public class InviteCustomerToJoinTeamDetails : Node
{
    [GraphQLName("email")]
    [GraphQLDescription("Email address to which the invitation was sent.")]
    public string? Email { get; set; }

    [GraphQLName("status")]
    [GraphQLDescription("Current status of the invitation.")]
    public TeamInvitationStatusDetails Status { get; set; } = new();

    [GraphQLName("role")]
    [GraphQLDescription("Team role assigned to the invitee when they join.")]
    public TeamMemberRole Role { get; set; }

    [GraphQLName("team")]
    [GraphQLDescription("Team the invitee was invited to join.")]
    public TeamDetails Team { get; set; } = new();

    [GraphQLName("createdById")]
    public string CreatedById { get; set; } = string.Empty;

    [GraphQLName("inviteeId")]
    public string? InviteeId { get; set; }
}

[ObjectType<InviteCustomerToJoinTeamDetails>]
public static partial class InviteCustomerToJoinTeamDetailsType
{
    static partial void Configure(IObjectTypeDescriptor<InviteCustomerToJoinTeamDetails> descriptor)
    {
        descriptor.Ignore(item => item.CreatedById);
        descriptor.Ignore(item => item.InviteeId);
    }

    [GraphQLDescription("Customer who created the invitation.")]
    public static CustomerDetails GetCreatedBy([Parent] InviteCustomerToJoinTeamDetails item)
        => new(item.CreatedById);

    [GraphQLDescription("Customer who accepted the invitation, when it has been accepted.")]
    public static CustomerDetails? GetInvitee([Parent] InviteCustomerToJoinTeamDetails item)
        => string.IsNullOrWhiteSpace(item.InviteeId) ? null : new CustomerDetails(item.InviteeId);
}
