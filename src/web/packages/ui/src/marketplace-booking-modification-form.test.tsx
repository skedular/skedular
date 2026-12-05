import { fireEvent, render, screen } from '@testing-library/react';
import { describe, expect, it, vi } from 'vitest';
import dayjs from 'dayjs';
import utc from 'dayjs/plugin/utc';
import MarketplaceBookingModificationForm from './marketplace-booking-modification-form';

dayjs.extend(utc);

vi.mock('@mui/x-date-pickers/DatePicker', () => ({ DatePicker: ({ label }: { label: string }) => <input aria-label={label} /> }));
vi.mock('@mui/x-date-pickers-pro/TimeRangePicker', () => ({ TimeRangePicker: () => <input aria-label="Time range" /> }));

const baseProps = {
  initialFrom: '2026-08-08T09:00:00.000Z',
  initialUntil: '2026-08-08T10:00:00.000Z',
  currentResourceIds: ['resource-1'],
  currentResources: [{ id: 'resource-1', name: 'Desk 1' }],
  currentLocationId: 'location-1',
  locations: [{ id: 'location-1', name: 'Main office' }],
  resources: [{ id: 'resource-1', name: 'Desk 1', available: true }],
  canSelectResources: true,
  maximumResourceCount: 1,
  isSubmitting: false,
  onSubmit: vi.fn(),
  onCancel: vi.fn(),
};

describe('MarketplaceBookingModificationForm', () => {
  it('preserves an overnight booking end date when modifying resources', () => {
    const onSubmit = vi.fn();
    render(
      <MarketplaceBookingModificationForm
        {...baseProps}
        initialFrom="2026-08-08T11:30:00.000Z"
        initialUntil="2026-08-08T12:30:00.000Z"
        initialTimezone="Pacific/Auckland"
        onSubmit={onSubmit}
      />,
    );

    fireEvent.change(screen.getByRole('textbox', { name: 'Reason' }), { target: { value: 'Resource change' } });
    fireEvent.click(screen.getByRole('button', { name: 'Update booking' }));

    expect(onSubmit).toHaveBeenCalledWith(
      expect.objectContaining({
        from: '2026-08-08T11:30:00.000Z',
        until: '2026-08-08T12:30:00.000Z',
      }),
    );
  });

  it('renders the operator/customer shared modification foundation with required reason', () => {
    render(<MarketplaceBookingModificationForm {...baseProps} />);
    expect(screen.getByText('Modify booking')).toBeInTheDocument();
    expect(screen.getByRole('textbox', { name: 'Reason' })).toBeRequired();
    fireEvent.click(screen.getByRole('button', { name: 'Update booking' }));
    expect(screen.getByText('Enter a reason for the change.')).toBeInTheDocument();
    expect(baseProps.onSubmit).not.toHaveBeenCalled();
  });

  it('replaces stale server errors with current validation and clears errors after correction', () => {
    render(<MarketplaceBookingModificationForm {...baseProps} error="Resource conflict" />);
    expect(screen.getByText('Resource conflict')).toBeInTheDocument();
    fireEvent.click(screen.getByRole('button', { name: 'Update booking' }));
    expect(screen.getByText('Provide a reason for this booking change.')).toBeInTheDocument();
    expect(screen.queryByText('Resource conflict')).not.toBeInTheDocument();
    fireEvent.change(screen.getByRole('textbox', { name: 'Reason' }), { target: { value: 'Rescheduled' } });
    expect(screen.queryByText('Provide a reason for this booking change.')).not.toBeInTheDocument();
  });

  it('shows the resource entitlement limit', () => {
    render(<MarketplaceBookingModificationForm {...baseProps} maximumResourceCount={2} />);
    expect(screen.getByText('Resources (1/2)')).toBeInTheDocument();
    expect(screen.getByText('Select up to 2 resources.')).toBeInTheDocument();
  });
  it('restores an unsaved draft after navigation and removes it when discarded', () => {
    const draftKey = 'test-booking-draft';
    sessionStorage.removeItem(draftKey);
    const { unmount } = render(<MarketplaceBookingModificationForm {...baseProps} draftKey={draftKey} />);
    fireEvent.change(screen.getByRole('textbox', { name: 'Reason' }), { target: { value: 'Customer requested a change' } });
    unmount();

    render(<MarketplaceBookingModificationForm {...baseProps} draftKey={draftKey} />);
    expect(screen.getByRole('textbox', { name: 'Reason' })).toHaveValue('Customer requested a change');
    expect(screen.getByText('Your unsaved changes were restored from this browser session.')).toBeInTheDocument();
    fireEvent.click(screen.getByRole('button', { name: 'Cancel' }));
    fireEvent.click(screen.getByRole('button', { name: 'Discard changes' }));
    expect(sessionStorage.getItem(draftKey)).toBeNull();
  });
});
