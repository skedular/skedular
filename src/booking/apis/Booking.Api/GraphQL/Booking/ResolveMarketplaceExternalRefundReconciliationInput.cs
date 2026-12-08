using HotChocolate;

namespace Booking.Api.GraphQL.Booking;

[GraphQLName("ResolveMarketplaceExternalRefundReconciliationInput")]
[GraphQLDescription("Input values for resolve marketplace external refund reconciliation operations.")]
public class ResolveMarketplaceExternalRefundReconciliationInput
{
    [GraphQLDescription("Identifiers for the related organization record.")]
    [GraphQLName("organizationId")]
    public string OrganizationId { get; set; } = string.Empty;


    [GraphQLDescription("Provider value to set on the resolve marketplace external refund reconciliation request.")]
    [GraphQLName("provider")]
    public string Provider { get; set; } = string.Empty;


    [GraphQLDescription("Identifiers for the related external refund record.")]
    [GraphQLName("externalRefundId")]
    public string ExternalRefundId { get; set; } = string.Empty;


    [GraphQLDescription("Lifecycle status used to filter or update the record.")]
    [GraphQLName("status")]
    public string Status { get; set; } = string.Empty;


    [GraphQLDescription("Explanation for the requested change or decision.")]
    [GraphQLName("reason")]
    public string Reason { get; set; } = string.Empty;


    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }
}
