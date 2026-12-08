using HotChocolate;

namespace Organization.Api.GraphQL.Stripe;

[GraphQLName("DeleteOrganizationStripeConnectAccountInput")]
[GraphQLDescription("Input values for delete organization stripe connect account operations.")]
public class DeleteOrganizationStripeConnectAccountInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Stable identifier for this record.")]
    [GraphQLName("id")]
    public string Id { get; set; } = string.Empty;
}
