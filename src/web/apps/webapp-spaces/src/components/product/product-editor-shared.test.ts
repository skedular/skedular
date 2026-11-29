import { createPricingOption, productSchema, sanitizeWeeklyRequiredDays, toRequiredDaysPerWeekInput } from './product-editor-shared';
import { describe, expect, it } from 'vitest';

describe('weekly price day-selection editor state', () => {
  it('retains an entitlement weekly redemption limit even when its renewal term is daily', () => {
    expect(toRequiredDaysPerWeekInput('DAILY', '3', 'ENTITLEMENT')).toBe(3);
    expect(toRequiredDaysPerWeekInput('DAILY', '3', 'RESERVATION')).toBeNull();
  });

  it('requires a supported term and card payments for auto-renewal', async () => {
    const option = {
      ...createPricingOption(15, 1440),
      fulfillmentType: 'ENTITLEMENT',
      supportsSubscriptionAutoRenewal: true,
      membershipTerm: 'NOT_SET',
      acceptedPaymentMethods: ['BANK_TRANSFER'],
    };
    const pricingOptions = [option];
    await expect(productSchema().validateAt('pricingOptions[0].membershipTerm', { pricingOptions })).rejects.toThrow('membership term');
    await expect(productSchema().validateAt('pricingOptions[0].acceptedPaymentMethods', { pricingOptions })).rejects.toThrow('card payments');
    option.membershipTerm = 'MONTHLY';
    option.acceptedPaymentMethods = ['CARD'];
    await expect(productSchema().validateAt('pricingOptions[0].membershipTerm', { pricingOptions })).resolves.toBe('MONTHLY');
    await expect(productSchema().validateAt('pricingOptions[0].acceptedPaymentMethods', { pricingOptions })).resolves.toEqual(['CARD']);
  });

  it('accepts optional booking limits and durations longer than a day', async () => {
    const pricingOptions = [{ ...createPricingOption(15, 1440), minDurationMinutes: '', maxDurationMinutes: '2880' }];
    await expect(productSchema().validateAt('pricingOptions[0].minDurationMinutes', { pricingOptions })).resolves.toBe('');
    await expect(productSchema().validateAt('pricingOptions[0].maxDurationMinutes', { pricingOptions })).resolves.toBe('2880');
  });
  it('requires positive whole credit quantity and validity for entitlements', async () => {
    const pricingOptions = [
      {
        ...createPricingOption(15, 1440),
        fulfillmentType: 'ENTITLEMENT',
        membershipTerm: 'NOT_SET',
      },
    ];
    await expect(productSchema().validateAt('pricingOptions[0].entitlementCreditQuantity', { pricingOptions })).rejects.toThrow();
    await expect(productSchema().validateAt('pricingOptions[0].entitlementValidityDays', { pricingOptions })).rejects.toThrow();
    pricingOptions[0].entitlementCreditQuantity = '10';
    pricingOptions[0].entitlementValidityDays = '30';
    await expect(productSchema().validateAt('pricingOptions[0].entitlementCreditQuantity', { pricingOptions })).resolves.toBe('10');
    await expect(productSchema().validateAt('pricingOptions[0].entitlementValidityDays', { pricingOptions })).resolves.toBe('30');
  });

  it('does not require entitlement fields for reservations', async () => {
    const pricingOptions = [createPricingOption(15, 1440)];
    await expect(productSchema().validateAt('pricingOptions[0].entitlementValidityDays', { pricingOptions })).resolves.toBe('');
  });

  it('validates hold windows only for selected payment methods', async () => {
    const pricingOptions = [
      {
        ...createPricingOption(15, 1440),
        acceptedPaymentMethods: ['CARD'],
        maxAllowedResourcesLockTimePaidViaCard: '',
        maxAllowedResourcesLockTimePaidViaBankTransfer: '',
      },
    ];
    await expect(productSchema().validateAt('pricingOptions[0].maxAllowedResourcesLockTimePaidViaCard', { pricingOptions })).rejects.toThrow();
    await expect(productSchema().validateAt('pricingOptions[0].maxAllowedResourcesLockTimePaidViaBankTransfer', { pricingOptions })).resolves.toBe('');
  });
  it('initializes reservation fulfillment and empty entitlement settings', () => {
    expect(createPricingOption(15, 1440)).toMatchObject({
      fulfillmentType: 'RESERVATION',
      entitlementCreditQuantity: '',
      entitlementValidityDays: '',
    });
  });

  it('initializes the exact weekly day count as optional', () => {
    expect(createPricingOption(15, 1440).requiredDaysPerWeek).toBe('');
  });

  it('keeps only one whole-number digit in the weekly required-day field', () => {
    expect(sanitizeWeeklyRequiredDays('-1.5abc23')).toBe('1');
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

  it('explains the weekly limit in terms of credit redemptions', async () => {
    await expect(
      productSchema().validateAt('pricingOptions[0].requiredDaysPerWeek', {
        pricingOptions: [
          {
            fulfillmentType: 'ENTITLEMENT',
            membershipTerm: 'NOT_SET',
            availableDays: [],
            requiredDaysPerWeek: '8',
          },
        ],
      }),
    ).rejects.toThrow('1 to 7 redemptions per week');
  });

  it('accepts a weekly redemption cap for a daily entitlement', async () => {
    await expect(
      productSchema().validateAt('pricingOptions[0].requiredDaysPerWeek', {
        pricingOptions: [
          {
            fulfillmentType: 'ENTITLEMENT',
            membershipTerm: 'DAILY',
            availableDays: [],
            requiredDaysPerWeek: '3',
          },
        ],
      }),
    ).resolves.toBe('3');
  });

  it('treats an empty available-day list as all seven weekdays', async () => {
    await expect(
      productSchema().validateAt('pricingOptions[0].requiredDaysPerWeek', {
        pricingOptions: [{ membershipTerm: 'WEEKLY', availableDays: [], requiredDaysPerWeek: '7' }],
      }),
    ).resolves.toBe('7');
  });

  it('allows separate weekly price tiers with different required day counts', async () => {
    const weeklyPricingOption = (requiredDaysPerWeek: string) => ({
      ...createPricingOption(15, 1440),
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

  it('does not compare event offers using reservation-only fields', async () => {
    const eventOffers = ['First event', 'Second event'].map((title) => ({
      ...createPricingOption(15, 1440),
      title,
      membershipTerm: 'NOT_SET',
      price: '25',
      billingMode: 'UPFRONT',
      acceptedPaymentMethods: ['CARD'],
    }));

    await expect(productSchema(true).validateAt('pricingOptions', { pricingOptions: eventOffers })).resolves.toHaveLength(2);
    await expect(productSchema().validateAt('pricingOptions', { pricingOptions: eventOffers })).rejects.toThrow('different combination');
  });
});
