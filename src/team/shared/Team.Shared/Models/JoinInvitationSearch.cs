using Api.Shared.Services.Models;
using Enterprise.Shared.Pagination;
using HotChocolate;

namespace Team.Shared.Models;

public record JoinInvitationSearchCriteria(string? OrganizationUniqueCustomDomain, string? TeamId, InvitationStatus? Status, string? InviteeId);

[GraphQLDescription("Sort direction and field for the current customer's invitation list.")]
public record JoinTeamInvitationOrder(
    [property: GraphQLDescription("Sort direction for the invitation results.")]
    OrderDirection Direction,
    [property: GraphQLDescription("Invitation field used to order the results.")]
    JoinTeamInvitationOrderField Field);

[GraphQLDescription("Invitation fields that can be used to sort the current customer's invitations.")]
public enum JoinTeamInvitationOrderField
{
    [GraphQLDescription("Sort by when the invitation was created.")]
    CreatedAt,

    [GraphQLDescription("Sort by the invitation status.")]
    Status,
}
