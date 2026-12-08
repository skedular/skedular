using Api.Shared.Services.Models;
using HotChocolate;

namespace Booking.Api.GraphQL.MarketplaceBookingSubscription;

[GraphQLName("DeleteMarketplaceBookingSubscriptionInput")]
[GraphQLDescription("Input values for delete marketplace booking subscription operations.")]
public class DeleteMarketplaceBookingSubscriptionInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Stable identifier for this operation.")]
    [GraphQLName("id")]
    public required string Id { get; set; }


    [GraphQLDescription("Cancellation mode value to set on the delete marketplace booking subscription request.")]
    [GraphQLName("cancellationMode")]
    public MarketplaceBookingSubscriptionCancellationMode CancellationMode { get; set; } =
        MarketplaceBookingSubscriptionCancellationMode.Immediate;


    [GraphQLDescription("Cancellation override reason value to set on the delete marketplace booking subscription request.")]
    [GraphQLName("cancellationOverrideReason")]
    public string? CancellationOverrideReason { get; set; }
}
