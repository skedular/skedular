using Api.Shared.Services.Models;
using HotChocolate;

namespace Booking.Api.GraphQL.MarketplaceBookingSubscription;

[GraphQLName("MarketplaceBookingPaymentStatusDetails")]
[GraphQLDescription("Marketplace booking payment status value and display label.")]
public class MarketplaceBookingPaymentStatusDetails
{
    [GraphQLDescription("Classification used to distinguish this marketplace booking payment status.")]
    [GraphQLName("type")]
    public PaymentStatus Type { get; set; }


    [GraphQLDescription("Display name shown for the marketplace booking payment status.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;
}
