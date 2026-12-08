using HotChocolate;
using Organization.Api.Models;

namespace Organization.Api.GraphQL.Offering;

[GraphQLName("UpdateOrganizationOfferingInput")]
[GraphQLDescription("Input values for update organization offering operations.")]
public class UpdateOrganizationOfferingInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Identifier of the organization to which the request applies.")]
    [GraphQLName("organizationId")]
    public string? OrganizationId { get; set; }


    [GraphQLDescription("Organization custom domain used to scope the request.")]
    [GraphQLName("organizationCustomDomain")]
    public string? OrganizationCustomDomain { get; set; }


    [GraphQLDescription("Fields to update; omitted fields retain their current values.")]
    [GraphQLName("fieldsToUpdate")]
    public HashSet<OrganizationOfferingPatchField> FieldsToUpdate { get; set; } = [];


    [GraphQLDescription("Offering code value to set on the update organization offering request.")]
    [GraphQLName("offeringCode")]
    public string? OfferingCode { get; set; }
}
