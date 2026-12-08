using Enterprise.Shared.GraphQL.Types;
using HotChocolate;
using Location.Shared.Models;

namespace Location.Api.GraphQL.Location;

[GraphQLName("LocationRestrictedInformationDetails")]
[GraphQLDescription("Restricted guidance associated with a location.")]
public class LocationRestrictedInformationDetails : Node
{
    [GraphQLDescription("Title for the location restricted information.")]
    [GraphQLName("title")]
    public string Title { get; set; } = string.Empty;


    [GraphQLDescription("Category assigned to the location restricted information.")]
    [GraphQLName("category")]
    public LocationRestrictedInformationCategory Category { get; set; }


    [GraphQLDescription("Content for the location restricted information.")]
    [GraphQLName("content")]
    public string Content { get; set; } = string.Empty;


    [GraphQLDescription("Active for the location restricted information.")]
    [GraphQLName("active")]
    public bool Active { get; set; }


    [GraphQLDescription("Sort order for the location restricted information.")]
    [GraphQLName("sortOrder")]
    public int SortOrder { get; set; }


    [GraphQLDescription("Location id for the location restricted information.")]
    [GraphQLName("locationId")]
    public string LocationId { get; set; } = string.Empty;
}
