using HotChocolate;
using Location.Api.Models;

namespace Location.Api.GraphQL.Resource;

[GraphQLName("UpdateResourceInput")]
[GraphQLDescription("Input values for update resource operations.")]
public class UpdateResourceInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Stable identifier for this record.")]
    [GraphQLName("id")]
    public string Id { get; set; } = string.Empty;


    [GraphQLDescription("Fields to update; omitted fields retain their current values.")]
    [GraphQLName("fieldsToUpdate")]
    public HashSet<ResourcePatchField> FieldsToUpdate { get; set; } = [];


    [GraphQLDescription("Display name to assign to the record.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;


    [GraphQLDescription("Inactive value to set on the update resource request.")]
    [GraphQLName("inactive")]
    public bool Inactive { get; set; }


    [GraphQLDescription("Require booking approval value to set on the update resource request.")]
    [GraphQLName("requireBookingApproval")]
    public bool RequireBookingApproval { get; set; }


    [GraphQLDescription("Color value to set on the update resource request.")]
    [GraphQLName("color")]
    public string? Color { get; set; }


    [GraphQLDescription("Capacity value to set on the update resource request.")]
    [GraphQLName("capacity")]
    public int Capacity { get; set; }


    [GraphQLDescription("Organization tag identifiers used to filter the results.")]
    [GraphQLName("customTagIds")]
    public IEnumerable<string> CustomTagIds { get; set; } = [];


    [GraphQLDescription("Zone identifiers used to filter the results.")]
    [GraphQLName("zoneIds")]
    public IEnumerable<string> ZoneIds { get; set; } = [];


    [GraphQLDescription("Product tag identifiers used to filter the results.")]
    [GraphQLName("productTagIds")]
    public IEnumerable<string> ProductTagIds { get; set; } = [];


    [GraphQLDescription("Organization resource type id value to set on the update resource request.")]
    [GraphQLName("organizationResourceTypeId")]
    public string OrganizationResourceTypeId { get; set; } = string.Empty;
}
