using HotChocolate;
using Organization.Api.Models;

namespace Organization.Api.GraphQL.Stripe;

[GraphQLName("UpdateOrganizationStripeConnectAccountInput")]
[GraphQLDescription("Input values for update organization stripe connect account operations.")]
public class UpdateOrganizationStripeConnectAccountInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Stable identifier for this record.")]
    [GraphQLName("id")]
    public string Id { get; set; } = string.Empty;


    [GraphQLDescription("Fields to update; omitted fields retain their current values.")]
    [GraphQLName("fieldsToUpdate")]
    public HashSet<OrganizationStripeConnectAccountPatchField> FieldsToUpdate { get; set; } = [];


    [GraphQLDescription("Display name to assign to the record.")]
    [GraphQLName("name")]
    public string? Name { get; set; }
}
