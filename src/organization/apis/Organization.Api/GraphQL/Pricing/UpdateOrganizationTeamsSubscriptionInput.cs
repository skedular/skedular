using HotChocolate;
using Organization.Shared.Models.PricingCatalog;

namespace Organization.Api.GraphQL.Pricing;

[GraphQLName("UpdateOrganizationTeamsSubscriptionInput")]
[GraphQLDescription("Input values for update organization teams subscription operations.")]
public class UpdateOrganizationTeamsSubscriptionInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Identifier of the organization to which the request applies.")]
    [GraphQLName("organizationId")]
    public string OrganizationId { get; set; } = string.Empty;


    [GraphQLDescription("Plan code value to set on the update organization teams subscription request.")]
    [GraphQLName("planCode")]
    public PricingCatalogSubscriptionPlanCode PlanCode { get; set; }


    [GraphQLDescription("Purchased user capacity value to set on the update organization teams subscription request.")]
    [GraphQLName("purchasedUserCapacity")]
    public int? PurchasedUserCapacity { get; set; }


    [GraphQLDescription("Purchased location capacity value to set on the update organization teams subscription request.")]
    [GraphQLName("purchasedLocationCapacity")]
    public int? PurchasedLocationCapacity { get; set; }


    [GraphQLDescription("Purchased team capacity value to set on the update organization teams subscription request.")]
    [GraphQLName("purchasedTeamCapacity")]
    public int? PurchasedTeamCapacity { get; set; }
}
