using Api.Shared.Services.Models;
using Booking.Api.GraphQL.Payment;
using Enterprise.Shared;
using Enterprise.Shared.GraphQL.Types;
using HotChocolate;
using HotChocolate.Types;

namespace Booking.Api.GraphQL.Booking;

[GraphQLName("MarketplaceBookingDetails")]
[GraphQLDescription("Detailed information about marketplace booking.")]
public class MarketplaceBookingDetails : Node
{
    [GraphQLDescription("Quantity associated with the marketplace booking.")]
    [GraphQLName("quantity")]
    public int Quantity { get; set; }

    [GraphQLName("productVersionId")]
    public string ProductVersionId { get; set; } = string.Empty;


    [GraphQLDescription("Identifiers for the related entitlement record.")]
    [GraphQLName("entitlementId")]
    public string? EntitlementId { get; set; }


    [GraphQLDescription("Identifiers for the related consuming credit ledger entry record.")]
    [GraphQLName("consumingCreditLedgerEntryId")]
    public string? ConsumingCreditLedgerEntryId { get; set; }


    [GraphQLDescription("Product pricing for the marketplace booking.")]
    [GraphQLName("productPricing")]
    public ProductPricing ProductPricing { get; set; } = ProductPricing.Empty(string.Empty);

    [GraphQLName("paidByCustomerId")]
    public string? PaidByCustomerId { get; set; }

    [GraphQLName("paidByOrganizationId")]
    public string? PaidByOrganizationId { get; set; }

    [GraphQLName("paidByOrganizationUniqueCustomDomain")]
    public string? PaidByOrganizationUniqueCustomDomain { get; set; }


    [GraphQLDescription("Payment method used for the marketplace booking.")]
    [GraphQLName("paymentMethod")]
    public PaymentMethodTypeDetails PaymentMethod { get; set; } = new();


    [GraphQLDescription("Total amount exclude tax for the marketplace booking.")]
    [GraphQLName("totalAmountExcludeTax")]
    public decimal? TotalAmountExcludeTax { get; set; }


    [GraphQLDescription("Total amount exclude tax to display for the marketplace booking.")]
    [GraphQLName("totalAmountExcludeTaxToDisplay")]
    public string TotalAmountExcludeTaxToDisplay { get; set; } = string.Empty;


    [GraphQLDescription("Tax amount for the marketplace booking.")]
    [GraphQLName("taxAmount")]
    public decimal? TaxAmount { get; set; }


    [GraphQLDescription("Tax amount to display for the marketplace booking.")]
    [GraphQLName("taxAmountToDisplay")]
    public string TaxAmountToDisplay { get; set; } = string.Empty;


    [GraphQLDescription("Tax rate percentage for the marketplace booking.")]
    [GraphQLName("taxRatePercentage")]
    public decimal? TaxRatePercentage { get; set; }


    [GraphQLDescription("Tax rate percentage to display for the marketplace booking.")]
    [GraphQLName("taxRatePercentageToDisplay")]
    public string TaxRatePercentageToDisplay { get; set; } = string.Empty;


    [GraphQLDescription("Total monetary amount for the marketplace booking.")]
    [GraphQLName("totalAmount")]
    public decimal? TotalAmount { get; set; }


    [GraphQLDescription("Host commission rate percentage for the marketplace booking.")]
    [GraphQLName("hostCommissionRatePercentage")]
    public decimal? HostCommissionRatePercentage { get; set; }


    [GraphQLDescription("Host commission amount for the marketplace booking.")]
    [GraphQLName("hostCommissionAmount")]
    public decimal? HostCommissionAmount { get; set; }


    [GraphQLDescription("Host payout amount for the marketplace booking.")]
    [GraphQLName("hostPayoutAmount")]
    public decimal? HostPayoutAmount { get; set; }

    // This is the amount due to the host before Stripe processing fees. Keep
    // hostPayoutAmount for compatibility while clients move to the precise name.
    [GraphQLDescription("Host gross proceeds amount for the marketplace booking.")]
    [GraphQLName("hostGrossProceedsAmount")]
    public decimal? HostGrossProceedsAmount { get; set; }


    [GraphQLDescription("Total amount to display for the marketplace booking.")]
    [GraphQLName("totalAmountToDisplay")]
    public string TotalAmountToDisplay { get; set; } = string.Empty;


    [GraphQLDescription("Currency used for the marketplace booking amount.")]
    [GraphQLName("currency")]
    public CurrencyDetails? Currency { get; set; }


