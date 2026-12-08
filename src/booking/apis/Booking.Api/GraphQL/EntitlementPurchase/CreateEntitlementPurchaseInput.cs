using Api.Shared.Services.Models;
using HotChocolate;

namespace Booking.Api.GraphQL.EntitlementPurchase;

[GraphQLDescription("Input values for create entitlement purchase operations.")]
public sealed class CreateEntitlementPurchaseInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Identifiers for the related organization record.")]
    [GraphQLName("organizationId")]
    public string OrganizationId { get; set; } = string.Empty;


    [GraphQLDescription("Identifiers for the related product version record.")]
    [GraphQLName("productVersionId")]
    public string ProductVersionId { get; set; } = string.Empty;


    [GraphQLDescription("Identifiers for the related pricing record.")]
    [GraphQLName("pricingId")]
    public string PricingId { get; set; } = string.Empty;


    [GraphQLDescription("Payment method selected for the purchase.")]
    [GraphQLName("paymentMethod")]
    public PaymentMethod PaymentMethod { get; set; }


    [GraphQLDescription("Whether the subscription renews automatically.")]
    [GraphQLName("autoRenew")]
    public bool AutoRenew { get; set; }


    [GraphQLDescription("Service start at value to set on the create entitlement purchase request.")]
    [GraphQLName("serviceStartAt")]
    public DateTimeOffset ServiceStartAt { get; set; }


    [GraphQLDescription("Checkout return url value to set on the create entitlement purchase request.")]
    [GraphQLName("checkoutReturnUrl")]
    public string? CheckoutReturnUrl { get; set; }


    [GraphQLDescription("Email addresses that should receive invoices.")]
    [GraphQLName("invoiceEmailList")]
    public IEnumerable<string> InvoiceEmailList { get; set; } = [];
}
