using HotChocolate;

namespace Organization.Api.GraphQL.Stripe;

[GraphQLName("DeleteOrganizationStripeConnectAccountsInput")]
[GraphQLDescription("Input values for delete organization stripe connect accounts operations.")]
public class DeleteOrganizationStripeConnectAccountsInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Identifiers of the records to include in the operation.")]
    [GraphQLName("ids")]
    public IEnumerable<string> Ids { get; set; } = [];
}
