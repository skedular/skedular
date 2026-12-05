import { fireEvent, render, screen } from '@testing-library/react';
import { describe, expect, it, vi } from 'vitest';
import dayjs from 'dayjs';
import utc from 'dayjs/plugin/utc';
import MarketplaceBookingModificationForm from './marketplace-booking-modification-form';

dayjs.extend(utc);

vi.mock('@mui/x-date-pickers/DatePicker', () => ({
  DatePicker: ({ label, onChange }: { label: string; onChange: (value: dayjs.Dayjs | null) => void }) => (
    <input aria-label={label} onChange={(event) => onChange(dayjs(event.target.value))} />
  ),
}));
vi.mock('@mui/x-date-pickers/TimePicker', () => ({ TimePicker: ({ label }: { label: string }) => <input aria-label={label} /> }));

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
  it('displays the booking in its location time zone', () => {
    render(<MarketplaceBookingModificationForm {...baseProps} initialTimezone="Pacific/Auckland" requireLocationTimezone />);
    expect(screen.getByText(/9:00 PM – 10:00 PM/)).toBeInTheDocument();
  });

  it('does not submit without a valid location time zone', () => {
    const onSubmit = vi.fn();
    render(<MarketplaceBookingModificationForm {...baseProps} requireLocationTimezone onSubmit={onSubmit} />);
    fireEvent.click(screen.getByRole('button', { name: 'Update booking' }));
    expect(screen.getAllByText(/Set the location time zone/).length).toBeGreaterThan(0);
    expect(onSubmit).not.toHaveBeenCalled();
  });

  it('renders the operator/customer shared modification foundation with required reason', () => {
    render(<MarketplaceBookingModificationForm {...baseProps} />);
    expect(screen.getByText('Modify booking')).toBeInTheDocument();
    expect(screen.getByRole('textbox', { name: 'Message to the customer' })).toBeRequired();
    fireEvent.click(screen.getByRole('button', { name: 'Update booking' }));
    expect(screen.getAllByText(/Enter a message to the customer/).length).toBeGreaterThan(0);
    expect(baseProps.onSubmit).not.toHaveBeenCalled();
  });

  it('replaces stale server errors with current validation and clears errors after correction', () => {
    render(<MarketplaceBookingModificationForm {...baseProps} error="Resource conflict" />);
    expect(screen.getByText('Resource conflict')).toBeInTheDocument();
    fireEvent.click(screen.getByRole('button', { name: 'Update booking' }));
    expect(screen.getAllByText(/Enter a message to the customer/).length).toBeGreaterThan(0);
    expect(screen.queryByText('Resource conflict')).not.toBeInTheDocument();
    fireEvent.change(screen.getByRole('textbox', { name: 'Message to the customer' }), { target: { value: 'Rescheduled' } });
    expect(screen.queryByText('Enter a message to the customer.')).not.toBeInTheDocument();
  });

  it('keeps the customer notice visible and focuses the missing reason', () => {
    render(<MarketplaceBookingModificationForm {...baseProps} />);
    fireEvent.click(screen.getByRole('button', { name: 'Update booking' }));
    expect(screen.getByRole('alert')).toHaveFocus();
    expect(screen.getByText(/Tell the customer why/)).toBeInTheDocument();
  });

  it('keeps resource changes as an unsaved draft until update', () => {
    const onSubmit = vi.fn();
    render(<MarketplaceBookingModificationForm {...baseProps} onSubmit={onSubmit} resources={[...baseProps.resources, { id: 'resource-2', name: 'Desk 2', available: true }]} />);
    fireEvent.mouseDown(screen.getByRole('combobox', { name: 'Resource' }));
    fireEvent.click(screen.getByRole('option', { name: 'Desk 2 (available)' }));
    expect(screen.getByText(/Resource: Desk 1 → Desk 2/)).toBeInTheDocument();
    expect(screen.getByText('These changes are not saved. Select Update booking to apply them.')).toBeInTheDocument();
    expect(onSubmit).not.toHaveBeenCalled();
  });

  it('preserves the end date for an overnight resource change', () => {
    const onSubmit = vi.fn();
    render(
      <MarketplaceBookingModificationForm
        {...baseProps}
        initialTimezone="Pacific/Auckland"
        requireLocationTimezone
        initialFrom="2026-08-08T11:30:00.000Z"
        initialUntil="2026-08-08T12:30:00.000Z"
        onSubmit={onSubmit}
        resources={[...baseProps.resources, { id: 'resource-2', name: 'Desk 2', available: true }]}
      />,
    );
    fireEvent.mouseDown(screen.getByRole('combobox', { name: 'Resource' }));
    fireEvent.click(screen.getByRole('option', { name: 'Desk 2 (available)' }));
    fireEvent.change(screen.getByRole('textbox', { name: 'Message to the customer' }), { target: { value: 'Moved' } });
    fireEvent.click(screen.getByRole('button', { name: 'Update booking' }));
    expect(onSubmit).toHaveBeenCalledWith(expect.objectContaining({ from: '2026-08-08T11:30:00.000Z', until: '2026-08-08T12:30:00.000Z' }));
  });

  it('allows changing the date when existing resources are not selectable', () => {
    const onSubmit = vi.fn();
    render(<MarketplaceBookingModificationForm {...baseProps} canSelectResources={false} resources={[]} initialTimezone="Pacific/Auckland" onSubmit={onSubmit} />);
    fireEvent.change(screen.getByLabelText('Start date'), { target: { value: '2026-08-09' } });
    fireEvent.change(screen.getByRole('textbox', { name: 'Message to the customer' }), { target: { value: 'Moved' } });
    fireEvent.click(screen.getByRole('button', { name: 'Update booking' }));
    expect(onSubmit).toHaveBeenCalledWith(expect.objectContaining({ resourceIds: ['resource-1'] }));
  });

  it('protects unsaved changes when navigating by link', () => {
    const confirm = vi.spyOn(window, 'confirm').mockReturnValue(false);
    const link = document.createElement('a');
    link.href = '/another-page';
    document.body.appendChild(link);
    render(<MarketplaceBookingModificationForm {...baseProps} />);
    fireEvent.change(screen.getByRole('textbox', { name: 'Message to the customer' }), { target: { value: 'Unsaved' } });
    fireEvent.click(link);
    expect(confirm).toHaveBeenCalled();
    expect(screen.getByRole('textbox', { name: 'Message to the customer' })).toHaveValue('Unsaved');
    link.remove();
    confirm.mockRestore();
  });

  it('protects unsaved changes when using browser history', () => {
    const confirm = vi.spyOn(window, 'confirm').mockReturnValue(false);
    const pushState = vi.spyOn(window.history, 'pushState');
    render(<MarketplaceBookingModificationForm {...baseProps} />);
    fireEvent.change(screen.getByRole('textbox', { name: 'Message to the customer' }), { target: { value: 'Unsaved' } });
    fireEvent.popState(window);
    expect(confirm).toHaveBeenCalled();
    expect(pushState).toHaveBeenCalled();
    expect(screen.getByRole('textbox', { name: 'Message to the customer' })).toHaveValue('Unsaved');
    confirm.mockRestore();
    pushState.mockRestore();
  });

  it('keeps update enabled while a save is in progress without submitting again', () => {
    const onSubmit = vi.fn();
    render(<MarketplaceBookingModificationForm {...baseProps} isSubmitting onSubmit={onSubmit} />);
    const update = screen.getByRole('button', { name: 'Update booking' });
    expect(update).toBeEnabled();
    fireEvent.click(update);
    expect(screen.getByText('The booking update is in progress.')).toBeInTheDocument();
    expect(onSubmit).not.toHaveBeenCalled();
  });

  it('prevents updates while availability is unavailable', () => {
    render(<MarketplaceBookingModificationForm {...baseProps} availabilityFailed />);
    expect(screen.getByRole('button', { name: 'Update booking' })).toBeEnabled();
    expect(screen.getByText(/Availability could not be checked/)).toBeInTheDocument();
  });

  it('does not submit a reason without changing the booking', () => {
    const onSubmit = vi.fn();
    render(<MarketplaceBookingModificationForm {...baseProps} onSubmit={onSubmit} />);
    fireEvent.change(screen.getByRole('textbox', { name: 'Message to the customer' }), { target: { value: 'Requested' } });
    fireEvent.click(screen.getByRole('button', { name: 'Update booking' }));
    expect(screen.getByText(/Change the date, time, location, or resource/)).toBeInTheDocument();
    expect(onSubmit).not.toHaveBeenCalled();
  });

  it('shows the resource entitlement limit', () => {
    render(<MarketplaceBookingModificationForm {...baseProps} maximumResourceCount={2} />);
    expect(screen.getByText('Resources (1/2)')).toBeInTheDocument();
    expect(screen.getByText('Select up to 2 resources.')).toBeInTheDocument();
  });
  it('removes a legacy draft and does not persist edits', () => {
    const legacyDraftKey = 'test-booking-draft';
    sessionStorage.setItem(legacyDraftKey, JSON.stringify({ reason: 'Old draft', allDay: false, resourceIds: [] }));
    const { unmount } = render(<MarketplaceBookingModificationForm {...baseProps} legacyDraftKey={legacyDraftKey} />);
    expect(sessionStorage.getItem(legacyDraftKey)).toBeNull();
    expect(screen.getByRole('textbox', { name: 'Message to the customer' })).toHaveValue('');
    fireEvent.change(screen.getByRole('textbox', { name: 'Message to the customer' }), { target: { value: 'Unsaved change' } });
    expect(sessionStorage.getItem(legacyDraftKey)).toBeNull();
    unmount();
    render(<MarketplaceBookingModificationForm {...baseProps} legacyDraftKey={legacyDraftKey} />);
    expect(screen.getByRole('textbox', { name: 'Message to the customer' })).toHaveValue('');
  });
});
