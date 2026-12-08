using HotChocolate;

namespace Api.Shared.Services.Models;

[GraphQLDescription("Values that describe marketplace booking subscription in the Booking API.")]
public enum MarketplaceBookingSubscriptionCancellationMode
{
    [GraphQLDescription("Cancels the subscription immediate.")]
    Immediate,

    [GraphQLDescription("Cancels the subscription at period end.")]
    AtPeriodEnd,
}

public static class MarketplaceBookingSubscriptionCancellationModeExtensions
{
    extension(MarketplaceBookingSubscriptionCancellationMode src)
    {
        public string ToMarketplaceBookingSubscriptionCancellationModeName() =>
            src switch
            {
                MarketplaceBookingSubscriptionCancellationMode.Immediate => "Immediate",
                MarketplaceBookingSubscriptionCancellationMode.AtPeriodEnd => "At Period End",
                _ => throw new ArgumentOutOfRangeException(nameof(src), src,
                    $"Unexpected value for {nameof(src)}: {src}. Update enum mapping or caller input."),
            };
    }
}
