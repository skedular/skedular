using Api.Shared.Services.Models;
using Booking.Shared.Database.Entities;
using Booking.Shared.Services;

namespace Booking.Shared.UnitTests.Services.StripeProductPricingServiceTests;

[Trait(CategoryNames.Key, CategoryNames.Unit)]
public class GetOneTimePriceIdShould
{
    [Theory]
    [AutoFakeItEasyData]
    public void RejectAmbiguousLegacyPrices(StripeProductPricingService sut, string accountId, string pricingId)
    {
        var pricing = ProductPricing.Empty(pricingId);
        var version = new ProductVersion
        {
            Currency = "NZD",
            StripeProducts =
            [
                new StripeProduct
                {
                    StripeAccountId = accountId,
                    StripePrices =
                    [
                        new StripePrice
                        {
                            StripePriceId = "price_a",
                        },
                        new StripePrice
                        {
                            StripePriceId = "price_b",
                        },
                    ],
                },
            ],
        };

        Should.Throw<InvalidOperationException>(() => sut.GetOneTimePriceId(version, pricing, accountId));
    }
}
