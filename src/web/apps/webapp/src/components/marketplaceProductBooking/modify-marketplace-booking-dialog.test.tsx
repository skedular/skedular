import { act, cleanup, render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { afterEach, describe, expect, it, vi } from 'vitest';
import dayjs from 'dayjs';
import type { modifyMarketplaceBookingDialog_query$key } from '@/queries/__generated__/modifyMarketplaceBookingDialog_query.graphql';
import ModifyMarketplaceBookingDialog from './modify-marketplace-booking-dialog';

const commitModifyMarketplaceBooking = vi.fn();
const refetchResourceSelection = vi.fn((_variables: unknown, options?: { onComplete?: (error: Error | null) => void }) => options?.onComplete?.(null));
let resourceSelection = {
  canSelectResources: true,
  maximumResourceCount: 1,
  availableResourceIds: ['resource-1', 'resource-2'],
  eligibleLocations: [{ uniqueId: 'location-1', name: 'Main office' }],
  eligibleResources: [{ resource: { id: 'resource-1', name: 'Desk one' } }, { resource: { id: 'resource-2', name: 'Desk two' } }],
};

vi.mock('react-relay', () => ({
  graphql: (strings: TemplateStringsArray) => strings.join(''),
  useMutation: () => [commitModifyMarketplaceBooking, false],
  useRefetchableFragment: () => [{ booking: { marketplaceBookingResourceSelection: resourceSelection } }, refetchResourceSelection],
}));

vi.mock('@mui/x-date-pickers/DatePicker', () => ({
  DatePicker: ({ label, onChange }: { label: string; onChange?: (value: unknown) => void }) => (
    <button aria-label={label} onClick={() => onChange?.(dayjs('2026-08-09'))}>
      {label}
    </button>
  ),
}));
vi.mock('@mui/x-date-pickers-pro/TimeRangePicker', () => ({
  TimeRangePicker: ({ onChange }: { onChange?: (value: unknown) => void }) => (
    <button aria-label="time range" onClick={() => onChange?.([dayjs('2026-08-08T11:00:00Z'), dayjs('2026-08-08T12:00:00Z')])}>
      time range
    </button>
  ),
}));

vi.mock('react-toastify', () => ({ toast: vi.fn() }));

describe('ModifyMarketplaceBookingDialog resource selection', () => {
  afterEach(() => {
    cleanup();
    vi.useRealTimers();
    refetchResourceSelection.mockReset().mockImplementation((_variables, options) => options?.onComplete?.(null));
    commitModifyMarketplaceBooking.mockReset();
  });

  it('requires a reason before updating the booking', () => {
    resourceSelection = {
      canSelectResources: false,
      maximumResourceCount: 0,
      availableResourceIds: [],
      eligibleLocations: [],
      eligibleResources: [],
    };
    render(
      <ModifyMarketplaceBookingDialog
        bookingId="booking-1"
        expectedVersion={3}
        initialFrom="2026-08-08T09:00:00.000Z"
        initialUntil="2026-08-08T10:00:00.000Z"
        rootDataRelay={{} as modifyMarketplaceBookingDialog_query$key}
        onClose={vi.fn()}
        onModified={vi.fn()}
      />,
    );

    expect(screen.getByRole('button', { name: 'Update booking' })).toBeDisabled();
  });

  it('sends the current explicit resource selection', async () => {
    const user = userEvent.setup();
    resourceSelection = {
      canSelectResources: true,
      maximumResourceCount: 1,
      availableResourceIds: ['resource-1', 'resource-2'],
      eligibleLocations: [{ uniqueId: 'location-1', name: 'Main office' }],
      eligibleResources: [{ resource: { id: 'resource-1', name: 'Desk one' } }, { resource: { id: 'resource-2', name: 'Desk two' } }],
    };
    render(
      <ModifyMarketplaceBookingDialog
        bookingId="booking-1"
        expectedVersion={3}
        initialFrom="2026-08-08T09:00:00.000Z"
        initialUntil="2026-08-08T10:00:00.000Z"
        currentResourceIds={['resource-1']}
        rootDataRelay={{} as modifyMarketplaceBookingDialog_query$key}
        onClose={vi.fn()}
        onModified={vi.fn()}
      />,
    );

    await user.type(screen.getByRole('textbox', { name: 'Reason' }), 'Customer requested a different time');
    await waitFor(() => expect(screen.getByRole('button', { name: 'Update booking' })).toBeEnabled());
    await user.click(screen.getByRole('button', { name: 'Update booking' }));

    expect(commitModifyMarketplaceBooking).toHaveBeenCalledWith(
      expect.objectContaining({
        variables: expect.objectContaining({
          input: expect.objectContaining({ resourceIds: ['resource-1'] }),
        }),
      }),
    );
  });

  it('does not render a picker when resource selection is unavailable', () => {
    resourceSelection = {
      canSelectResources: false,
      maximumResourceCount: 0,
      availableResourceIds: [],
      eligibleLocations: [],
      eligibleResources: [],
    };
    render(
      <ModifyMarketplaceBookingDialog
        bookingId="booking-1"
        expectedVersion={3}
        initialFrom="2026-08-08T09:00:00.000Z"
        initialUntil="2026-08-08T10:00:00.000Z"
        rootDataRelay={{} as modifyMarketplaceBookingDialog_query$key}
        onClose={vi.fn()}
        onModified={vi.fn()}
      />,
    );

    expect(screen.queryByText(/Resources \(/)).not.toBeInTheDocument();
  });

  it('refetches resource availability when the date and time range change', async () => {
    const user = userEvent.setup();
    resourceSelection = {
      canSelectResources: true,
      maximumResourceCount: 1,
      availableResourceIds: ['resource-1'],
      eligibleLocations: [{ uniqueId: 'location-1', name: 'Main office' }],
      eligibleResources: [{ resource: { id: 'resource-1', name: 'Desk one' } }],
    };
    render(
      <ModifyMarketplaceBookingDialog
        bookingId="booking-1"
        expectedVersion={3}
        initialFrom="2026-08-08T09:00:00.000Z"
        initialUntil="2026-08-08T10:00:00.000Z"
        currentLocationId="location-1"
        currentResourceIds={['resource-1']}
        rootDataRelay={{} as modifyMarketplaceBookingDialog_query$key}
        onClose={vi.fn()}
        onModified={vi.fn()}
      />,
    );
    refetchResourceSelection.mockClear();
    await user.click(screen.getByRole('button', { name: 'Date' }));
    await user.click(screen.getByRole('button', { name: 'time range' }));
    expect(refetchResourceSelection).toHaveBeenCalledWith(
      expect.objectContaining({
        bookingId: 'booking-1',
        from: expect.any(String),
        until: expect.any(String),
        locationId: 'location-1',
      }),
      expect.objectContaining({ fetchPolicy: 'store-and-network', onComplete: expect.any(Function) }),
    );
  });

  it('allows retry after availability refresh fails', async () => {
    const user = userEvent.setup();
    resourceSelection = {
      canSelectResources: true,
      maximumResourceCount: 1,
      availableResourceIds: ['resource-1'],
      eligibleLocations: [{ uniqueId: 'location-1', name: 'Main office' }],
      eligibleResources: [{ resource: { id: 'resource-1', name: 'Desk one' } }],
    };
    refetchResourceSelection.mockImplementationOnce((_variables, options) => options?.onComplete?.(new Error('network error')));
    render(
      <ModifyMarketplaceBookingDialog
        bookingId="booking-1"
        expectedVersion={3}
        initialFrom="2026-08-08T09:00:00.000Z"
        initialUntil="2026-08-08T10:00:00.000Z"
        currentResourceIds={['resource-1']}
        rootDataRelay={{} as modifyMarketplaceBookingDialog_query$key}
        onClose={vi.fn()}
        onModified={vi.fn()}
      />,
    );

    expect(await screen.findByText(/Could not refresh availability/)).toBeInTheDocument();
    await user.type(screen.getByRole('textbox', { name: 'Reason' }), 'Customer requested a different time');
    expect(screen.getByRole('button', { name: 'Update booking' })).toBeDisabled();
    await user.click(screen.getByRole('button', { name: 'Retry' }));
    await waitFor(() => expect(screen.queryByText(/Could not refresh availability/)).not.toBeInTheDocument());
    expect(screen.getByRole('button', { name: 'Update booking' })).toBeEnabled();
  });

  it('requires a new successful check when the booking selection changes', async () => {
    const user = userEvent.setup();
    resourceSelection = {
      canSelectResources: true,
      maximumResourceCount: 1,
      availableResourceIds: ['resource-1'],
      eligibleLocations: [{ uniqueId: 'location-1', name: 'Main office' }],
      eligibleResources: [{ resource: { id: 'resource-1', name: 'Desk one' } }],
    };
    refetchResourceSelection
      .mockImplementationOnce((_variables, options) => options?.onComplete?.(null))
      .mockImplementationOnce(() => undefined)
      .mockImplementationOnce((_variables, options) => options?.onComplete?.(null));
    render(
      <ModifyMarketplaceBookingDialog
        bookingId="booking-1"
        expectedVersion={3}
        initialFrom="2026-08-08T09:00:00.000Z"
        initialUntil="2026-08-08T10:00:00.000Z"
        currentLocationId="location-1"
        currentResourceIds={['resource-1']}
        rootDataRelay={{} as modifyMarketplaceBookingDialog_query$key}
        onClose={vi.fn()}
        onModified={vi.fn()}
      />,
    );
    await user.type(screen.getByRole('textbox', { name: 'Reason' }), 'Customer requested a different time');
    await waitFor(() => expect(screen.getByRole('button', { name: 'Update booking' })).toBeEnabled());

    await user.click(screen.getByRole('button', { name: 'Date' }));
    expect(screen.getByRole('button', { name: 'Update booking' })).toBeDisabled();
    expect(screen.getByText('Checking availability…')).toBeInTheDocument();

    const latestRequest = refetchResourceSelection.mock.calls.at(-1);
    latestRequest?.[1]?.onComplete?.(null);
    await waitFor(() => expect(screen.getByRole('button', { name: 'Update booking' })).toBeEnabled());
  });

  it('offers retry after the availability request times out', async () => {
    vi.useFakeTimers({ shouldAdvanceTime: true });
    const user = userEvent.setup({ advanceTimers: vi.advanceTimersByTime });
    refetchResourceSelection.mockImplementation(() => undefined);
    resourceSelection = {
      canSelectResources: true,
      maximumResourceCount: 1,
      availableResourceIds: ['resource-1'],
      eligibleLocations: [{ uniqueId: 'location-1', name: 'Main office' }],
      eligibleResources: [{ resource: { id: 'resource-1', name: 'Desk one' } }],
    };
    render(
      <ModifyMarketplaceBookingDialog
        page
        bookingId="booking-1"
        expectedVersion={3}
        initialFrom="2026-08-08T09:00:00.000Z"
        initialUntil="2026-08-08T10:00:00.000Z"
        rootDataRelay={{} as modifyMarketplaceBookingDialog_query$key}
        onClose={vi.fn()}
        onModified={vi.fn()}
      />,
    );
    await act(async () => {
      await vi.advanceTimersByTimeAsync(15000);
    });
    expect(screen.getByRole('button', { name: 'Retry' })).toBeInTheDocument();
    await user.type(screen.getByRole('textbox', { name: 'Reason' }), 'Customer requested a different time');
    expect(screen.getByRole('button', { name: 'Update booking' })).toBeDisabled();
  });

  it('shows schedule changes and protects the draft when canceling', async () => {
    const user = userEvent.setup();
    const onClose = vi.fn();
    const confirm = vi.spyOn(window, 'confirm').mockReturnValue(false);
    resourceSelection = { canSelectResources: false, maximumResourceCount: 0, availableResourceIds: [], eligibleLocations: [], eligibleResources: [] };
    render(
      <ModifyMarketplaceBookingDialog
        page
        bookingId="booking-1"
        expectedVersion={3}
        initialFrom="2026-08-08T09:00:00.000Z"
        initialUntil="2026-08-08T10:00:00.000Z"
        rootDataRelay={{} as modifyMarketplaceBookingDialog_query$key}
        onClose={onClose}
        onModified={vi.fn()}
      />,
    );
    await user.click(screen.getByRole('button', { name: 'Date' }));
    expect(screen.getByLabelText('Review changes')).toHaveTextContent('Aug 8, 2026');
    expect(screen.getByLabelText('Review changes')).toHaveTextContent('Aug 9, 2026');
    await user.click(screen.getByRole('button', { name: 'Cancel' }));
    expect(confirm).toHaveBeenCalled();
    expect(onClose).not.toHaveBeenCalled();
    confirm.mockRestore();
  });
});
