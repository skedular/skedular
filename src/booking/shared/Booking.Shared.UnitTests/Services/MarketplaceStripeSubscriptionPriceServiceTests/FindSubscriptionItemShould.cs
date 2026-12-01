using Booking.Shared.Services;
using Stripe;

namespace Booking.Shared.UnitTests.Services.MarketplaceStripeSubscriptionPriceServiceTests;

[Trait(CategoryNames.Key, CategoryNames.Unit)]
public class FindSubscriptionItemShould
{
    [Theory]
    [AutoFakeItEasyData]
    public void SelectTheItemWithTheRecordedPrice(string previousPriceId, string newPriceId, string itemId)
    {
        var subscription = new Subscription
        {
            Items = new StripeList<SubscriptionItem>
            {
                Data =
                [
                    new SubscriptionItem
                    {
                        Id = "addon",
                        Price = new Price
                        {
                            Id = "addon_price",
                        },
                    },
                    new SubscriptionItem
                    {
                        Id = itemId,
                        Price = new Price
                        {
                            Id = previousPriceId,
                        },
                    },
                ],
            },
        };

        MarketplaceStripeSubscriptionPriceService.FindSubscriptionItem(subscription, previousPriceId, newPriceId).ShouldNotBeNull().Id
            .ShouldBe(itemId);
    }

    [Theory]
    [AutoFakeItEasyData]
    public void RejectAmbiguousMatches(string previousPriceId, string newPriceId)
    {
        var subscription = new Subscription
        {
            Items = new StripeList<SubscriptionItem>
            {
                Data =
                [
                    new SubscriptionItem
                    {
                        Price = new Price
                        {
                            Id = previousPriceId,
                        },
                    },
                    new SubscriptionItem
                    {
                        Price = new Price
                        {
                            Id = previousPriceId,
                        },
                    },
                ],
            },
        };

        MarketplaceStripeSubscriptionPriceService.FindSubscriptionItem(subscription, previousPriceId, newPriceId).ShouldBeNull();
    }

    [Theory]
    [AutoFakeItEasyData]
    public void RecoverPreviouslyAppliedUpdate(string previousPriceId, string newPriceId, string itemId)
    {
        var subscription = new Subscription
        {
            Items = new StripeList<SubscriptionItem>
            {
                Data =
                [
                    new SubscriptionItem
                    {
                        Id = itemId,
                        Price = new Price
                        {
                            Id = newPriceId,
                        },
                    },
                ],
            },
        };

        MarketplaceStripeSubscriptionPriceService.FindSubscriptionItem(subscription, previousPriceId, newPriceId).ShouldNotBeNull().Id
            .ShouldBe(itemId);
    }

    [Theory]
    [AutoFakeItEasyData]
    public void RejectIncompleteItemLists(string previousPriceId, string newPriceId)
    {
        var subscription = new Subscription
        {
            Items = new StripeList<SubscriptionItem>
            {
                HasMore = true,
                Data =
                [
                    new SubscriptionItem
                    {
                        Price = new Price
                        {
                            Id = previousPriceId,
                        },
                    },
                ],
            },
        };

        MarketplaceStripeSubscriptionPriceService.FindSubscriptionItem(subscription, previousPriceId, newPriceId).ShouldBeNull();
    }
}
