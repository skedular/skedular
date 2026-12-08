using Api.Shared.Services.Models;
using Enterprise.Shared.Pagination;
using HotChocolate;

namespace Booking.Shared.Models;

public record MarketplaceBookingSubscriptionSearchCriteria(
    DateTimeOffset? StartedAtGt,
    DateTimeOffset? StartedAtGte,
    DateTimeOffset? StartedAtLt,
    DateTimeOffset? StartedAtLte,
    DateTimeOffset? CancelledAtGt,
    DateTimeOffset? CancelledAtGte,
    DateTimeOffset? CancelledAtLt,
    DateTimeOffset? CancelledAtLte,
    DateTimeOffset? NextRenewalAtGt,
    DateTimeOffset? NextRenewalAtGte,
    DateTimeOffset? NextRenewalAtLt,
    DateTimeOffset? NextRenewalAtLte,
    string? NameContains,
    MarketplaceBookingSubscriptionStatus? Status,
    bool? IncludeMineOnly,
    string? OrganizationId,
    string? OrganizationCustomDomain,
    IReadOnlyList<string> TeamIds,
    IReadOnlyList<string> CustomerIds,
    IReadOnlyList<MarketplaceBookingSubscriptionStatus>? Statuses = null,
    IReadOnlyList<PaymentStatus>? PaymentStatuses = null);

public record MarketplaceBookingSubscriptionAccessScope(
    IReadOnlyList<string> OrganizationIds,
    IReadOnlyList<string> TeamIds);

public record MarketplaceBookingSubscriptionOrder(OrderDirection Direction, MarketplaceBookingSubscriptionOrderField Field);

[GraphQLDescription("Values that describe marketplace booking subscription in the Booking API.")]
public enum MarketplaceBookingSubscriptionOrderField
{
    [GraphQLDescription("Sort results by started at.")]
    StartedAt,

    [GraphQLDescription("Cancelled at.")]
    CancelledAt,

    [GraphQLDescription("Next renewal at.")]
    NextRenewalAt,

    [GraphQLDescription("Sort results by status.")]
    Status,
}
