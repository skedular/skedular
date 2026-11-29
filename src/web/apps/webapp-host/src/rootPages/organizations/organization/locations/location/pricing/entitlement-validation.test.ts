import { describe, expect, it } from 'vitest';
import { getEntitlementErrors } from './weekly-required-days';

describe('entitlement pricing validation', () => {
  it('requires positive whole credit quantity and validity only for entitlements', () => {
    const option = { fulfillmentType: 'ENTITLEMENT', entitlementCreditQuantity: '', entitlementValidityDays: '0' };
    expect(getEntitlementErrors(option)).toEqual({ quantity: expect.any(String), validity: expect.any(String) });
    expect(
      getEntitlementErrors({
        ...option,
        entitlementCreditQuantity: '1.5',
        entitlementValidityDays: '-2',
      }),
    ).toEqual({ quantity: expect.any(String), validity: expect.any(String) });
    expect(
      getEntitlementErrors({
        ...option,
        entitlementCreditQuantity: '10',
        entitlementValidityDays: '30',
      }),
    ).toEqual({ quantity: null, validity: null });
    expect(getEntitlementErrors({ ...option, fulfillmentType: 'RESERVATION' })).toEqual({
      quantity: null,
      validity: null,
    });
  });
});
