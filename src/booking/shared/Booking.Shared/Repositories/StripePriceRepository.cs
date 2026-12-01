using Booking.Shared.Database;
using Booking.Shared.Database.Entities;
using Enterprise.Shared.Database;
using Enterprise.Shared.Database.PostgreSql;
using Microsoft.EntityFrameworkCore;

namespace Booking.Shared.Repositories;

public interface IStripePriceRepository : IRepository<StripePrice>
{
    StripePrice Add(StripePrice stripePrice);

    Task<StripePrice?> GetByDetailsAsync(
        string productVersionId,
        string stripeAccountId,
        string productPricingId,
        decimal unitAmount,
        string currency,
        string membershipTerm,
        string billingMode,
        bool? isTaxInclusive,
        bool isRecurring,
        CancellationToken cancellationToken);
}

public class StripePriceRepository(BookingDbContext dbContext, TimeProvider timeProvider)
    : RepositoryBase<BookingDbContext, StripePrice>(dbContext, timeProvider), IStripePriceRepository
{
    public async Task<StripePrice?> GetByDetailsAsync(
        string productVersionId,
        string stripeAccountId,
        string productPricingId,
        decimal unitAmount,
        string currency,
        string membershipTerm,
        string billingMode,
        bool? isTaxInclusive,
        bool isRecurring,
        CancellationToken cancellationToken) =>
        await DbContext.StripePrice.FirstOrDefaultAsync(item =>
                item.StripeProduct != null &&
                item.StripeProduct.ProductVersionId == productVersionId &&
                item.StripeAccountId == stripeAccountId &&
                item.ProductPricingId == productPricingId &&
                item.UnitAmount == unitAmount &&
                item.Currency == currency &&
                item.MembershipTerm == membershipTerm &&
                item.BillingMode == billingMode &&
                item.IsTaxInclusive == isTaxInclusive &&
                item.IsRecurring == isRecurring,
            cancellationToken);

    public StripePrice Add(StripePrice stripePrice)
    {
        var now = TimeProvider.GetUtcNow();
        stripePrice.CreatedAt = now;
        return DbContext.StripePrice.Add(stripePrice).Entity;
    }
}
