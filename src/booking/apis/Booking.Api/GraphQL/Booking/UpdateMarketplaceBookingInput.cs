using Api.Shared.Services.Models;
using Booking.Api.Models;
using HotChocolate;

namespace Booking.Api.GraphQL.Booking;

[GraphQLName("UpdateMarketplaceBookingInput")]
[GraphQLDescription("Input values for update marketplace booking operations.")]
public class UpdateMarketplaceBookingInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Stable identifier for this operation.")]
    [GraphQLName("id")]
    public required string Id { get; set; }


    [GraphQLDescription("Fields to update; omitted fields retain their current values.")]
    [GraphQLName("fieldsToUpdate")]
    public HashSet<MarketplaceBookingPatchField> FieldsToUpdate { get; set; } = [];


    [GraphQLDescription("Identifiers for the related customer record.")]
    [GraphQLName("customerIds")]
    public IEnumerable<string> CustomerIds { get; set; } = [];


    [GraphQLDescription("Identifiers for the related organization record.")]
    [GraphQLName("organizationIds")]
    public IEnumerable<string>? OrganizationIds { get; set; }


    [GraphQLDescription("Organization custom domains used to scope the request.")]
    [GraphQLName("organizationCustomDomains")]
    public IEnumerable<string>? OrganizationCustomDomains { get; set; }


    [GraphQLDescription("Identifiers for the related team record.")]
    [GraphQLName("teamIds")]
    public IEnumerable<string>? TeamIds { get; set; } = [];


    [GraphQLDescription("Notes attached to the booking or record.")]
    [GraphQLName("notes")]
    public string? Notes { get; set; }


    [GraphQLDescription("Booking category for the requested booking.")]
    [GraphQLName("category")]
    public BookingCategory? Category { get; set; }
}
