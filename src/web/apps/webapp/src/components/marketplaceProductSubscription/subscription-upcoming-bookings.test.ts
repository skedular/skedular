import { describe, expect, it } from 'vitest';
import { shouldHideUpcomingBookings } from './subscription-upcoming-bookings';

describe('upcoming subscription bookings visibility', () => {
  it('hides an empty canceled subscription and shows active subscriptions', () => {
    expect(shouldHideUpcomingBookings({ isCancelled: true, hasRecurringBookings: true, upcomingCount: 0, unresolvedCount: 0 })).toBe(true);
    expect(shouldHideUpcomingBookings({ isCancelled: true, hasRecurringBookings: false })).toBe(true);
    expect(shouldHideUpcomingBookings({ isCancelled: false, hasRecurringBookings: true, upcomingCount: 0, unresolvedCount: 0 })).toBe(false);
  });

  it('keeps bookings and unresolved or unavailable counts visible', () => {
    expect(shouldHideUpcomingBookings({ isCancelled: true, hasRecurringBookings: true, upcomingCount: 1, unresolvedCount: 0 })).toBe(false);
    expect(shouldHideUpcomingBookings({ isCancelled: true, hasRecurringBookings: true, upcomingCount: 0, unresolvedCount: 1 })).toBe(false);
    expect(shouldHideUpcomingBookings({ isCancelled: true, hasRecurringBookings: true, upcomingCount: 0 })).toBe(false);
  });
});
