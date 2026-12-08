using Enterprise.Shared.Pagination;
using HotChocolate;

namespace Customer.Shared.Models;

public record CustomerSearchCriteria(string? NameContains, string? LocationId);

public record CustomerOrder(OrderDirection Direction, CustomerOrderField Field);

[GraphQLDescription("Customer profile fields available for sorting customer search results.")]
public enum CustomerOrderField
{
    [GraphQLDescription("Sort by professional designation.")]
    Designation,

    [GraphQLDescription("Sort by title.")]
    Title,

    [GraphQLDescription("Sort by display name.")]
    Name,

    [GraphQLDescription("Sort by given name.")]
    GivenName,

    [GraphQLDescription("Sort by middle name.")]
    MiddleName,

    [GraphQLDescription("Sort by family name.")]
    FamilyName,

    [GraphQLDescription("Sort by time zone.")]
    Timezone,

    [GraphQLDescription("Sort by locale.")]
    Locale,

    [GraphQLDescription("Sort by phone number.")]
    PhoneNumber,
}
