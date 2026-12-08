using Api.Shared.Services.Models;
using HotChocolate;

namespace Booking.Api.GraphQL.MarketplaceBookingSubscription;

[GraphQLName("AddMarketplaceBookingSubscriptionInput")]
[GraphQLDescription("Input values for add marketplace booking subscription operations.")]
public class AddMarketplaceBookingSubscriptionInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Stable identifier for this operation.")]
    [GraphQLName("id")]
    public string? Id { get; set; }


    [GraphQLDescription("Identifiers for the related customer record.")]
    [GraphQLName("customerIds")]
    public IEnumerable<string> CustomerIds { get; set; } = [];


    [GraphQLDescription("Identifiers for the related organization record.")]
    [GraphQLName("organizationIds")]
    public IEnumerable<string>? OrganizationIds { get; set; }


    [GraphQLDescription("Organization custom domains used to scope the request.")]
    [GraphQLName("organizationCustomDomains")]
    public IEnumerable<string>? OrganizationCustomDomains { get; set; }


    [GraphQLDescription("Identifiers for the related team record.")]
    [GraphQLName("teamIds")]
    public IEnumerable<string>? TeamIds { get; set; } = [];


    [GraphQLDescription("Identifiers for the related requested resource record.")]
    [GraphQLName("requestedResourceIds")]
    public IEnumerable<string>? RequestedResourceIds { get; set; } = [];


    [GraphQLDescription("Time boundary for started at.")]
    [GraphQLName("startedAt")]
    public DateTimeOffset StartedAt { get; set; }


    [GraphQLDescription("Time boundary for from.")]
    [GraphQLName("from")]
    public TimeOnly From { get; set; }


    [GraphQLDescription("Time boundary for until.")]
    [GraphQLName("until")]
    public TimeOnly Until { get; set; }


    [GraphQLDescription("Whether the subscription renews automatically.")]
    [GraphQLName("autoRenew")]
    public bool AutoRenew { get; set; }


    [GraphQLDescription("Whether to end the subscription at the current billing period boundary.")]
    [GraphQLName("cancelAtPeriodEnd")]
    public bool CancelAtPeriodEnd { get; set; }


    [GraphQLDescription("Payment method selected for the purchase.")]
    [GraphQLName("paymentMethod")]
    public PaymentMethod PaymentMethod { get; set; }


    [GraphQLDescription("Email addresses that should receive invoices.")]
    [GraphQLName("invoiceEmailList")]
    public IEnumerable<string>? InvoiceEmailList { get; set; } = [];


    [GraphQLDescription("Number of items or credits requested.")]
    [GraphQLName("quantity")]
    public int Quantity { get; set; }


    [GraphQLDescription("Identifiers for the related product version record.")]
    [GraphQLName("productVersionId")]
    public string ProductVersionId { get; set; } = string.Empty;


    [GraphQLDescription("Identifiers for the related pricing record.")]
    [GraphQLName("pricingId")]
    public string PricingId { get; set; } = string.Empty;


    [GraphQLDescription("Weekly selected days value to set on the add marketplace booking subscription request.")]
    [GraphQLName("weeklySelectedDays")]
    public IEnumerable<DayOfWeek>? WeeklySelectedDays { get; set; }


    [GraphQLDescription("Checkout return url value to set on the add marketplace booking subscription request.")]
    [GraphQLName("checkoutReturnUrl")]
    public string? CheckoutReturnUrl { get; set; }
}
