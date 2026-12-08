using HotChocolate;

namespace Organization.Api.GraphQL.Pricing;

[GraphQLName("UpdateOrganizationSpacesSubscriptionPayload")]
[GraphQLDescription("Result returned by update organization spaces subscription mutations, including any operation errors.")]
public class UpdateOrganizationSpacesSubscriptionPayload
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Organization spaces subscription for the update organization spaces subscription payload.")]
    [GraphQLName("organizationSpacesSubscription")]
    public OrganizationSpacesSubscriptionDetails OrganizationSpacesSubscription { get; set; } = new();
}