    [GraphQLDescription("Currency displayed for the marketplace booking price.")]
    [GraphQLName("currencyToDisplay")]
    public string CurrencyToDisplay { get; set; } = string.Empty;


    [GraphQLDescription("URL for the invoice associated with the marketplace booking.")]
    [GraphQLName("invoiceUrl")]
    public string? InvoiceUrl { get; set; }


    [GraphQLDescription("Invoice number associated with the marketplace booking.")]
    [GraphQLName("invoiceNumber")]
    public string? InvoiceNumber { get; set; }


    [GraphQLDescription("Invoice email list for the marketplace booking.")]
    [GraphQLName("invoiceEmailList")]
    public IEnumerable<string> InvoiceEmailList { get; set; } = [];


    [GraphQLDescription("Billing mode for the marketplace booking.")]
    [GraphQLName("billingMode")]
    public ProductPricingBillingMode BillingMode { get; set; }


    [GraphQLDescription("Is payment required for the marketplace booking.")]
    [GraphQLName("isPaymentRequired")]
    public bool IsPaymentRequired { get; set; }


    [GraphQLDescription("Booking checkout session for the marketplace booking.")]
    [GraphQLName("bookingCheckoutSession")]
    public BookingCheckoutSessionDetails? BookingCheckoutSession { get; set; }


    [GraphQLDescription("Payment expiry for the marketplace booking.")]
    [GraphQLName("paymentExpiry")]
    public DateTimeOffset PaymentExpiry { get; set; }


    [GraphQLDescription("Payment state of the marketplace booking.")]
    [GraphQLName("paymentStatus")]
    public PaymentStatusDetails PaymentStatus { get; set; } = new();
}

[ObjectType<MarketplaceBookingDetails>]
public static partial class MarketplaceBookingDetailsType
{
    static partial void Configure(IObjectTypeDescriptor<MarketplaceBookingDetails> descriptor)
    {
        descriptor.Ignore(item => item.PaidByCustomerId);
        descriptor.Ignore(item => item.PaidByOrganizationId);
        descriptor.Ignore(item => item.PaidByOrganizationUniqueCustomDomain);
        descriptor.Ignore(item => item.ProductVersionId);
    }

    [GraphQLDescription("Returns entitlement purchase id for this MarketplaceBooking.")]
    public static Task<string?> GetEntitlementPurchaseId(
        [Parent]
        MarketplaceBookingDetails item,
        [Service]
        EntitlementPurchaseReferenceDataLoader dataLoader,
        CancellationToken cancellationToken) =>
        string.IsNullOrWhiteSpace(item.EntitlementId)
            ? Task.FromResult<string?>(null)
            : dataLoader.LoadAsync(item.EntitlementId, cancellationToken);

    [GraphQLDescription("Returns paid by customer for this MarketplaceBooking.")]
    public static CustomerDetails? GetPaidByCustomer([Parent] MarketplaceBookingDetails item) => string.IsNullOrWhiteSpace(item.PaidByCustomerId)
        ? null
        : new CustomerDetails(item.PaidByCustomerId);

    [GraphQLDescription("Returns paid by organization for this MarketplaceBooking.")]
    public static OrganizationDetails? GetPaidByOrganization([Parent] MarketplaceBookingDetails item) =>
        string.IsNullOrWhiteSpace(item.PaidByOrganizationId)
            ? null
            : new OrganizationDetails(item.PaidByOrganizationId, item.PaidByOrganizationUniqueCustomDomain.ToSafeString());

    [GraphQLDescription("Returns product version for this MarketplaceBooking.")]
    public static ProductVersionDetails GetProductVersion([Parent] MarketplaceBookingDetails item) => new(item.ProductVersionId);

    [GraphQLDescription("Returns refund for this MarketplaceBooking.")]
    public static Task<MarketplaceRefundDetails?> GetRefund(
        [Parent]
        MarketplaceBookingDetails item,
        [Service]
        MarketplaceBookingRefundDataLoader dataLoader,
        CancellationToken cancellationToken) =>
        dataLoader.LoadAsync(item.Id, cancellationToken);

    [GraphQLDescription("Returns failure for this MarketplaceBooking.")]
    public static Task<MarketplaceBookingFailureDetails?> GetFailure(
        [Parent]
        MarketplaceBookingDetails item,
        [Service]
        MarketplaceBookingFailureDataLoader dataLoader,
        CancellationToken cancellationToken) =>
        dataLoader.LoadAsync(item.Id, cancellationToken);
}
