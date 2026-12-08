using HotChocolate;

namespace Booking.Api.GraphQL.Booking;

[GraphQLName("BookingCheckoutSessionDetails")]
[GraphQLDescription("Detailed information about booking checkout session.")]
public class BookingCheckoutSessionDetails
{
    [GraphQLDescription("Identifiers for the related unique record.")]
    [GraphQLName("uniqueId")]
    public required string UniqueId { get; set; }


    [GraphQLDescription("Checkout url for the booking checkout session.")]
    [GraphQLName("checkoutUrl")]
    public string CheckoutUrl { get; set; } = string.Empty;
}
