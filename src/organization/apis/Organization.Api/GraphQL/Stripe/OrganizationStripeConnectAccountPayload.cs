using HotChocolate;

namespace Organization.Api.GraphQL.Stripe;

[GraphQLName("OrganizationStripeConnectAccountPayload")]
[GraphQLDescription("Result returned by organization stripe connect account mutations, including any operation errors.")]
public class OrganizationStripeConnectAccountPayload
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Organization stripe connect account for the organization stripe connect account payload.")]
    [GraphQLName("organizationStripeConnectAccount")]
    public OrganizationStripeConnectAccountDetails OrganizationStripeConnectAccount { get; set; } = new();
}
