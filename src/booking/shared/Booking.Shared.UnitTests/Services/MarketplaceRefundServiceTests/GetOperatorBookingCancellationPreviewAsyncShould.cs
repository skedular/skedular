using Api.Shared.Services.Models;
using Booking.Shared.Services;
using MarketplaceBookingEntity = Booking.Shared.Database.Entities.MarketplaceBooking;
using OrganizationEntity = Booking.Shared.Database.Entities.Organization;
using ProductEntity = Booking.Shared.Database.Entities.Product;
using ProductVersionEntity = Booking.Shared.Database.Entities.ProductVersion;

namespace Booking.Shared.UnitTests.Services.MarketplaceRefundServiceTests;

[Trait(CategoryNames.Key, CategoryNames.Unit)]
public class GetOperatorBookingCancellationPreviewAsyncShould
{
    [Theory]
    [AutoFakeItEasyData]
    public async Task Use_Full_Refund_For_Confirmed_Operator_Override(
        [Frozen]
        TimeProvider timeProvider, MarketplaceRefundService sut, CancellationToken cancellationToken)
    {
        var requestedAt = new DateTimeOffset(2026, 4, 7, 9, 0, 0, TimeSpan.Zero);
        var booking = CreateBooking(requestedAt.AddHours(6), ProductPricingCancellationPolicyType.TieredRefund,
            [new ProductPricingCancellationRefundRule(180, 50)]);
        A.CallTo(() => timeProvider.GetUtcNow()).Returns(requestedAt);
        var result = await sut.GetOperatorBookingCancellationPreviewAsync(booking, true, cancellationToken);
        result.RefundPercentage.ShouldBe(100);
        result.RefundAmount.ShouldBe(120m);
    }

    [Theory]
    [AutoFakeItEasyData]
    public async Task Do_Not_Preview_Cash_Refund_For_Credit_Booking(
        [Frozen]
        TimeProvider timeProvider, MarketplaceRefundService sut, CancellationToken cancellationToken)
    {
        var requestedAt = new DateTimeOffset(2026, 4, 7, 9, 0, 0, TimeSpan.Zero);
        var booking = CreateBooking(requestedAt.AddHours(6), ProductPricingCancellationPolicyType.TieredRefund,
            [new ProductPricingCancellationRefundRule(180, 50)]);
        booking.MarketplaceBooking!.EntitlementId = "entitlement-1";
        A.CallTo(() => timeProvider.GetUtcNow()).Returns(requestedAt);
        var result = await sut.GetOperatorBookingCancellationPreviewAsync(booking, true, cancellationToken);
        result.IsRefundable.ShouldBeFalse();
        result.RefundAmount.ShouldBeNull();
    }

    [Theory]
    [AutoFakeItEasyData]
    public async Task Do_Not_Override_Unconfirmed_Payment(
        [Frozen]
        TimeProvider timeProvider, MarketplaceRefundService sut, CancellationToken cancellationToken)
    {
        var requestedAt = new DateTimeOffset(2026, 4, 7, 9, 0, 0, TimeSpan.Zero);
        var booking = CreateBooking(requestedAt.AddHours(6), ProductPricingCancellationPolicyType.TieredRefund,
            [new ProductPricingCancellationRefundRule(180, 50)]);
        booking.MarketplaceBooking!.PaymentStatus = PaymentStatus.Pending.ToPaymentStatus();
        A.CallTo(() => timeProvider.GetUtcNow()).Returns(requestedAt);
        var result = await sut.GetOperatorBookingCancellationPreviewAsync(booking, true, cancellationToken);
        result.IsRefundable.ShouldBeFalse();
        result.RefundAmount.ShouldBeNull();
    }

    private static Database.Entities.Booking CreateBooking(
        DateTimeOffset from,
        ProductPricingCancellationPolicyType cancellationPolicyType,
        IReadOnlyList<ProductPricingCancellationRefundRule> cancellationRefundRules) =>
        new()
        {
            Id = "booking-1",
            From = from,
            MarketplaceBooking = new MarketplaceBookingEntity
            {
                Id = "marketplace-booking-1",
                Quantity = 1,
                TotalAmount = 120m,
                Currency = "NZD",
                PaymentStatus = PaymentStatus.Confirmed.ToPaymentStatus(),
                ProductPricing = CreatePricing(cancellationPolicyType, cancellationRefundRules),
                ProductVersion = new ProductVersionEntity
                {
                    Product = new ProductEntity
                    {
                        Organization = new OrganizationEntity
                        {
                            Id = "org-1",
                        },
                    },
                },
            },
        };

    private static ProductPricing CreatePricing(
        ProductPricingCancellationPolicyType cancellationPolicyType,
        IReadOnlyList<ProductPricingCancellationRefundRule> cancellationRefundRules) =>
        new(
            "pricing-1",
            0,
            ListingMetadata.Empty,
            MembershipTerm.Daily,
            120m,
            true,
            false,
            [],
            ProductPricingBillingMode.Upfront,
            null,
            null,
            10,
            10,
            1,
            cancellationPolicyType,
            cancellationRefundRules);
}
