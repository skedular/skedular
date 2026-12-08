using HotChocolate;

namespace Organization.Api.GraphQL.Stripe;

[GraphQLName("SetOrganizationStripeConnectAccountAsDefaultInput")]
[GraphQLDescription("Input values for set organization stripe connect account as default operations.")]
public class SetOrganizationStripeConnectAccountAsDefaultInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Stable identifier for this record.")]
    [GraphQLName("id")]
    public string Id { get; set; } = string.Empty;
}
