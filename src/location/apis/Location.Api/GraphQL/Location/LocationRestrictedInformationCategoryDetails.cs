using HotChocolate;
using Location.Shared.Models;

namespace Location.Api.GraphQL.Location;

[GraphQLName("LocationRestrictedInformationCategoryDetails")]
[GraphQLDescription("A restricted information category and its display label.")]
public class LocationRestrictedInformationCategoryDetails
{
    [GraphQLDescription("Category assigned to the location restricted information category.")]
    [GraphQLName("category")]
    public LocationRestrictedInformationCategory Category { get; set; }


    [GraphQLDescription("Display name shown for the location restricted information category.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;
}
