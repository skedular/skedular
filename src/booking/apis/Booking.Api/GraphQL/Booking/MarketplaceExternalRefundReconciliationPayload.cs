using HotChocolate;

namespace Booking.Api.GraphQL.Booking;

[GraphQLName("MarketplaceExternalRefundReconciliationPayload")]
[GraphQLDescription("Result returned by marketplace external refund reconciliation mutations, including any operation errors.")]
public class MarketplaceExternalRefundReconciliationPayload
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Reconciliation for the marketplace external refund reconciliation payload.")]
    [GraphQLName("reconciliation")]
    public MarketplaceExternalRefundReconciliationDetails Reconciliation { get; set; } = new();
}
