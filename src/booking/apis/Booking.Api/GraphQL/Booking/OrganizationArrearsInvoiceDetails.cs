using HotChocolate;

namespace Booking.Api.GraphQL.Booking;

[GraphQLName("OrganizationArrearsInvoiceDetails")]
[GraphQLDescription("Detailed information about organization arrears invoice.")]
public class OrganizationArrearsInvoiceDetails
{
    [GraphQLDescription("Invoice number associated with the organization arrears invoice.")]
    [GraphQLName("invoiceNumber")]
    public string InvoiceNumber { get; set; } = string.Empty;


    [GraphQLDescription("URL for the invoice associated with the organization arrears invoice.")]
    [GraphQLName("invoiceUrl")]
    public string InvoiceUrl { get; set; } = string.Empty;


    [GraphQLDescription("Billing period start inclusive for the organization arrears invoice.")]
    [GraphQLName("billingPeriodStartInclusive")]
    public DateTimeOffset BillingPeriodStartInclusive { get; set; }


    [GraphQLDescription("Billing period end exclusive for the organization arrears invoice.")]
    [GraphQLName("billingPeriodEndExclusive")]
    public DateTimeOffset BillingPeriodEndExclusive { get; set; }


    [GraphQLDescription("Currency used for the organization arrears invoice amount.")]
    [GraphQLName("currency")]
    public CurrencyDetails Currency { get; set; } = new();


    [GraphQLDescription("Total monetary amount for the organization arrears invoice.")]
    [GraphQLName("totalAmount")]
    public decimal TotalAmount { get; set; }


    [GraphQLDescription("Total amount to display for the organization arrears invoice.")]
    [GraphQLName("totalAmountToDisplay")]
    public string TotalAmountToDisplay { get; set; } = string.Empty;


    [GraphQLDescription("Time when the organization arrears invoice was created.")]
    [GraphQLName("createdAt")]
    public DateTimeOffset CreatedAt { get; set; }
}
