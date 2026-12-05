import { describe, expect, it } from 'vitest';
import { formatAmount, formatRefundAmount, hasDisplayCurrency } from './refund-display';

describe('marketplace refund amount formatting', () => {
  it('uses the API currency code consistently for purchase and refund amounts', () => {
    expect(formatAmount(50, 'USD')).toBe('USD 50.00');
    expect(formatRefundAmount(49.99, undefined, 'USD - $')).toBe('USD 49.99');
  });

  it('retains the API label when it is already a display label', () => {
    expect(formatAmount(50, 'NZ$')).toBe('NZ$ 50.00');
    expect(hasDisplayCurrency(undefined, 'NZD - $')).toBe(true);
  });

  it('marks a missing currency as unavailable', () => {
    expect(formatAmount(50, null)).toBe('50.00 (currency unavailable)');
    expect(formatRefundAmount(49.99, null, null)).toBe('49.99 (currency unavailable)');
    expect(hasDisplayCurrency(undefined, null)).toBe(false);
  });
});
