using HotChocolate;

namespace Booking.Shared.Models.Entitlements;

[GraphQLDescription("Values that describe entitlement in the Booking API.")]
public enum EntitlementStatus
{
    [GraphQLDescription("Indicates that the item is pending.")]
    Pending = 0,

    [GraphQLDescription("Indicates that the item is active.")]
    Active = 1,

    [GraphQLDescription("Expired.")]
    Expired = 2,

    [GraphQLDescription("Cancelled.")]
    Cancelled = 3,
}

[GraphQLDescription("Values that describe credit ledger in the Booking API.")]
public enum CreditLedgerTransactionType
{
    [GraphQLDescription("Records a credit ledger transaction that is granted.")]
    Granted = 0,

    [GraphQLDescription("Records a credit ledger transaction that is consumed.")]
    Consumed = 1,

    [GraphQLDescription("Records a credit ledger transaction that is released.")]
    Released = 2,

    [GraphQLDescription("Forfeited.")]
    Forfeited = 3,

    [GraphQLDescription("Records a credit ledger transaction that is expired.")]
    Expired = 4,

    [GraphQLDescription("Adjusted.")]
    Adjusted = 5,
}

public static class CreditLedgerTransactionTypeExtensions
{
    public static string ToPersistedValue(this CreditLedgerTransactionType value) => value switch
    {
        CreditLedgerTransactionType.Granted => "GRANTED",
        CreditLedgerTransactionType.Consumed => "CONSUMED",
        CreditLedgerTransactionType.Released => "RELEASED",
        CreditLedgerTransactionType.Forfeited => "FORFEITED",
        CreditLedgerTransactionType.Expired => "EXPIRED",
        CreditLedgerTransactionType.Adjusted => "ADJUSTED",
        _ => throw new ArgumentOutOfRangeException(nameof(value), value, "Unsupported credit ledger transaction type."),
    };

    public static CreditLedgerTransactionType FromPersistedValue(string value) => value switch
    {
        "GRANTED" => CreditLedgerTransactionType.Granted,
        "CONSUMED" => CreditLedgerTransactionType.Consumed,
        "RELEASED" => CreditLedgerTransactionType.Released,
        "FORFEITED" => CreditLedgerTransactionType.Forfeited,
        "EXPIRED" => CreditLedgerTransactionType.Expired,
        "ADJUSTED" => CreditLedgerTransactionType.Adjusted,
        _ => throw new ArgumentOutOfRangeException(nameof(value), value, "Unsupported credit ledger transaction value."),
    };
}
