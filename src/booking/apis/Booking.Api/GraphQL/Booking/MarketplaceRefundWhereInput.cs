using HotChocolate;

namespace Booking.Api.GraphQL.Booking;

[GraphQLName("MarketplaceRefundWhereInput")]
[GraphQLDescription("Input values for marketplace refund where operations.")]
public sealed class MarketplaceRefundWhereInput
{
    [GraphQLDescription("Organization custom domain used to scope the request.")]
    [GraphQLName("organizationCustomDomain")]
    public string? OrganizationCustomDomain { get; set; }


    [GraphQLDescription("Search value to set on the marketplace refund where request.")]
    [GraphQLName("search")]
    public string? Search { get; set; }


    [GraphQLDescription("Statuses value to set on the marketplace refund where request.")]
    [GraphQLName("statuses")]
    public IEnumerable<string>? Statuses { get; set; }


    [GraphQLDescription("Requested at gte value to set on the marketplace refund where request.")]
    [GraphQLName("requestedAtGte")]
    public DateTimeOffset? RequestedAtGte { get; set; }


    [GraphQLDescription("Requested at lte value to set on the marketplace refund where request.")]
    [GraphQLName("requestedAtLte")]
    public DateTimeOffset? RequestedAtLte { get; set; }
}
