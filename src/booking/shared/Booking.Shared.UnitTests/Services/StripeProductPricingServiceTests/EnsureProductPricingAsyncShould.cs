using Api.Shared.Services.Models;
using Booking.Shared.Database.Entities;
using Booking.Shared.Mappers;
using Booking.Shared.Repositories;
using Booking.Shared.Services;
using Enterprise.Shared.Database;
using Stripe;
using Product = Stripe.Product;

namespace Booking.Shared.UnitTests.Services.StripeProductPricingServiceTests;

[Trait(CategoryNames.Key, CategoryNames.Unit)]
public class EnsureProductPricingAsyncShould
{
    [Theory]
    [AutoFakeItEasyData]
    public async Task EnsureProductForCurrentVersionWhenPriceAlreadyExists(
        [Frozen]
        IRepositoryFactory repositoryFactory,
        [Frozen]
        IStripeProductRepository productRepository,
        [Frozen]
        IStripePriceRepository priceRepository,
        [Frozen]
        IUnitOfWork unitOfWork,
        [Frozen]
        IEntityMapper mapper,
        [Frozen]
        ICreatable<Product, ProductCreateOptions> productClient,
        [Frozen]
        ICreatable<Price, PriceCreateOptions> priceClient,
        StripeProductPricingService sut,
        string versionId,
        string accountId,
        string pricingId,
        string stripeProductId,
        CancellationToken cancellationToken)
    {
        var pricing = ProductPricing.Empty(pricingId);
        var version = new ProductVersion
        {
            Id = versionId,
            Currency = "NZD",
            StripeProducts = [],
        };
        var options = new ProductCreateOptions();
        A.CallTo(() => repositoryFactory.StripeProductRepository).Returns(productRepository);
        A.CallTo(() => repositoryFactory.StripePriceRepository).Returns(priceRepository);
        A.CallTo(() => repositoryFactory.UnitOfWork).Returns(unitOfWork);
        A.CallTo(() => mapper.MapTo(pricing, version)).Returns(options);
        A.CallTo(() => productClient.CreateAsync(options, A<RequestOptions>._, cancellationToken))
            .Returns(new Product
            {
                Id = stripeProductId,
            });
        A.CallTo(() => productRepository.Add(A<StripeProduct>._)).ReturnsLazily((StripeProduct value) => value);
        A.CallTo(() => priceRepository.GetByDetailsAsync(version.Id, accountId, pricingId, A<decimal>._, A<string>._,
                A<string>._, A<string>._, A<bool?>._, false, cancellationToken))
            .Returns(new StripePrice
            {
                StripePriceId = "existing_price",
            });

        await sut.EnsureProductPricingAsync(version, pricing, accountId, cancellationToken);

        version.StripeProducts.ShouldHaveSingleItem().StripeAccountId.ShouldBe(accountId);
        A.CallTo(() => priceClient.CreateAsync(A<PriceCreateOptions>._, A<RequestOptions>._, cancellationToken)).MustNotHaveHappened();
    }
}
