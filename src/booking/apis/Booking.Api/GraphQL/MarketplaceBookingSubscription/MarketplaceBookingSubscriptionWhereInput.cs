using Api.Shared.Services.Models;
using HotChocolate;

namespace Booking.Api.GraphQL.MarketplaceBookingSubscription;

[GraphQLName("MarketplaceBookingSubscriptionWhereInput")]
[GraphQLDescription("Input values for marketplace booking subscription where operations.")]
public class MarketplaceBookingSubscriptionWhereInput
{
    [GraphQLDescription("Started at gt value to set on the marketplace booking subscription where request.")]
    [GraphQLName("startedAtGt")]
    public DateTimeOffset? StartedAtGt { get; set; }


    [GraphQLDescription("Started at gte value to set on the marketplace booking subscription where request.")]
    [GraphQLName("startedAtGte")]
    public DateTimeOffset? StartedAtGte { get; set; }


    [GraphQLDescription("Started at lt value to set on the marketplace booking subscription where request.")]
    [GraphQLName("startedAtLt")]
    public DateTimeOffset? StartedAtLt { get; set; }


    [GraphQLDescription("Started at lte value to set on the marketplace booking subscription where request.")]
    [GraphQLName("startedAtLte")]
    public DateTimeOffset? StartedAtLte { get; set; }


    [GraphQLDescription("Cancelled at gt value to set on the marketplace booking subscription where request.")]
    [GraphQLName("cancelledAtGt")]
    public DateTimeOffset? CancelledAtGt { get; set; }


    [GraphQLDescription("Cancelled at gte value to set on the marketplace booking subscription where request.")]
    [GraphQLName("cancelledAtGte")]
    public DateTimeOffset? CancelledAtGte { get; set; }


    [GraphQLDescription("Cancelled at lt value to set on the marketplace booking subscription where request.")]
    [GraphQLName("cancelledAtLt")]
    public DateTimeOffset? CancelledAtLt { get; set; }


    [GraphQLDescription("Cancelled at lte value to set on the marketplace booking subscription where request.")]
    [GraphQLName("cancelledAtLte")]
    public DateTimeOffset? CancelledAtLte { get; set; }


    [GraphQLDescription("Next renewal at gt value to set on the marketplace booking subscription where request.")]
    [GraphQLName("nextRenewalAtGt")]
    public DateTimeOffset? NextRenewalAtGt { get; set; }


    [GraphQLDescription("Next renewal at gte value to set on the marketplace booking subscription where request.")]
    [GraphQLName("nextRenewalAtGte")]
    public DateTimeOffset? NextRenewalAtGte { get; set; }


    [GraphQLDescription("Next renewal at lt value to set on the marketplace booking subscription where request.")]
    [GraphQLName("nextRenewalAtLt")]
    public DateTimeOffset? NextRenewalAtLt { get; set; }


    [GraphQLDescription("Next renewal at lte value to set on the marketplace booking subscription where request.")]
    [GraphQLName("nextRenewalAtLte")]
    public DateTimeOffset? NextRenewalAtLte { get; set; }


    [GraphQLDescription("Lifecycle status used to filter or update the record.")]
    [GraphQLName("status")]
    public MarketplaceBookingSubscriptionStatus? Status { get; set; }


    [GraphQLDescription("Statuses value to set on the marketplace booking subscription where request.")]
    [GraphQLName("statuses")]
    public IEnumerable<MarketplaceBookingSubscriptionStatus>? Statuses { get; set; }


    [GraphQLDescription("Payment statuses value to set on the marketplace booking subscription where request.")]
    [GraphQLName("paymentStatuses")]
    public IEnumerable<PaymentStatus>? PaymentStatuses { get; set; }


    [GraphQLDescription("Text that must appear in the record name.")]
    [GraphQLName("nameContains")]
    public string? NameContains { get; set; }


    [GraphQLDescription("Identifiers for the related organization record.")]
    [GraphQLName("organizationId")]
    public string? OrganizationId { get; set; }


    [GraphQLDescription("Organization custom domain used to scope the request.")]
    [GraphQLName("organizationCustomDomain")]
    public string? OrganizationCustomDomain { get; set; }


    [GraphQLDescription("Identifiers for the related team record.")]
    [GraphQLName("teamIds")]
    public IEnumerable<string>? TeamIds { get; set; }


    [GraphQLDescription("Identifiers for the related customer record.")]
    [GraphQLName("customerIds")]
    public IEnumerable<string>? CustomerIds { get; set; }


    [GraphQLDescription("Whether to limit results to records belonging to the current customer.")]
    [GraphQLName("includeMineOnly")]
    public bool? IncludeMineOnly { get; set; }
}
