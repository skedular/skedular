using Api.Shared.Services.Models;
using Enterprise.Shared.GraphQL.Types;
using HotChocolate;
using HotChocolate.Types;
using Organization.Api.GraphQL.Member;
using Organization.Api.GraphQL.Organization;

namespace Organization.Api.GraphQL.Invitation;

[GraphQLName("InviteCustomerToJoinOrganizationDetails")]
[GraphQLDescription("Detailed information about invite customer to join organization.")]
public class InviteCustomerToJoinOrganizationDetails : Node
{
    [GraphQLDescription("Email address associated with the invite customer to join organization.")]
    [GraphQLName("email")]
    public string? Email { get; set; }


    [GraphQLDescription("Current lifecycle status of the invite customer to join organization.")]
    [GraphQLName("status")]
    public OrganizationInvitationStatusDetails Status { get; set; } = new();


    [GraphQLDescription("Role for the invite customer to join organization.")]
    [GraphQLName("role")]
    public OrganizationMemberRole Role { get; set; }


    [GraphQLDescription("Organization that owns or scopes the invite customer to join organization.")]
    [GraphQLName("organization")]
    public OrganizationDetails Organization { get; set; } = new();

    [GraphQLName("createdById")]
    public string CreatedById { get; set; } = string.Empty;

    [GraphQLName("inviteeId")]
    public string? InviteeId { get; set; }
}

[ObjectType<InviteCustomerToJoinOrganizationDetails>]
public static partial class InviteCustomerToJoinOrganizationDetailsType
{
    static partial void Configure(IObjectTypeDescriptor<InviteCustomerToJoinOrganizationDetails> descriptor)
    {
        descriptor.Ignore(item => item.CreatedById);
        descriptor.Ignore(item => item.InviteeId);
    }

    [GraphQLDescription("Returns created by for this InviteCustomerToJoinOrganization.")]
    public static CustomerDetails GetCreatedBy([Parent] InviteCustomerToJoinOrganizationDetails item)
        => new(item.CreatedById);

    [GraphQLDescription("Returns invitee for this InviteCustomerToJoinOrganization.")]
    public static CustomerDetails? GetInvitee([Parent] InviteCustomerToJoinOrganizationDetails item)
        => string.IsNullOrWhiteSpace(item.InviteeId) ? null : new CustomerDetails(item.InviteeId);
}
