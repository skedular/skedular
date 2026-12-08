using Booking.Shared.Models;
using Booking.Shared.Models.Entitlements;
using HotChocolate;

namespace Booking.Api.GraphQL.Entitlement;

[GraphQLName("EntitlementDetails")]
[GraphQLDescription("Detailed information about entitlement.")]
public sealed class EntitlementDetails
{
    [GraphQLDescription("Stable identifier for this operation.")]
    public string Id { get; set; } = string.Empty;

    [GraphQLDescription("Identifiers for the related customer record.")]
    public string CustomerId { get; set; } = string.Empty;

    [GraphQLDescription("Identifiers for the related organization record.")]
    public string OrganizationId { get; set; } = string.Empty;

    [GraphQLDescription("Organization custom domain for the entitlement.")]
    public string OrganizationCustomDomain { get; set; } = string.Empty;

    [GraphQLDescription("Purchase reference for the entitlement.")]
    public string PurchaseReference { get; set; } = string.Empty;

    [GraphQLDescription("Identifiers for the related pricing record.")]
    public string PricingId { get; set; } = string.Empty;

    [GraphQLDescription("Identifiers for the related product record.")]
    public string ProductId { get; set; } = string.Empty;

    [GraphQLDescription("Granted quantity for the entitlement.")]
    public int GrantedQuantity { get; set; }

    [GraphQLDescription("Available quantity for the entitlement.")]
    public int AvailableQuantity { get; set; }

    [GraphQLDescription("Remaining weekly redemptions for the entitlement.")]
    public int? RemainingWeeklyRedemptions { get; set; }

    [GraphQLDescription("Activates at for the entitlement.")]
    public DateTimeOffset ActivatesAt { get; set; }

    [GraphQLDescription("Expires at for the entitlement.")]
    public DateTimeOffset ExpiresAt { get; set; }

    [GraphQLDescription("Current lifecycle status of the entitlement.")]
    public EntitlementStatus Status { get; set; }

    [GraphQLDescription("Currency used for the entitlement amount.")]
    public string Currency { get; set; } = string.Empty;

    [GraphQLDescription("Restrictions for the entitlement.")]
    public EntitlementRestrictionsDetails? Restrictions { get; set; }

    [GraphQLDescription("Payment action for the entitlement.")]
    public string? PaymentAction { get; set; }

    [GraphQLDescription("Refund for the entitlement.")]
    public EntitlementRefundDetails? Refund { get; set; }

    [GraphQLDescription("Ledger for the entitlement.")]
    public IReadOnlyList<CreditLedgerEntryDetails> Ledger { get; set; } = [];

    [GraphQLDescription("Identifiers for the related linked booking record.")]
    public IReadOnlyList<string> LinkedBookingIds { get; set; } = [];
}

[GraphQLName("EntitlementRestrictionsDetails")]
[GraphQLDescription("Detailed information about entitlement restrictions.")]
public sealed class EntitlementRestrictionsDetails
{
    [GraphQLDescription("Identifiers for the related product record.")]
    public string ProductId { get; set; } = string.Empty;

    [GraphQLDescription("Identifiers for the related product version record.")]
    public string ProductVersionId { get; set; } = string.Empty;

    [GraphQLDescription("Available days for the entitlement restrictions.")]
    public IReadOnlyList<DayOfWeek> AvailableDays { get; set; } = [];

    [GraphQLDescription("Min duration minutes for the entitlement restrictions.")]
    public int? MinDurationMinutes { get; set; }

    [GraphQLDescription("Max duration minutes for the entitlement restrictions.")]
    public int? MaxDurationMinutes { get; set; }

    [GraphQLDescription("Number of resources to book for the entitlement restrictions.")]
    public int NumberOfResourcesToBook { get; set; }
}

[GraphQLName("EntitlementRefundDetails")]
[GraphQLDescription("Detailed information about entitlement refund.")]
public sealed class EntitlementRefundDetails
{
    [GraphQLDescription("Stable identifier for this operation.")]
    public string Id { get; set; } = string.Empty;

    [GraphQLDescription("Monetary amount associated with the entitlement refund.")]
    public decimal Amount { get; set; }

    [GraphQLDescription("Unused credit quantity for the entitlement refund.")]
    public int UnusedCreditQuantity { get; set; }

    [GraphQLDescription("Current lifecycle status of the entitlement refund.")]
    public MarketplaceRefundStatus Status { get; set; }

    [GraphQLDescription("Payment refund status for the entitlement refund.")]
    public string? PaymentRefundStatus { get; set; }
}

[GraphQLName("CreditLedgerEntryDetails")]
[GraphQLDescription("Detailed information about credit ledger entry.")]
public sealed class CreditLedgerEntryDetails
{
    [GraphQLDescription("Stable identifier for this operation.")]
    public string Id { get; set; } = string.Empty;

    [GraphQLDescription("Identifiers for the related booking record.")]
    public string? BookingId { get; set; }

    [GraphQLDescription("Quantity associated with the credit ledger entry.")]
    public int Quantity { get; set; }

    [GraphQLDescription("Transaction type for the credit ledger entry.")]
    public CreditLedgerTransactionType TransactionType { get; set; }

    [GraphQLDescription("Reference key for the credit ledger entry.")]
    public string ReferenceKey { get; set; } = string.Empty;

    [GraphQLDescription("Time when the credit ledger entry was created.")]
    public DateTimeOffset CreatedAt { get; set; }
}
