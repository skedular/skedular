using HotChocolate;

namespace Api.Shared.Services.Models;

[GraphQLDescription("Values that describe marketplace booking subscription in the Booking API.")]
public enum MarketplaceBookingSubscriptionStatus
{
    [GraphQLDescription("Indicates that the item is active.")]
    Active,

    [GraphQLDescription("Cancelled.")]
    Cancelled,

    [GraphQLDescription("Indicates that the item is expired.")]
    Expired,

    [GraphQLDescription("Renewal failed.")]
    RenewalFailed,

    [GraphQLDescription("Paused.")]
    Paused,
}

public static class MarketplaceBookingSubscriptionStatusConstants
{
    public const string Active = "ACTIVE";
    public const string Cancelled = "CANCELLED";
    public const string Expired = "EXPIRED";
    public const string RenewalFailed = "RENEWAL_FAILED";
    public const string Paused = "PAUSED";
}

public static class MarketplaceBookingSubscriptionStatusExtensions
{
    extension(string src)
    {
        public MarketplaceBookingSubscriptionStatus ToMarketplaceBookingSubscriptionStatus() =>
            src switch
            {
                MarketplaceBookingSubscriptionStatusConstants.Active => MarketplaceBookingSubscriptionStatus.Active,
                MarketplaceBookingSubscriptionStatusConstants.Cancelled => MarketplaceBookingSubscriptionStatus.Cancelled,
                MarketplaceBookingSubscriptionStatusConstants.Expired => MarketplaceBookingSubscriptionStatus.Expired,
                MarketplaceBookingSubscriptionStatusConstants.RenewalFailed => MarketplaceBookingSubscriptionStatus.RenewalFailed,
                MarketplaceBookingSubscriptionStatusConstants.Paused => MarketplaceBookingSubscriptionStatus.Paused,
                _ => throw new ArgumentOutOfRangeException(null,
                    "Unexpected value encountered. Update enum mapping or caller input to include this case."),
            };
    }

    extension(MarketplaceBookingSubscriptionStatus src)
    {
        public string ToMarketplaceBookingSubscriptionStatus() =>
            src switch
            {
                MarketplaceBookingSubscriptionStatus.Active => MarketplaceBookingSubscriptionStatusConstants.Active,
                MarketplaceBookingSubscriptionStatus.Cancelled => MarketplaceBookingSubscriptionStatusConstants.Cancelled,
                MarketplaceBookingSubscriptionStatus.Expired => MarketplaceBookingSubscriptionStatusConstants.Expired,
                MarketplaceBookingSubscriptionStatus.RenewalFailed => MarketplaceBookingSubscriptionStatusConstants.RenewalFailed,
                MarketplaceBookingSubscriptionStatus.Paused => MarketplaceBookingSubscriptionStatusConstants.Paused,
                _ => throw new ArgumentOutOfRangeException(null,
                    "Unexpected value encountered. Update enum mapping or caller input to include this case."),
            };

        public string ToMarketplaceBookingSubscriptionStatusName() =>
            src switch
            {
                MarketplaceBookingSubscriptionStatus.Active => "Active",
                MarketplaceBookingSubscriptionStatus.Cancelled => "Cancelled",
                MarketplaceBookingSubscriptionStatus.Expired => "Expired",
                MarketplaceBookingSubscriptionStatus.RenewalFailed => "Renewal failed",
                MarketplaceBookingSubscriptionStatus.Paused => "Paused",
                _ => throw new ArgumentOutOfRangeException(null,
                    "Unexpected value encountered. Update enum mapping or caller input to include this case."),
            };
    }
}
