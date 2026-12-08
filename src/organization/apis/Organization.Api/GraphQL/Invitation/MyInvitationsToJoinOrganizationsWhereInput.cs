using Api.Shared.Services.Models;
using HotChocolate;

namespace Organization.Api.GraphQL.Invitation;

[GraphQLName("MyInvitationsToJoinOrganizationsWhereInput")]
[GraphQLDescription("Input values for my invitations to join organizations where operations.")]
public class MyInvitationsToJoinOrganizationsWhereInput
{
    [GraphQLDescription("Organization custom domain used to scope the request.")]
    [GraphQLName("organizationCustomDomain")]
    public string? OrganizationCustomDomain { get; set; }


    [GraphQLDescription("Lifecycle status used to filter or update the record.")]
    [GraphQLName("status")]
    public InvitationStatus? Status { get; set; }
}
