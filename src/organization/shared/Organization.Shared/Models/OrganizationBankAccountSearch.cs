using Enterprise.Shared.Pagination;
using HotChocolate;

namespace Organization.Shared.Models;

public record OrganizationBankAccountSearchCriteria(string? OrganizationId, string? OrganizationCustomDomain, string? NameContains);

public record OrganizationBankAccountOrder(OrderDirection Direction, OrganizationBankAccountOrderField Field);

[GraphQLDescription("Detailed information about organization bank account order field.")]
public enum OrganizationBankAccountOrderField
{
    [GraphQLDescription("Name.")]
    Name,
}
