using Enterprise.Shared.Pagination;
using HotChocolate;

namespace Booking.Shared.Models;

/// <summary>
///     Specifies the field to sort resource availability day view results by.
/// </summary>
[GraphQLDescription("Values that describe resource availability order by field in the Booking API.")]
public enum ResourceAvailabilityOrderByField
{
    [GraphQLDescription("Sort results by resource name.")]
    ResourceName,

    [GraphQLDescription("Sort results by resource type.")]
    ResourceType,

    [GraphQLDescription("Location name.")]
    LocationName,

    [GraphQLDescription("Sort results by zone name.")]
    ZoneName,
}

/// <summary>
///     A single sort clause for the resource availability day view query.
///     Multiple clauses may be combined; the first clause is the primary sort,
///     subsequent clauses act as tie-breakers.
/// </summary>
/// <param name="Direction">Ascending or Descending.</param>
/// <param name="Field">The field to sort by.</param>
public record ResourceAvailabilityOrder(OrderDirection Direction, ResourceAvailabilityOrderByField Field);
