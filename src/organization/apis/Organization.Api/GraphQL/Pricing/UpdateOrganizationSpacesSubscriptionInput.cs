using HotChocolate;
using Organization.Shared.Models.PricingCatalog;

namespace Organization.Api.GraphQL.Pricing;

[GraphQLName("UpdateOrganizationSpacesSubscriptionInput")]
[GraphQLDescription("Input values for update organization spaces subscription operations.")]
public class UpdateOrganizationSpacesSubscriptionInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Identifier of the organization to which the request applies.")]
    [GraphQLName("organizationId")]
    public string OrganizationId { get; set; } = string.Empty;


    [GraphQLDescription("Plan code value to set on the update organization spaces subscription request.")]
    [GraphQLName("planCode")]
    public PricingCatalogSubscriptionPlanCode PlanCode { get; set; }


    [GraphQLDescription("Custom capacity value to set on the update organization spaces subscription request.")]
    [GraphQLName("customCapacity")]
    public int? CustomCapacity { get; set; }
}
