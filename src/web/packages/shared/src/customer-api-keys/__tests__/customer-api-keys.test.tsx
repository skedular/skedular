import { fireEvent, render, screen, waitFor } from '@testing-library/react';
import type { Dayjs } from 'dayjs';
import type { ComponentProps } from 'react';
import { describe, expect, it, vi } from 'vitest';
import { DatePickerLocalizationProvider } from '../../providers';
import { CustomerApiKeys } from '../customer-api-keys';

vi.mock('@mui/x-date-pickers/DateTimePicker', async () => {
  const { default: dayjs } = await import('dayjs');
  const { default: TextField } = await import('@mui/material/TextField');

  return {
    DateTimePicker: ({ label, value, onChange }: { label: string; value: Dayjs | null; onChange: (value: Dayjs | null) => void }) => (
      <TextField label={label} value={value?.toISOString() ?? ''} onChange={(event) => onChange(event.target.value ? dayjs(event.target.value) : null)} />
    ),
  };
});

const renderCustomerApiKeys = (props: ComponentProps<typeof CustomerApiKeys>) =>
  render(
    <DatePickerLocalizationProvider>
      <CustomerApiKeys {...props} />
    </DatePickerLocalizationProvider>,
  );

describe('CustomerApiKeys', () => {
  it('shows a newly created secret once and removes it when dismissed', async () => {
    const onCreate = vi.fn().mockResolvedValue({
      key: {
        id: 'key-1',
        label: 'Reporting',
        createdAt: '2026-12-06T00:00:00Z',
        expiresAt: null,
        revokedAt: null,
      },
      secret: 'skedular-test-secret',
    });
    const onRevoke = vi.fn();

    renderCustomerApiKeys({ keys: [], onCreate, onRevoke });
    fireEvent.change(screen.getByLabelText('Key label'), { target: { value: 'Reporting' } });
    fireEvent.click(screen.getByRole('button', { name: 'Create key' }));

    expect(await screen.findByText('Copy your API key')).toBeInTheDocument();
    expect(screen.getByLabelText('API key')).toHaveValue('skedular-test-secret');
    fireEvent.click(screen.getByRole('button', { name: 'Done' }));

    await waitFor(() => expect(screen.queryByText('Copy your API key')).not.toBeInTheDocument());
    expect(screen.queryByDisplayValue('skedular-test-secret')).not.toBeInTheDocument();
    expect(onCreate).toHaveBeenCalledWith('Reporting', null);
  });

  it('allows retry after a create request fails', async () => {
    const onCreate = vi
      .fn()
      .mockRejectedValueOnce(new Error('temporary failure'))
      .mockResolvedValueOnce({
        key: {
          id: 'key-2',
          label: 'Retry',
          createdAt: '2026-12-06T00:00:00Z',
          expiresAt: null,
          revokedAt: null,
        },
        secret: 'retry-secret',
      });

    renderCustomerApiKeys({ keys: [], onCreate, onRevoke: vi.fn() });
    fireEvent.change(screen.getByLabelText('Key label'), { target: { value: 'Retry' } });
    fireEvent.click(screen.getByRole('button', { name: 'Create key' }));

    expect(await screen.findByText('The API key could not be created. Try again.')).toBeInTheDocument();
    fireEvent.click(screen.getByRole('button', { name: 'Create key' }));

    expect(await screen.findByLabelText('API key')).toHaveValue('retry-secret');
    expect(onCreate).toHaveBeenCalledTimes(2);
  });

  it('sends the selected expiration and exposes the label length limit', async () => {
    const onCreate = vi.fn().mockResolvedValue({
      key: {
        id: 'key-3',
        label: 'Scheduled',
        createdAt: '2026-12-06T00:00:00Z',
        expiresAt: '2027-01-01T00:00:00.000Z',
        revokedAt: null,
      },
      secret: 'scheduled-secret',
    });

    renderCustomerApiKeys({ keys: [], onCreate, onRevoke: vi.fn() });
    const label = screen.getByLabelText('Key label');
    expect(label).toHaveAttribute('maxlength', '100');
    fireEvent.change(label, { target: { value: 'Scheduled' } });
    fireEvent.change(screen.getByLabelText('Expires at (optional)'), { target: { value: '2027-01-01T13:00' } });
    fireEvent.click(screen.getByRole('button', { name: 'Create key' }));

    await waitFor(() => expect(onCreate).toHaveBeenCalled());
    expect(onCreate.mock.calls[0][0]).toBe('Scheduled');
    expect(onCreate.mock.calls[0][1]).toBe(new Date('2027-01-01T13:00').toISOString());
  });

  it('revokes an active key through an accessible control and reports retryable errors', async () => {
    const key = {
      id: 'key-4',
      label: 'Automation',
      createdAt: '2026-12-06T00:00:00Z',
      expiresAt: null,
      revokedAt: null,
    };
    const onRevoke = vi
      .fn()
      .mockRejectedValueOnce(new Error('temporary failure'))
      .mockResolvedValueOnce({ ...key, revokedAt: '2026-12-06T01:00:00Z' });

    renderCustomerApiKeys({ keys: [key], onCreate: vi.fn(), onRevoke });
    const revokeButton = screen.getByRole('button', { name: 'Revoke' });
    expect(revokeButton).toBeEnabled();
    fireEvent.click(revokeButton);

    expect(await screen.findByText('The API key could not be revoked. Try again.')).toBeInTheDocument();
    fireEvent.click(screen.getByRole('button', { name: 'Revoke' }));

    await waitFor(() => expect(onRevoke).toHaveBeenCalledTimes(2));
    expect(onRevoke).toHaveBeenNthCalledWith(1, key.id);
    expect(onRevoke).toHaveBeenNthCalledWith(2, key.id);
  });
});
