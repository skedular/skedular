using HotChocolate;

namespace Organization.Api.GraphQL.Tag;

[GraphQLName("AddProductTagInput")]
[GraphQLDescription("Input values for add product tag operations.")]
public class AddProductTagInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Stable identifier for this record.")]
    [GraphQLName("id")]
    public string? Id { get; set; }


    [GraphQLDescription("Display name to assign to the record.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;


    [GraphQLDescription("Description value to set on the add product tag request.")]
    [GraphQLName("description")]
    public string? Description { get; set; }


    [GraphQLDescription("Identifier of the organization to which the request applies.")]
    [GraphQLName("organizationId")]
    public string? OrganizationId { get; set; }


    [GraphQLDescription("Organization custom domain used to scope the request.")]
    [GraphQLName("organizationCustomDomain")]
    public string? OrganizationCustomDomain { get; set; }


    [GraphQLDescription("Color value to set on the add product tag request.")]
    [GraphQLName("color")]
    public string? Color { get; set; }
}
