using HotChocolate;

namespace Organization.Api.GraphQL.Pricing;

[GraphQLName("UpdateOrganizationTeamsSubscriptionPayload")]
[GraphQLDescription("Result returned by update organization teams subscription mutations, including any operation errors.")]
public class UpdateOrganizationTeamsSubscriptionPayload
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Organization teams subscription for the update organization teams subscription payload.")]
    [GraphQLName("organizationTeamsSubscription")]
    public OrganizationTeamsSubscriptionDetails OrganizationTeamsSubscription { get; set; } = new();
}
