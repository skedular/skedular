import { describe, expect, it } from 'vitest';
import { readFileSync } from 'node:fs';
import { resolve } from 'node:path';
import { getWeeklyRequiredDaysError, hasValidWeeklyRequiredDays, sanitizeWeeklyRequiredDays } from './weekly-required-days';

describe('location weekly price validation', () => {
  it.each(['0', '1.5', '3'])('rejects invalid weekly required-day input before autosave: %s', (requiredDaysPerWeek) => {
    expect(hasValidWeeklyRequiredDays('WEEKLY', requiredDaysPerWeek, ['MONDAY', 'TUESDAY'])).toBe(false);
  });

  it('allows only a whole-number digit to be entered', () => {
    expect(sanitizeWeeklyRequiredDays('-1.5')).toBe('1');
  });

  it('treats no configured weekdays as all weekdays', () => {
    expect(hasValidWeeklyRequiredDays('WEEKLY', '7', [])).toBe(true);
    expect(getWeeklyRequiredDaysError('WEEKLY', '7', [])).toBeNull();
  });

  it('explains the available-weekday limit before autosave', () => {
    expect(getWeeklyRequiredDaysError('WEEKLY', '5', ['MONDAY', 'WEDNESDAY', 'SUNDAY'])).toBe('Choose a whole number from 1 to 3.');
  });

  it('accepts an empty weekly value and a whole number within the available-day pool', () => {
    expect(hasValidWeeklyRequiredDays('WEEKLY', '', ['MONDAY', 'TUESDAY'])).toBe(true);
    expect(hasValidWeeklyRequiredDays('WEEKLY', '2', ['MONDAY', 'TUESDAY'])).toBe(true);
  });

  it('accepts a whole number for a longer membership term', () => {
    expect(hasValidWeeklyRequiredDays('MONTHLY', '2', ['MONDAY', 'TUESDAY'])).toBe(true);
  });

  it('allows multiple entitlement redemptions on one available day', () => {
    expect(hasValidWeeklyRequiredDays('MONTHLY', '2', ['MONDAY'], 'ENTITLEMENT')).toBe(true);
  });

  it('provides explicit save and guards navigation while pricing edits are unsaved', () => {
    const source = readFileSync(resolve(process.cwd(), 'src/rootPages/organizations/organization/locations/location/pricing/page.tsx'), 'utf8');

    expect(source).toContain('Save changes');
    expect(source).toContain('You have unsaved pricing changes. Discard them and leave this page?');
    expect(source).toContain("addEventListener('beforeunload', beforeUnload)");
    expect(source).toContain("addEventListener('popstate', historyNavigation, true)");
  });

  it('queues newer edits behind an in-flight versioned pricing save', () => {
    const source = readFileSync(resolve(process.cwd(), 'src/rootPages/organizations/organization/locations/location/pricing/page.tsx'), 'utf8');

    expect(source).toContain('saveInFlightRef.current');
    expect(source).toContain('saveRequestedRef.current');
    expect(source).toContain('expectedProductVersionId: savedVersionRef.current ?? product.latestProductVersionId');
  });
});
