using HotChocolate;

namespace Organization.Api.GraphQL.Stripe;

[GraphQLName("OrganizationStripeConnectAccountsPayload")]
[GraphQLDescription("Result returned by organization stripe connect accounts mutations, including any operation errors.")]
public class OrganizationStripeConnectAccountsPayload
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Organization stripe connect accounts for the organization stripe connect accounts payload.")]
    [GraphQLName("organizationStripeConnectAccounts")]
    public IEnumerable<OrganizationStripeConnectAccountDetails> OrganizationStripeConnectAccounts { get; set; } = [];
}
