using HotChocolate;

// ReSharper disable ClassNeverInstantiated.Global

namespace Location.Api.GraphQL.Resource;

[GraphQLName("BulkAddResourceRowInput")]
[GraphQLDescription("Input values for bulk add resource row operations.")]
public class BulkAddResourceRowInput
{
    [GraphQLDescription("Organization resource type tag id value to set on the bulk add resource row request.")]
    [GraphQLName("organizationResourceTypeTagId")]
    public string OrganizationResourceTypeTagId { get; set; } = string.Empty;


    [GraphQLDescription("Base name value to set on the bulk add resource row request.")]
    [GraphQLName("baseName")]
    public string? BaseName { get; set; }


    [GraphQLDescription("Number of items or credits requested.")]
    [GraphQLName("quantity")]
    public int Quantity { get; set; }


    [GraphQLDescription("Organization tag identifiers used to filter the results.")]
    [GraphQLName("customTagIds")]
    public IReadOnlyList<string> CustomTagIds { get; set; } = [];


    [GraphQLDescription("Zone identifiers used to filter the results.")]
    [GraphQLName("zoneIds")]
    public IReadOnlyList<string> ZoneIds { get; set; } = [];


    [GraphQLDescription("Product tag identifiers used to filter the results.")]
    [GraphQLName("productTagIds")]
    public IReadOnlyList<string> ProductTagIds { get; set; } = [];
}
