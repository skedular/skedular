using Api.Shared.Services.Models;
using HotChocolate;

namespace Booking.Api.GraphQL.Booking;

[GraphQLName("AddMarketplaceBookingInput")]
[GraphQLDescription("Input values for add marketplace booking operations.")]
public class AddMarketplaceBookingInput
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


    [GraphQLDescription("Time boundary for from.")]
    [GraphQLName("from")]
    public DateTimeOffset From { get; set; }


    [GraphQLDescription("Time boundary for until.")]
    [GraphQLName("until")]
    public DateTimeOffset Until { get; set; }


    [GraphQLDescription("Notes attached to the booking or record.")]
    [GraphQLName("notes")]
    public string? Notes { get; set; }


    [GraphQLDescription("Booking category for the requested booking.")]
    [GraphQLName("category")]
    public BookingCategory? Category { get; set; }


    [GraphQLDescription("Identifiers for the related resource record.")]
    [GraphQLName("resourceIds")]
    public IEnumerable<string>? ResourceIds { get; set; } = [];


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


    [GraphQLDescription("Identifiers for the related entitlement record.")]
    [GraphQLName("entitlementId")]
    public string? EntitlementId { get; set; }


    [GraphQLDescription("Checkout return url value to set on the add marketplace booking request.")]
    [GraphQLName("checkoutReturnUrl")]
    public string? CheckoutReturnUrl { get; set; }
}
