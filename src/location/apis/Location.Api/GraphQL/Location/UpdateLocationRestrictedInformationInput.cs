using HotChocolate;
using Location.Api.Models;
using Location.Shared.Models;

namespace Location.Api.GraphQL.Location;

[GraphQLName("UpdateLocationRestrictedInformationInput")]
[GraphQLDescription("Input values for update location restricted information operations.")]
public class UpdateLocationRestrictedInformationInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Stable identifier for this record.")]
    [GraphQLName("id")]
    public string Id { get; set; } = string.Empty;


    [GraphQLDescription("Fields to update; omitted fields retain their current values.")]
    [GraphQLName("fieldsToUpdate")]
    public HashSet<LocationRestrictedInformationPatchField> FieldsToUpdate { get; set; } = [];


    [GraphQLDescription("Title value to set on the update location restricted information request.")]
    [GraphQLName("title")]
    public string Title { get; set; } = string.Empty;


    [GraphQLDescription("Booking category for the requested booking.")]
    [GraphQLName("category")]
    public LocationRestrictedInformationCategory Category { get; set; }


    [GraphQLDescription("Content value to set on the update location restricted information request.")]
    [GraphQLName("content")]
    public string Content { get; set; } = string.Empty;


    [GraphQLDescription("Active value to set on the update location restricted information request.")]
    [GraphQLName("active")]
    public bool Active { get; set; } = true;


    [GraphQLDescription("Sort order value to set on the update location restricted information request.")]
    [GraphQLName("sortOrder")]
    public int SortOrder { get; set; }
}
