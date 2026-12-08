using Enterprise.Shared.Pagination;
using HotChocolate;

namespace Organization.Shared.Models;

public record OrganizationStripeConnectAccountSearchCriteria(
    string? OrganizationId,
    string? OrganizationCustomDomain,
    string? NameContains,
    bool? OnboardingCompleted);

public record OrganizationStripeConnectAccountOrder(OrderDirection Direction, OrganizationStripeConnectAccountOrderField Field);

[GraphQLDescription("Detailed information about organization stripe connect account order field.")]
public enum OrganizationStripeConnectAccountOrderField
{
    [GraphQLDescription("Name.")]
    Name,
}
