using Api.Shared.Services.Models;
using HotChocolate;

namespace Booking.Api.GraphQL.Payment;

[GraphQLName("PaymentStatusDetails")]
[GraphQLDescription("Payment status value and display label.")]
public class PaymentStatusDetails
{
    [GraphQLDescription("Classification used to distinguish this payment status.")]
    [GraphQLName("type")]
    public PaymentStatus Type { get; set; }


    [GraphQLDescription("Display name shown for the payment status.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;
}
