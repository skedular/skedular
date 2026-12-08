using Api.Shared.Services.Models;
using HotChocolate;
using HotChocolate.Types.Composite;

namespace Marketplace.Api.GraphQL.Product;

[GraphQLName("PaymentMethodTypeDetails")]
[Shareable]
[GraphQLDescription("A supported payment method and its display label.")]
public class PaymentMethodTypeDetails
{
    [GraphQLName("type")]
    [GraphQLDescription("Payment method identifier.")]
    public PaymentMethod Type { get; set; }

    [GraphQLName("name")]
    [GraphQLDescription("Human-readable payment method label.")]
    public string Name { get; set; } = string.Empty;
}
