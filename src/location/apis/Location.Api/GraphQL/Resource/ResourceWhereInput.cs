using HotChocolate;

namespace Location.Api.GraphQL.Resource;

[GraphQLName("ResourceWhereInput")]
[GraphQLDescription("Input values for resource where operations.")]
public class ResourceWhereInput
{
    [GraphQLDescription("Text that must appear in the record name.")]
    [GraphQLName("nameContains")]
    public string? NameContains { get; set; }


    [GraphQLDescription("Organization tag identifiers used to filter the results.")]
    [GraphQLName("customTagIds")]
    public IEnumerable<string>? CustomTagIds { get; set; }


    [GraphQLDescription("Zone identifiers used to filter the results.")]
    [GraphQLName("zoneIds")]
    public IEnumerable<string>? ZoneIds { get; set; }


    [GraphQLDescription("Product tag identifiers used to filter the results.")]
    [GraphQLName("productTagIds")]
    public IEnumerable<string>? ProductTagIds { get; set; }


    [GraphQLDescription("Floor plan id value to set on the resource where request.")]
    [GraphQLName("floorPlanId")]
    public string? FloorPlanId { get; set; }
}
