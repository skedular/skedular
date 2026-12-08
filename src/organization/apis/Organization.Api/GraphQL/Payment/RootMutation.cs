using Enterprise.Shared.Payment.Configurations;
using HotChocolate;
using HotChocolate.Types;
using Organization.Api.Services;

namespace Organization.Api.GraphQL.Payment;

[MutationType]
[GraphQLDescription("Organization GraphQL mutation operations.")]
public class RootMutation(StripeConfiguration stripeConfiguration)
{
    [UseResolverScope]
    [GraphQLDescription("Creates organization payment method intent and returns the updated result with any validation errors.")]
    public async Task<AddOrganizationPaymentMethodIntentPayload> AddOrganizationPaymentMethodIntentAsync(
        [GraphQLDescription("Input values for the addOrganizationPaymentMethodIntent operation.")]
        AddOrganizationPaymentMethodIntentInput input,
        [Service]
        IPaymentService paymentService,
        CancellationToken cancellationToken)
    {
        var clientSecret =
            await paymentService.AddPaymentMethodIntentAsync(input.OrganizationId, input.OrganizationCustomDomain, cancellationToken);
        return new AddOrganizationPaymentMethodIntentPayload
        {
            ClientMutationId = input.ClientMutationId,
            ClientSecret = clientSecret,
            PublishedKeys = stripeConfiguration.PublishableKey,
        };
    }

    [UseResolverScope]
    [GraphQLDescription("Removes organization payment method and returns the updated result with any validation errors.")]
    public async Task<RemoveOrganizationPaymentMethodPayload> RemoveOrganizationPaymentMethodAsync(
        [GraphQLDescription("Input values for the removeOrganizationPaymentMethod operation.")]
        RemoveOrganizationPaymentMethodInput input,
        [Service]
        IPaymentService paymentService,
        CancellationToken cancellationToken)
    {
        await paymentService.RemovePaymentMethodAsync(input.Id, cancellationToken);
        return new RemoveOrganizationPaymentMethodPayload
        {
            ClientMutationId = input.ClientMutationId,
        };
    }
}
