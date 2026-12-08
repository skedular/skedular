using HotChocolate;
using Location.Shared.Models;

namespace Location.Api.GraphQL.Location;

[GraphQLName("AddLocationRestrictedInformationInput")]
[GraphQLDescription("Input values for add location restricted information operations.")]
public class AddLocationRestrictedInformationInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Identifier of the location to which the request applies.")]
    [GraphQLName("locationId")]
    public string LocationId { get; set; } = string.Empty;


    [GraphQLDescription("Title value to set on the add location restricted information request.")]
    [GraphQLName("title")]
    public string Title { get; set; } = string.Empty;


    [GraphQLDescription("Booking category for the requested booking.")]
    [GraphQLName("category")]
    public LocationRestrictedInformationCategory Category { get; set; }


    [GraphQLDescription("Content value to set on the add location restricted information request.")]
    [GraphQLName("content")]
    public string Content { get; set; } = string.Empty;


    [GraphQLDescription("Active value to set on the add location restricted information request.")]
    [GraphQLName("active")]
    public bool Active { get; set; } = true;


    [GraphQLDescription("Sort order value to set on the add location restricted information request.")]
    [GraphQLName("sortOrder")]
    public int SortOrder { get; set; }
}
