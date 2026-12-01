using Booking.Shared.Database.Entities;
using Booking.Shared.Repositories;
using Booking.Shared.Services;
using Enterprise.Shared.Database;
using Stripe;

namespace Booking.Shared.UnitTests.Services.StripePayoutReconciliationServiceTests;

[Trait(CategoryNames.Key, CategoryNames.Unit)]
public class HandleStateChangedAsyncShould
{
    [Theory]
    [AutoFakeItEasyData]
    public async Task UpdateEveryCheckoutForAFailedPayout(
        [Frozen]
        IRepositoryFactory repositoryFactory,
        [Frozen]
        IStripeCheckoutSessionRepository checkoutRepository,
        [Frozen]
        IMarketplaceRefundRepository refundRepository,
        [Frozen]
        IUnitOfWork unitOfWork,
        StripePayoutReconciliationService sut,
        string payoutId,
        CancellationToken cancellationToken)
    {
        var first = new StripeCheckoutSession
        {
            PaymentIntentId = "pi_first",
        };
        var second = new StripeCheckoutSession
        {
            PaymentIntentId = "pi_second",
        };
        var payout = new Payout
        {
            Id = payoutId,
            Status = "failed",
        };
        A.CallTo(() => repositoryFactory.StripeCheckoutSessionRepository).Returns(checkoutRepository);
        A.CallTo(() => repositoryFactory.MarketplaceRefundRepository).Returns(refundRepository);
        A.CallTo(() => repositoryFactory.UnitOfWork).Returns(unitOfWork);
        A.CallTo(() => checkoutRepository.GetByPayoutIdAsync(payoutId, cancellationToken)).Returns([first, second]);
        A.CallTo(() => refundRepository.GetByStripePaymentContextAsync(A<string?>._, A<string?>._, A<string?>._, cancellationToken))
            .Returns([]);

        await sut.HandleStateChangedAsync(payout, "payout.failed", cancellationToken);

        first.PayoutStatus.ShouldBe("failed");
        second.PayoutStatus.ShouldBe("failed");
        A.CallTo(() => checkoutRepository.Update(first)).MustHaveHappenedOnceExactly();
        A.CallTo(() => checkoutRepository.Update(second)).MustHaveHappenedOnceExactly();
    }
}
