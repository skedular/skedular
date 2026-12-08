using Customer.Api.Services;
using Enterprise.Shared.Payment.Configurations;
using HotChocolate;
using HotChocolate.Types;

namespace Customer.Api.GraphQL.Payment;

[MutationType]
public class RootMutation(StripeConfiguration stripeConfiguration)
{
    [GraphQLDescription(
        "Creates a payment-method setup intent for the signed-in customer. The returned client secret is used by the payment provider's client SDK to collect card details.")]
    [UseResolverScope]
    public async Task<AddCustomerPaymentMethodIntentPayload> AddCustomerPaymentMethodIntentAsync(
        [GraphQLDescription("Client mutation metadata for creating the payment-method setup intent.")]
        AddCustomerPaymentMethodIntentInput input,
        [Service]
        IPaymentService paymentService,
        CancellationToken cancellationToken)
    {
        var clientSecret = await paymentService.AddPaymentMethodIntentAsync(cancellationToken);
        return new AddCustomerPaymentMethodIntentPayload
        {
            ClientMutationId = input.ClientMutationId,
            ClientSecret = clientSecret,
            PublishedKeys = stripeConfiguration.PublishableKey,
        };
    }

    [GraphQLDescription("Removes a saved payment method belonging to the signed-in customer.")]
    [UseResolverScope]
    public async Task<RemoveCustomerPaymentMethodPayload> RemoveCustomerPaymentMethodAsync(
        [GraphQLDescription("The saved payment method to remove.")]
        RemoveCustomerPaymentMethodInput input,
        [Service]
        IPaymentService paymentService,
        CancellationToken cancellationToken)
    {
        await paymentService.RemovePaymentMethodAsync(input.Id, cancellationToken);
        return new RemoveCustomerPaymentMethodPayload
        {
            ClientMutationId = input.ClientMutationId,
        };
    }
}
