using HotChocolate;

namespace Booking.Shared.Models;

[GraphQLDescription("Values that describe marketplace refund in the Booking API.")]
public enum MarketplaceRefundKind
{
    [GraphQLDescription("Cancellation.")]
    Cancellation, [GraphQLDescription("Modification.")]
    Modification, [GraphQLDescription("Partial.")]
    Partial, [GraphQLDescription("Entitlement expiry.")]
    EntitlementExpiry,
}

public static class MarketplaceRefundKindConstants
{
    public const string Cancellation = "Cancellation";
    public const string Modification = "Modification";
    public const string Partial = "Partial";
    public const string EntitlementExpiry = "EntitlementExpiry";
}

public static class MarketplaceRefundKindExtensions
{
    public static MarketplaceRefundKind ToMarketplaceRefundKind(this string? value) =>
        value switch
        {
            MarketplaceRefundKindConstants.Modification => MarketplaceRefundKind.Modification,
            MarketplaceRefundKindConstants.Partial => MarketplaceRefundKind.Partial,
            MarketplaceRefundKindConstants.EntitlementExpiry => MarketplaceRefundKind.EntitlementExpiry,
            _ => MarketplaceRefundKind.Cancellation,
        };
}
