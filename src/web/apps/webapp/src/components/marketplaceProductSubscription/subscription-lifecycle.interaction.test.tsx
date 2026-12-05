import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { describe, expect, it, vi } from 'vitest';
import SubscriptionCancellationSection from './subscription-cancellation-section';
import { toMarketplaceBookingSubscriptionLifecycleDisplay } from './marketplace-booking-subscription-lifecycle';
import { getResourceAssignmentPendingMessage } from './resource-assignment-status';
import MarketplaceRefundStatusCard from '../marketplaceProductBooking/marketplace-refund-status-card';

describe('subscription lifecycle', () => {
  it('explains a scheduled cancellation without submitting an immediate cancellation', async () => {
    const immediate = vi.fn();
    const periodEnd = vi.fn();
    render(
      <SubscriptionCancellationSection
        cancelAtPeriodEnd={false}
        periodEndLabel="December 11"
        isInFlight={false}
        hasConfirmedPayment
        immediateCancellationMode={{ type: 'IMMEDIATE', name: 'Immediate' }}
        atPeriodEndCancellationMode={{ type: 'AT_PERIOD_END', name: 'Period end' }}
        onImmediateCancellationClick={immediate}
        onAtPeriodEndCancellationClick={periodEnd}
      />,
    );
    expect(screen.getByText(/December 11/)).toBeInTheDocument();
    await userEvent.click(screen.getByRole('button', { name: 'Cancel subscription at period end' }));
    expect(periodEnd).toHaveBeenCalledOnce();
    expect(immediate).not.toHaveBeenCalled();
  });

  it('does not describe a completed period-end cancellation as immediate', () => {
    const display = toMarketplaceBookingSubscriptionLifecycleDisplay({
      autoRenew: false,
      cancelAtPeriodEnd: true,
      isCancelled: true,
    });
    expect(display.renewalLabel).toBe('No further renewals');
  });

  it('shows renewal failure as a warning rather than an active renewal', () => {
    const display = toMarketplaceBookingSubscriptionLifecycleDisplay({
      autoRenew: true,
      cancelAtPeriodEnd: false,
      statusType: 'RENEWAL_FAILED',
      fallbackActiveLabel: 'Renewal failed',
    });
    expect(display.statusColor).toBe('warning');
    expect(display.renewalLabel).toBe('Renewal failed');
    expect(display.nextRenewalFallbackLabel).toBe('Not scheduled');
  });

  it('shows a failed refund as requiring follow-up', () => {
    render(
      <MarketplaceRefundStatusCard
        entityLabel="subscription"
        isCancelled
        isPaymentRequired
        paymentStatusType="CONFIRMED"
        hasInvoice
        refund={{ status: { type: 'FAILED', name: 'Failed' }, currencyToDisplay: 'USD' }}
      />,
    );
    expect(screen.getByText('Refund update needed')).toBeInTheDocument();
    expect(screen.getByText(/team needs to review/i)).toBeInTheDocument();
  });
  it('keeps an already scheduled cancellation visible and allows an immediate choice separately', () => {
    render(
      <SubscriptionCancellationSection
        cancelAtPeriodEnd
        isInFlight={false}
        hasConfirmedPayment
        immediateCancellationMode={{ type: 'IMMEDIATE', name: 'Immediate' }}
        atPeriodEndCancellationMode={null}
        onImmediateCancellationClick={vi.fn()}
        onAtPeriodEndCancellationClick={vi.fn()}
      />,
    );
    expect(screen.getByText(/already set to stop at the end/i)).toBeInTheDocument();
    expect(screen.getByRole('button', { name: /cancel subscription now instead/i })).toBeInTheDocument();
    expect(screen.queryByRole('button', { name: 'Cancel subscription at period end' })).not.toBeInTheDocument();
  });

  it('explains when resource assignment requires individual handling', () => {
    expect(getResourceAssignmentPendingMessage(true)).toMatch(/administrator.*handling/i);
    expect(getResourceAssignmentPendingMessage(false)).toMatch(/trying to assign/i);
  });

  it('shows a completed refund without presenting it as pending', () => {
    render(
      <MarketplaceRefundStatusCard
        entityLabel="subscription"
        isCancelled
        isPaymentRequired
        paymentStatusType="CONFIRMED"
        hasInvoice
        refund={{ status: { type: 'COMPLETED', name: 'Completed' }, currencyToDisplay: 'USD' }}
      />,
    );
    expect(screen.getByText('Refund completed')).toBeInTheDocument();
    expect(screen.getByText('This refund has been completed.')).toBeInTheDocument();
  });

  it('can show the refund summary separately from the timeline', () => {
    render(
      <MarketplaceRefundStatusCard
        entityLabel="subscription"
        isCancelled
        isPaymentRequired
        hasInvoice
        showTimeline={false}
        refund={{ status: { type: 'FAILED', name: 'Failed' }, currencyToDisplay: 'USD' }}
      />,
    );
    expect(screen.getByText('Refund update needed')).toBeInTheDocument();
    expect(screen.queryByText('Refund timeline')).not.toBeInTheDocument();
  });
});
