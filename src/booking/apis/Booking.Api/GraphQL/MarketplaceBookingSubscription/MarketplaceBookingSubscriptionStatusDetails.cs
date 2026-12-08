using Api.Shared.Services.Models;
using HotChocolate;

namespace Booking.Api.GraphQL.MarketplaceBookingSubscription;

[GraphQLName("MarketplaceBookingSubscriptionStatusDetails")]
[GraphQLDescription("Marketplace booking subscription status value and display label.")]
public class MarketplaceBookingSubscriptionStatusDetails
{
    [GraphQLDescription("Classification used to distinguish this marketplace booking subscription status.")]
    [GraphQLName("type")]
    public MarketplaceBookingSubscriptionStatus Type { get; set; }


    [GraphQLDescription("Display name shown for the marketplace booking subscription status.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;
}
