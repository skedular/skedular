using HotChocolate;

namespace Api.Shared.Services.Models;

[GraphQLDescription("Values that describe payment in the Booking API.")]
public enum PaymentStatus
{
    [GraphQLDescription("Indicates that the item is not set.")]
    NotSet,

    [GraphQLDescription("Pending.")]
    Pending,

    [GraphQLDescription("Indicates that the item is rejected.")]
    Rejected,

    [GraphQLDescription("Confirmed.")]
    Confirmed,

    [GraphQLDescription("Indicates that the item is expired.")]
    Expired,

    [GraphQLDescription("Record never created.")]
    RecordNeverCreated,

    [GraphQLDescription("Indicates that the item is no payment required.")]
    NoPaymentRequired,
}

public static class PaymentStatusConstants
{
    public const string NotSet = "NOTSET";
    public const string Pending = "PENDING";
    public const string Rejected = "REJECTED";
    public const string Confirmed = "CONFIRMED";
    public const string Expired = "EXPIRED";
    public const string RecordNeverCreated = "RECORD_NEVER_CREATED";
    public const string NoPaymentRequired = "NO_PAYMENT_REQUIRED";
}

public static class PaymentStatusExtensions
{
    extension(string src)
    {
        public PaymentStatus ToPaymentStatus() =>
            src switch
            {
                PaymentStatusConstants.NotSet => PaymentStatus.NotSet,
                PaymentStatusConstants.Pending => PaymentStatus.Pending,
                PaymentStatusConstants.Rejected => PaymentStatus.Rejected,
                PaymentStatusConstants.Confirmed => PaymentStatus.Confirmed,
                PaymentStatusConstants.Expired => PaymentStatus.Expired,
                PaymentStatusConstants.RecordNeverCreated => PaymentStatus.RecordNeverCreated,
                PaymentStatusConstants.NoPaymentRequired => PaymentStatus.NoPaymentRequired,
                _ => throw new ArgumentOutOfRangeException(nameof(src), src,
                    $"Unexpected value for {nameof(src)}: {src}. Update enum mapping or caller input."),
            };

        public string ToPaymentStatusName() =>
            src switch
            {
                PaymentStatusConstants.NotSet => "Not set",
                PaymentStatusConstants.Pending => "Pending Payment",
                PaymentStatusConstants.Rejected => "Payment Rejected",
                PaymentStatusConstants.Confirmed => "Payment Confirmed",
                PaymentStatusConstants.Expired => "Payment Expired",
                PaymentStatusConstants.RecordNeverCreated => "Required Payment Record Never Created",
                PaymentStatusConstants.NoPaymentRequired => "No Payment Required",
                _ => throw new ArgumentOutOfRangeException(nameof(src), src,
                    $"Unexpected value for {nameof(src)}: {src}. Update enum mapping or caller input."),
            };
    }

    extension(PaymentStatus src)
    {
        public string ToPaymentStatus() =>
            src switch
            {
                PaymentStatus.NotSet => PaymentStatusConstants.NotSet,
                PaymentStatus.Pending => PaymentStatusConstants.Pending,
                PaymentStatus.Rejected => PaymentStatusConstants.Rejected,
                PaymentStatus.Confirmed => PaymentStatusConstants.Confirmed,
                PaymentStatus.Expired => PaymentStatusConstants.Expired,
                PaymentStatus.RecordNeverCreated => PaymentStatusConstants.RecordNeverCreated,
                PaymentStatus.NoPaymentRequired => PaymentStatusConstants.NoPaymentRequired,
                _ => throw new ArgumentOutOfRangeException(nameof(src), src,
                    $"Unexpected value for {nameof(src)}: {src}. Update enum mapping or caller input."),
            };

        public string ToPaymentStatusName() =>
            src switch
            {
                PaymentStatus.NotSet => "Not set",
                PaymentStatus.Pending => "Pending Payment",
                PaymentStatus.Rejected => "Payment Rejected",
                PaymentStatus.Confirmed => "Payment Confirmed",
                PaymentStatus.Expired => "Payment Expired",
                PaymentStatus.RecordNeverCreated => "Required Payment Record Never Created",
                PaymentStatus.NoPaymentRequired => "No Payment Required",
                _ => throw new ArgumentOutOfRangeException(nameof(src), src,
                    $"Unexpected value for {nameof(src)}: {src}. Update enum mapping or caller input."),
            };

        public string ToMarketplaceBookingPaymentStatusName() =>
            src switch
            {
                PaymentStatus.NotSet => "Not set",
                PaymentStatus.Pending => "Pending",
                PaymentStatus.Rejected => "Rejected",
                PaymentStatus.Confirmed => "Confirmed",
                PaymentStatus.Expired => "Expired",
                PaymentStatus.RecordNeverCreated => "Record never created",
                PaymentStatus.NoPaymentRequired => "No payment required",
                _ => throw new ArgumentOutOfRangeException(nameof(src), src,
                    $"Unexpected value for {nameof(src)}: {src}. Update enum mapping or caller input."),
            };
    }
}
