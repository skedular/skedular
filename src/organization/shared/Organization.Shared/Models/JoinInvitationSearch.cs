using Api.Shared.Services.Models;
using Enterprise.Shared.Pagination;
using HotChocolate;

namespace Organization.Shared.Models;

public record JoinInvitationSearchCriteria(
    string? OrganizationCustomDomain,
    InvitationStatus? Status,
    string? InviteeId,
    IReadOnlyList<string>? CustomerEmails);

[GraphQLDescription("Ordering rule for invitations to join an organization.")]
public record JoinOrganizationInvitationOrder(
    [property: GraphQLDescription("Direction in which to order the invitations.")]
    OrderDirection Direction,
    [property: GraphQLDescription("Invitation field used for ordering.")]
    JoinOrganizationInvitationOrderField Field);

[GraphQLDescription("Detailed information about join organization invitation order field.")]
public enum JoinOrganizationInvitationOrderField
{
    [GraphQLDescription("Created at.")]
    CreatedAt,

    [GraphQLDescription("Status.")]
    Status,
}
