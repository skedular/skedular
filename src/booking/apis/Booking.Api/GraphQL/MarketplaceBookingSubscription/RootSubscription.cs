using System.Runtime.CompilerServices;
using Booking.Api.Mappers;
using Booking.Api.Services;
using Booking.Shared.GraphQL;
using HotChocolate;
using HotChocolate.Subscriptions;
using HotChocolate.Types;

namespace Booking.Api.GraphQL.MarketplaceBookingSubscription;

[SubscriptionType]
[GraphQLDescription("Subscriptions that stream booking, entitlement, and resource availability updates.")]
public class RootSubscription(IGraphQlMapper graphQlMapper)
{
    [GraphQLDescription("Streams updates to Marketplace booking subscriptions.")]
    public async IAsyncEnumerable<MarketplaceBookingSubscriptionDetails> OnMarketplaceBookingSubscriptionUpdated(
        [GraphQLDescription("Identifier of the item to retrieve or modify.")]
        string id,
        [Service]
        ITopicEventReceiver topicEventReceiver,
        [Service]
        IServiceProvider serviceProvider,
        [EnumeratorCancellation]
        CancellationToken cancellationToken)
    {
        var sourceStream = await topicEventReceiver.SubscribeAsync<string>(Constants.MarketplaceBookingSubscriptionTopicName, cancellationToken);

        yield return await GetMarketplaceBookingSubscriptionByIdAsync(id, serviceProvider, cancellationToken);

        await foreach (var _ in sourceStream.ReadEventsAsync().Where(item => item == id).WithCancellation(cancellationToken))
        {
            yield return await GetMarketplaceBookingSubscriptionByIdAsync(id, serviceProvider, cancellationToken);
        }
    }

    [UseResolverScope]
    [Subscribe(With = nameof(OnMarketplaceBookingSubscriptionUpdated))]
    [GraphQLDescription("Returns marketplace booking subscription matching the supplied criteria.")]
    public MarketplaceBookingSubscriptionDetails MarketplaceBookingSubscription([EventMessage] MarketplaceBookingSubscriptionDetails item) => item;

    private async Task<MarketplaceBookingSubscriptionDetails> GetMarketplaceBookingSubscriptionByIdAsync(
        [GraphQLDescription("Identifier of the item to retrieve or modify.")]
        string id,
        IServiceProvider serviceProvider,
        CancellationToken cancellationToken)
    {
        await using var scope = serviceProvider.CreateAsyncScope();

        var marketplaceBookingSubscriptionService = scope.ServiceProvider.GetRequiredService<IMarketplaceBookingSubscriptionService>();
        return graphQlMapper.MapTo(await marketplaceBookingSubscriptionService.GetByIdAsync(id, cancellationToken));
    }
}
