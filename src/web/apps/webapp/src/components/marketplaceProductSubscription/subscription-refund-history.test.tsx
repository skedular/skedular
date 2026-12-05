import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { describe, expect, it } from 'vitest';
import SubscriptionRefundHistory from './subscription-refund-history';

describe('subscription refund history', () => {
  it('is absent when there is no refund', () => {
    render(<SubscriptionRefundHistory refund={null} />);
    expect(screen.queryByRole('button', { name: 'Refund history' })).not.toBeInTheDocument();
  });

  it('shows recorded events when expanded', async () => {
    render(
      <SubscriptionRefundHistory
        refund={{
          status: { type: 'COMPLETED', name: 'Completed' },
          currencyToDisplay: 'USD',
          events: [{ id: 'event-1', eventType: { type: 'COMPLETED', name: 'Completed' }, currencyToDisplay: 'USD' }],
        }}
      />,
    );
    await userEvent.click(screen.getByRole('button', { name: 'Refund history' }));
    expect(screen.getByText('Refund completed.')).toBeVisible();
  });

  it('explains when a refund has no recorded events', async () => {
    render(<SubscriptionRefundHistory refund={{ status: { type: 'FAILED', name: 'Failed' }, currencyToDisplay: 'USD', events: [] }} />);
    await userEvent.click(screen.getByRole('button', { name: 'Refund history' }));
    expect(screen.getByText('No refund timeline events are available yet.')).toBeVisible();
  });
});
