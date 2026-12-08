using Booking.Api.GraphQL.Booking;
using HotChocolate;

namespace Booking.Api.GraphQL.MarketplaceBookingSubscription;

[GraphQLName("MarketplaceBookingSubscriptionPayload")]
[GraphQLDescription("Result returned by marketplace booking subscription mutations, including any operation errors.")]
public class MarketplaceBookingSubscriptionPayload
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Marketplace booking subscription for the marketplace booking subscription payload.")]
    [GraphQLName("marketplaceBookingSubscription")]
    public MarketplaceBookingSubscriptionDetails? MarketplaceBookingSubscription { get; set; }


    [GraphQLDescription("Access denial details for the marketplace booking subscription payload.")]
    [GraphQLName("accessError")]
    public SpacesAccessErrorDetails? AccessError { get; set; }


    [GraphQLDescription("Cancellation error for the marketplace booking subscription payload.")]
    [GraphQLName("cancellationError")]
    public CancellationErrorDetails? CancellationError { get; set; }


    [GraphQLDescription("Automatic payment recovery url for the marketplace booking subscription payload.")]
    [GraphQLName("automaticPaymentRecoveryUrl")]
    public string? AutomaticPaymentRecoveryUrl { get; set; }


    [GraphQLDescription("Error details returned for the marketplace booking subscription payload operation.")]
    public string? Error { get; set; }
}
