using Api.Shared.Services.Models;
using HotChocolate;
using HotChocolate.Types.Composite;

namespace Booking.Api.GraphQL.Payment;

[GraphQLName("PaymentMethodTypeDetails")]
[Shareable]
[GraphQLDescription("Payment method type value and display label.")]
public class PaymentMethodTypeDetails
{
    [GraphQLDescription("Classification used to distinguish this payment method type.")]
    [GraphQLName("type")]
    public PaymentMethod Type { get; set; }


    [GraphQLDescription("Display name shown for the payment method type.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;
}
