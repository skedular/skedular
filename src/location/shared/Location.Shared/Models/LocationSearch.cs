using Api.Shared.Services.Models;
using Enterprise.Shared.Pagination;
using HotChocolate;

namespace Location.Shared.Models;

public record LocationSearchCriteria(
    string? OrganizationId,
    string? OrganizationCustomDomain,
    IReadOnlyList<string> LocationIds,
    string? NameContains,
    IReadOnlyList<string> TagIds,
    string? CustomerId,
    IReadOnlyList<LocationType> Types,
    Polygon? SearchBoundaries,
    bool? NotContactedYet,
    OrganizationTagType? ResourceType,
    bool? FilterThoseWithUnverifiedOrganization,
    IReadOnlyList<string> ProductIds);

public record LocationOrder(OrderDirection Direction, LocationOrderField Field);

[GraphQLDescription("Fields that can be used to sort locations.")]
public enum LocationOrderField
{
    [GraphQLDescription("Sort locations by name.")]
    Name,

    [GraphQLDescription("Sort locations by time zone.")]
    Timezone,

    [GraphQLDescription("Sort locations by location type.")]
    Type,
}
