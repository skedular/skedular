import { describe, expect, it } from 'vitest';
import { getCurrentCyclePayment, isCurrentSubscriptionHistory } from './subscription-overview';

const paid = { type: 'CONFIRMED', name: 'Paid' };
const pending = { type: 'PENDING', name: 'Pending' };
const notSet = { type: 'NOT_SET', name: 'Not set' };
const now = Date.parse('2026-12-05T12:00:00Z');

describe('subscription overview', () => {
  it('uses the current billed cycle instead of the template or a future cycle', () => {
    expect(
      getCurrentCyclePayment(
        [
          { startDate: '2026-12-01T00:00:00Z', endDate: '2026-12-07T23:59:59Z', marketplaceBooking: { paymentStatus: paid } },
          { startDate: '2026-12-08T00:00:00Z', endDate: null, marketplaceBooking: { paymentStatus: pending } },
        ],
        notSet,
        now,
      ),
    ).toEqual(paid);
  });

  it('uses the most recent started bill when no cycle covers today and falls back when there are no bills', () => {
    expect(
      getCurrentCyclePayment(
        [
          { startDate: '2026-11-01T00:00:00Z', endDate: '2026-11-30T00:00:00Z', marketplaceBooking: { paymentStatus: pending } },
          { startDate: '2026-12-08T00:00:00Z', endDate: null, marketplaceBooking: { paymentStatus: paid } },
        ],
        notSet,
        now,
      ),
    ).toEqual(pending);
    expect(getCurrentCyclePayment([], notSet, now)).toEqual(notSet);
  });

  it('keeps a renewal-failed subscription in plans and other failed purchases in history', () => {
    expect(isCurrentSubscriptionHistory({ sourceType: 'SUBSCRIPTION', lifecycleState: 'PAYMENT_FAILED' })).toBe(true);
    expect(isCurrentSubscriptionHistory({ sourceType: 'SUBSCRIPTION', lifecycleState: 'EXPIRED' })).toBe(false);
    expect(isCurrentSubscriptionHistory({ sourceType: 'BOOKING', lifecycleState: 'PAYMENT_FAILED' })).toBe(false);
  });
});
