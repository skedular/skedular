using HotChocolate;

namespace Booking.Api.GraphQL.MarketplaceBookingSubscription;

[GraphQLName("CreateMarketplaceBookingSubscriptionAutomaticPaymentRecoveryInput")]
[GraphQLDescription("Creates a secure payment recovery link for a marketplace booking subscription.")]
public sealed class CreateAutomaticPaymentRecoveryInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    public string ClientMutationId { get; set; } = string.Empty;

    [GraphQLDescription("Identifier of the subscription whose payment needs recovery.")]
    public string SubscriptionId { get; set; } = string.Empty;

    [GraphQLDescription("URL to which the customer returns after completing payment.")]
    public string ReturnUrl { get; set; } = string.Empty;
}
