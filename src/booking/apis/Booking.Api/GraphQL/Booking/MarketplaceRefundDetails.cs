using Booking.Shared.Models;
using HotChocolate;

namespace Booking.Api.GraphQL.Booking;

[GraphQLName("MarketplaceRefundStatusDetails")]
[GraphQLDescription("Marketplace refund status value and display label.")]
public class MarketplaceRefundStatusDetails
{
    [GraphQLDescription("Classification used to distinguish this marketplace refund status.")]
    [GraphQLName("type")]
    public MarketplaceRefundStatus Type { get; set; }


    [GraphQLDescription("Display name shown for the marketplace refund status.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;
}

[GraphQLName("MarketplaceRefundDetails")]
[GraphQLDescription("Detailed information about marketplace refund.")]
public class MarketplaceRefundDetails
{
    [GraphQLDescription("Stable identifier for this operation.")]
    [GraphQLName("id")]
    public string Id { get; set; } = string.Empty;


    [GraphQLDescription("Local entity type for the marketplace refund.")]
    [GraphQLName("localEntityType")]
    public string LocalEntityType { get; set; } = string.Empty;


    [GraphQLDescription("Purchase name for the marketplace refund.")]
    [GraphQLName("purchaseName")]
    public string? PurchaseName { get; set; }


    [GraphQLDescription("Identifiers for the related local entity record.")]
    [GraphQLName("localEntityId")]
    public string LocalEntityId { get; set; } = string.Empty;


    [GraphQLDescription("Current lifecycle status of the marketplace refund.")]
    [GraphQLName("status")]
    public MarketplaceRefundStatusDetails Status { get; set; } = new();


    [GraphQLDescription("Requested at for the marketplace refund.")]
    [GraphQLName("requestedAt")]
    public DateTimeOffset RequestedAt { get; set; }


    [GraphQLDescription("Reference time for the marketplace refund.")]
    [GraphQLName("referenceTime")]
    public DateTimeOffset ReferenceTime { get; set; }


    [GraphQLDescription("Refund percentage for the marketplace refund.")]
    [GraphQLName("refundPercentage")]
    public int RefundPercentage { get; set; }


    [GraphQLDescription("Applied rule minutes before for the marketplace refund.")]
    [GraphQLName("appliedRuleMinutesBefore")]
    public int? AppliedRuleMinutesBefore { get; set; }


    [GraphQLDescription("Base amount for the marketplace refund.")]
    [GraphQLName("baseAmount")]
    public decimal? BaseAmount { get; set; }


    [GraphQLDescription("Refund amount for the marketplace refund.")]
    [GraphQLName("refundAmount")]
    public decimal? RefundAmount { get; set; }


    [GraphQLDescription("Currency used for the marketplace refund amount.")]
    [GraphQLName("currency")]
    public CurrencyDetails? Currency { get; set; }


    [GraphQLDescription("Currency displayed for the marketplace refund price.")]
    [GraphQLName("currencyToDisplay")]
    public string CurrencyToDisplay { get; set; } = string.Empty;


    [GraphQLDescription("Reason recorded for the marketplace refund decision.")]
    [GraphQLName("reason")]
    public string? Reason { get; set; }


    [GraphQLDescription("Accounting provider for the marketplace refund.")]
    [GraphQLName("accountingProvider")]
    public string? AccountingProvider { get; set; }


    [GraphQLDescription("Identifiers for the related external refund record.")]
    [GraphQLName("externalRefundId")]
    public string? ExternalRefundId { get; set; }


    [GraphQLDescription("External refund number for the marketplace refund.")]
    [GraphQLName("externalRefundNumber")]
    public string? ExternalRefundNumber { get; set; }


    [GraphQLDescription("Last processed at for the marketplace refund.")]
    [GraphQLName("lastProcessedAt")]
    public DateTimeOffset? LastProcessedAt { get; set; }


    [GraphQLDescription("Last error for the marketplace refund.")]
    [GraphQLName("lastError")]
    public string? LastError { get; set; }


    [GraphQLDescription("Payment provider for the marketplace refund.")]
    [GraphQLName("paymentProvider")]
    public string? PaymentProvider { get; set; }


    [GraphQLDescription("Identifiers for the related external payment refund record.")]
    [GraphQLName("externalPaymentRefundId")]
    public string? ExternalPaymentRefundId { get; set; }


    [GraphQLDescription("Payment refund status for the marketplace refund.")]
    [GraphQLName("paymentRefundStatus")]
    public string? PaymentRefundStatus { get; set; }


    [GraphQLDescription("Payment refund last processed at for the marketplace refund.")]
    [GraphQLName("paymentRefundLastProcessedAt")]
    public DateTimeOffset? PaymentRefundLastProcessedAt { get; set; }


    [GraphQLDescription("Payment refund last error for the marketplace refund.")]
    [GraphQLName("paymentRefundLastError")]
    public string? PaymentRefundLastError { get; set; }


    [GraphQLDescription("Can process in xero for the marketplace refund.")]
    [GraphQLName("canProcessInXero")]
    public bool CanProcessInXero { get; set; }


    [GraphQLDescription("Events for the marketplace refund.")]
    [GraphQLName("events")]
    public IEnumerable<MarketplaceRefundEventDetails> Events { get; set; } = [];


    [GraphQLDescription("Identifiers for the related requested by customer record.")]
    [GraphQLName("requestedByCustomerId")]
    public string? RequestedByCustomerId { get; set; }


    [GraphQLDescription("Requested by customer name for the marketplace refund.")]
    [GraphQLName("requestedByCustomerName")]
    public string? RequestedByCustomerName { get; set; }


    [GraphQLDescription("Xero processing blocked reason for the marketplace refund.")]
    [GraphQLName("xeroProcessingBlockedReason")]
    public string? XeroProcessingBlockedReason { get; set; }


    [GraphQLDescription("Refund kind for the marketplace refund.")]
    public string RefundKind { get; set; } = string.Empty;

    [GraphQLDescription("Idempotency key for the marketplace refund.")]
    public string IdempotencyKey { get; set; } = string.Empty;

    [GraphQLDescription("Policy snapshot json for the marketplace refund.")]
    public string? PolicySnapshotJson { get; set; }

    [GraphQLDescription("Calculation result json for the marketplace refund.")]
    public string? CalculationResultJson { get; set; }

    [GraphQLDescription("Identifiers for the related timezone record.")]
    public string? TimezoneId { get; set; }

    [GraphQLDescription("Retry count for the marketplace refund.")]
    public int RetryCount { get; set; }

    [GraphQLDescription("Approved at for the marketplace refund.")]
    public DateTimeOffset? ApprovedAt { get; set; }

    [GraphQLDescription("Identifiers for the related approved by customer record.")]
    public string? ApprovedByCustomerId { get; set; }

    [GraphQLDescription("Rejected at for the marketplace refund.")]
    public DateTimeOffset? RejectedAt { get; set; }

    [GraphQLDescription("Identifiers for the related rejected by customer record.")]
    public string? RejectedByCustomerId { get; set; }

    [GraphQLDescription("Rejection reason for the marketplace refund.")]
    public string? RejectionReason { get; set; }

    [GraphQLDescription("Cancelled at for the marketplace refund.")]
    public DateTimeOffset? CancelledAt { get; set; }

    [GraphQLDescription("Cancellation reason for the marketplace refund.")]
    public string? CancellationReason { get; set; }

    [GraphQLDescription("Bank transfer reference for the marketplace refund.")]
    public string? BankTransferReference { get; set; }

    [GraphQLDescription("Bank transfer sent at for the marketplace refund.")]
    public DateTimeOffset? BankTransferSentAt { get; set; }

    [GraphQLDescription("Reconciled at for the marketplace refund.")]
    public DateTimeOffset? ReconciledAt { get; set; }

    [GraphQLDescription("Reconciliation status for the marketplace refund.")]
    public string? ReconciliationStatus { get; set; }

    [GraphQLDescription("Payment allocations for the marketplace refund.")]
    public IReadOnlyList<MarketplaceRefundPaymentAllocationDetails> PaymentAllocations { get; set; } = [];
}

[GraphQLName("MarketplaceRefundPaymentAllocationDetails")]
[GraphQLDescription("Detailed information about marketplace refund payment allocation.")]
public class MarketplaceRefundPaymentAllocationDetails
{
    [GraphQLDescription("Source payment provider for the marketplace refund payment allocation.")]
    public string SourcePaymentProvider { get; set; } = string.Empty;

    [GraphQLDescription("Source payment reference for the marketplace refund payment allocation.")]
    public string SourcePaymentReference { get; set; } = string.Empty;

    [GraphQLDescription("Source payment amount for the marketplace refund payment allocation.")]
    public decimal SourcePaymentAmount { get; set; }

    [GraphQLDescription("Allocated refund amount for the marketplace refund payment allocation.")]
    public decimal AllocatedRefundAmount { get; set; }

    [GraphQLDescription("Currency used for the marketplace refund payment allocation amount.")]
    public string Currency { get; set; } = string.Empty;
}
