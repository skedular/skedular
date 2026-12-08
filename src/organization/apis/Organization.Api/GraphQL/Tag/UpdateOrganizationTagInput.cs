using HotChocolate;
using Organization.Api.Models;

namespace Organization.Api.GraphQL.Tag;

[GraphQLName("UpdateOrganizationTagInput")]
[GraphQLDescription("Input values for update organization tag operations.")]
public class UpdateOrganizationTagInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Stable identifier for this record.")]
    [GraphQLName("id")]
    public string Id { get; set; } = string.Empty;


    [GraphQLDescription("Fields to update; omitted fields retain their current values.")]
    [GraphQLName("fieldsToUpdate")]
    public HashSet<OrganizationTagPatchField> FieldsToUpdate { get; set; } = [];


    [GraphQLDescription("Display name to assign to the record.")]
    [GraphQLName("name")]
    public string? Name { get; set; }


    [GraphQLDescription("Description value to set on the update organization tag request.")]
    [GraphQLName("description")]
    public string? Description { get; set; }


    [GraphQLDescription("Color value to set on the update organization tag request.")]
    [GraphQLName("color")]
    public string? Color { get; set; }
}
