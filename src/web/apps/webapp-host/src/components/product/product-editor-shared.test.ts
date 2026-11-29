import { createPricingOption, productSchema, sanitizeWeeklyRequiredDays } from './product-editor-shared';
import { describe, expect, it } from 'vitest';

describe('weekly price day-selection editor state', () => {
  it('requires positive whole credit quantity and validity for entitlements', async () => {
    const pricingOptions = [
      {
        ...createPricingOption(15),
        fulfillmentType: 'ENTITLEMENT',
        entitlementCreditQuantity: '',
        entitlementValidityDays: '',
      },
    ];
    await expect(productSchema().validateAt('pricingOptions[0].entitlementCreditQuantity', { pricingOptions })).rejects.toThrow('number of credits');
    await expect(productSchema().validateAt('pricingOptions[0].entitlementValidityDays', { pricingOptions })).rejects.toThrow('validity in days');
    pricingOptions[0].entitlementCreditQuantity = '5';
    pricingOptions[0].entitlementValidityDays = '30';
    await expect(productSchema().validateAt('pricingOptions[0].entitlementCreditQuantity', { pricingOptions })).resolves.toBe('5');
    await expect(productSchema().validateAt('pricingOptions[0].entitlementValidityDays', { pricingOptions })).resolves.toBe('30');
  });

  it('initializes reservation fulfillment and empty entitlement settings', () => {
    expect(createPricingOption(15)).toMatchObject({
      fulfillmentType: 'RESERVATION',
      entitlementCreditQuantity: '',
      entitlementValidityDays: '',
      minDurationDisplayUnit: null,
      maxDurationDisplayUnit: null,
      maxAllowedResourcesLockTimePaidViaCardDisplayUnit: null,
      maxAllowedResourcesLockTimePaidViaBankTransferDisplayUnit: null,
    });
  });

  it('preserves per-field duration display metadata in editor state', () => {
    expect(createPricingOption(15)).toMatchObject({
      minDurationMinutes: '',
      maxDurationMinutes: '',
      maxAllowedResourcesLockTimePaidViaCard: '15',
      maxAllowedResourcesLockTimePaidViaBankTransfer: '0',
    });
  });

  it('initializes the exact weekly day count as optional', () => {
    expect(createPricingOption(15).requiredDaysPerWeek).toBe('');
  });

  it('keeps only one whole-number digit in the weekly required-day field', () => {
    expect(sanitizeWeeklyRequiredDays('-1.5abc23')).toBe('1');
  });

  it('accepts an exact count within the available weekly days', async () => {
    await expect(
      productSchema().validateAt('pricingOptions[0].requiredDaysPerWeek', {
        pricingOptions: [
          {
            membershipTerm: 'WEEKLY',
            availableDays: ['MONDAY', 'TUESDAY'],
            requiredDaysPerWeek: '2',
          },
        ],
      }),
    ).resolves.toBe('2');
  });

  it('rejects a count greater than the available weekly days', async () => {
    await expect(
      productSchema().validateAt('pricingOptions[0].requiredDaysPerWeek', {
        pricingOptions: [
          {
            membershipTerm: 'WEEKLY',
            availableDays: ['MONDAY', 'TUESDAY'],
            requiredDaysPerWeek: '3',
          },
        ],
      }),
    ).rejects.toThrow('Set the required number of selected days');
  });

  it('treats an empty available-day list as all seven weekdays', async () => {
    await expect(
      productSchema().validateAt('pricingOptions[0].requiredDaysPerWeek', {
        pricingOptions: [{ membershipTerm: 'WEEKLY', availableDays: [], requiredDaysPerWeek: '7' }],
      }),
    ).resolves.toBe('7');
  });

  it('accepts a required-day count on longer calendar pricing', async () => {
    await expect(
      productSchema().validateAt('pricingOptions[0].requiredDaysPerWeek', {
        pricingOptions: [{ membershipTerm: 'MONTHLY', availableDays: [], requiredDaysPerWeek: '1' }],
      }),
    ).resolves.toBe('1');
  });

  it('allows separate weekly price tiers with different required day counts', async () => {
    const weeklyPricingOption = (requiredDaysPerWeek: string) => ({
      ...createPricingOption(15),
      membershipTerm: 'WEEKLY',
      price: '100',
      minDurationMinutes: '30',
      maxDurationMinutes: '60',
      billingMode: 'UPFRONT',
      acceptedPaymentMethods: ['CARD'],
      availableDays: ['MONDAY', 'TUESDAY', 'WEDNESDAY'],
      requiredDaysPerWeek,
    });

    await expect(
      productSchema().validateAt('pricingOptions', {
        pricingOptions: [weeklyPricingOption('2'), weeklyPricingOption('3')],
      }),
    ).resolves.toHaveLength(2);
  });

  it('accepts a weekly redemption cap for a daily entitlement', async () => {
    await expect(
      productSchema().validateAt('pricingOptions[0].requiredDaysPerWeek', {
        pricingOptions: [
          {
            membershipTerm: 'DAILY',
            fulfillmentType: 'ENTITLEMENT',
            availableDays: [],
            requiredDaysPerWeek: '3',
          },
        ],
      }),
    ).resolves.toBe('3');
  });
});
