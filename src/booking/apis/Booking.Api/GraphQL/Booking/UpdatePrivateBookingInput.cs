using Api.Shared.Services.Models;
using Booking.Api.Models;
using HotChocolate;

namespace Booking.Api.GraphQL.Booking;

[GraphQLName("UpdatePrivateBookingInput")]
[GraphQLDescription("Input values for update private booking operations.")]
public class UpdatePrivateBookingInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Stable identifier for this operation.")]
    [GraphQLName("id")]
    public required string Id { get; set; }


    [GraphQLDescription("Fields to update; omitted fields retain their current values.")]
    [GraphQLName("fieldsToUpdate")]
    public HashSet<PrivateBookingPatchField> FieldsToUpdate { get; set; } = [];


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


    [GraphQLDescription("Time boundary for from.")]
    [GraphQLName("from")]
    public DateTimeOffset From { get; set; }


    [GraphQLDescription("Time boundary for until.")]
    [GraphQLName("until")]
    public DateTimeOffset Until { get; set; }


    [GraphQLDescription("Notes attached to the booking or record.")]
    [GraphQLName("notes")]
    public string? Notes { get; set; }


    [GraphQLDescription("Booking category for the requested booking.")]
    [GraphQLName("category")]
    public BookingCategory? Category { get; set; }


    [GraphQLDescription("Identifiers for the related resource record.")]
    [GraphQLName("resourceIds")]
    public IEnumerable<string>? ResourceIds { get; set; } = [];
}
