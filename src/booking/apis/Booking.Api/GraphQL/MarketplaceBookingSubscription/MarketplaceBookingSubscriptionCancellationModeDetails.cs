using Api.Shared.Services.Models;
using HotChocolate;

namespace Booking.Api.GraphQL.MarketplaceBookingSubscription;

[GraphQLName("MarketplaceBookingSubscriptionCancellationModeDetails")]
[GraphQLDescription("Marketplace booking subscription cancellation mode value and display label.")]
public class MarketplaceBookingSubscriptionCancellationModeDetails
{
    [GraphQLDescription("Classification used to distinguish this marketplace booking subscription cancellation mode.")]
    [GraphQLName("type")]
    public MarketplaceBookingSubscriptionCancellationMode Type { get; set; }


    [GraphQLDescription("Display name shown for the marketplace booking subscription cancellation mode.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;
}
