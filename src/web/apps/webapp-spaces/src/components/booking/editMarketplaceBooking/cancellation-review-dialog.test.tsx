import { fireEvent, render, screen } from '@testing-library/react';
import { describe, expect, it, vi } from 'vitest';
import CancellationReviewDialog from './cancellation-review-dialog';

const props = {
  kind: 'series' as const,
  scope: 'Cancel the full series.',
  reason: 'Customer requested cancellation',
  preview: null,
  onReasonChange: vi.fn(),
  onConfirm: vi.fn(),
  onClose: vi.fn(),
};

describe('CancellationReviewDialog', () => {
  it('prevents cancellation until the refund estimate has loaded', () => {
    const { rerender } = render(<CancellationReviewDialog {...props} previewState="loading" />);
    expect(screen.getByRole('button', { name: 'Cancel series' })).toBeDisabled();
    rerender(
      <CancellationReviewDialog
        {...props}
        previewState="ready"
        preview={{
          isRefundable: true,
          refundAmount: 50,
          refundPercentage: 50,
          currencyToDisplay: 'NZD',
        }}
      />,
    );
    expect(screen.getByText(/Estimated refund: NZD 50/)).toBeInTheDocument();
    expect(screen.getByRole('button', { name: 'Cancel series' })).toBeEnabled();
  });

  it('requires acknowledgement before proceeding without an estimate', () => {
    render(<CancellationReviewDialog {...props} previewState="unavailable" />);
    const confirm = screen.getByRole('button', { name: 'Cancel series' });
    expect(confirm).toBeDisabled();
    fireEvent.click(screen.getByRole('checkbox', { name: 'I understand the refund amount is unavailable.' }));
    expect(confirm).toBeEnabled();
    fireEvent.click(confirm);
    expect(props.onConfirm).toHaveBeenCalledOnce();
  });
});
