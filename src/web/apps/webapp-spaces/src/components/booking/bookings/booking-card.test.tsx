import { render, screen } from '@testing-library/react';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import BookingCard from './booking-card';

const pushMock = vi.fn();
const useFragmentMock = vi.fn();
let lastMenuOptions: Array<{ id: string; label: string }> = [];

const queryFragmentData = {
  me: {
    id: 'customer-1',
    name: 'Sam Carter',
    givenName: 'Sam',
    middleName: null,
    familyName: 'Carter',
    photoUrl: null,
  },
  organizationBookingPermissions: {
    canModifyPaymentMethod: true,
  },
  paymentStatuses: [
    { type: 'CONFIRMED', name: 'Confirmed' },
    { type: 'REJECTED', name: 'Rejected' },
    { type: 'NO_PAYMENT_REQUIRED', name: 'No payment required' },
  ],
};

const bookingFragmentData = {
  id: 'booking-1',
  from: '2026-04-12T09:00:00.000Z',
  until: '2026-04-12T11:00:00.000Z',
  notes: 'Needs projector access',
  category: { category: 'PRIVATE', name: 'Private' },
  channel: { channel: 'MARKETPLACE', name: 'Marketplace' },
  involvedCustomers: [
    {
      id: 'customer-1',
      givenName: 'Sam',
      middleName: null,
      familyName: 'Carter',
      name: 'Sam Carter',
      photoUrl: null,
    },
    {
      id: 'customer-2',
      givenName: 'Alex',
      middleName: null,
      familyName: 'Ng',
      name: 'Alex Ng',
      photoUrl: null,
    },
  ],
  involvedOrganizations: [{ id: 'organization-1' }],
  involvedLocations: [{ uniqueId: 'location-1', name: 'HQ Level 3' }],
  involvedTeams: [],
  bookingResources: [
    {
      resource: {
        id: 'resource-1',
        name: 'Desk A1',
        color: '#123456',
        customTags: [{ id: 'tag-1', name: 'Monitor', color: '#ff00ff' }],
        zones: [{ id: 'zone-1', name: 'North Wing', color: '#00ffaa' }],
      },
    },
  ],
  marketplaceBooking: {
    id: 'marketplace-booking-1',
    isPaymentRequired: true,
    paymentStatus: { type: 'CONFIRMED', name: 'Confirmed' },
    invoiceUrl: 'https://example.com/invoice.pdf',
    refund: null,
  },
  recurringBooking: {
    id: 'recurring-booking-1',
    startDate: '2026-04-01T09:00:00.000Z',
    endDate: '2026-06-30T11:00:00.000Z',
    frequency: { name: 'Weekly' },
    marketplaceBooking: null,
  },
};

vi.mock('next/navigation', () => ({
  useRouter: () => ({ push: pushMock }),
}));

vi.mock('next/link', () => ({
  default: ({ children, href, ...props }: React.AnchorHTMLAttributes<HTMLAnchorElement>) => (
    <a href={typeof href === 'string' ? href : '#'} {...props}>
      {children}
    </a>
  ),
}));

vi.mock(import('@skedular/shared'), async (importOriginal) => {
  const actual = await importOriginal();

  return {
    ...actual,
    useIntegratedPlatform: () => ({ integratedPlatform: 'web' }),
  };
});

vi.mock('@/components/links', () => ({
  getOrganizationBookingBaseLink: () => '/bookings/booking-1',
  getOrganizationSubscriptionBaseLink: () => '/subscriptions/subscription-1',
}));

vi.mock('@/components/moreActionsMenu', () => ({
  MoreActionsMenu: ({ options }: { options: Array<{ id: string; label: string }> }) => {
    lastMenuOptions = options;
    return null;
  },
  moreActionsMenuAllOptions: {
    ViewInvoice: { id: 'ViewInvoice', label: 'View invoice' },
    ViewSubscription: { id: 'ViewSubscription', label: 'Subscription details' },
    ViewEntitlement: { id: 'ViewEntitlement', label: 'Entitlement details' },
    EditBooking: { id: 'EditBooking', label: 'Edit Booking' },
    EditRecurringBooking: {
      id: 'EditRecurringBooking',
      label: 'Edit recurring booking',
    },
    DeleteBooking: { id: 'DeleteBooking', label: 'Delete Booking' },
    DeleteRecurringBooking: {
      id: 'DeleteRecurringBooking',
      label: 'Remove recurring series',
    },
    ConfirmBookingPayment: {
      id: 'ConfirmBookingPayment',
      label: 'Confirm Booking Payment',
    },
    RejectBookingPayment: {
      id: 'RejectBookingPayment',
      label: 'Reject Booking Payment',
    },
    MakeBookingPaymentNotRequired: {
      id: 'MakeBookingPaymentNotRequired',
      label: 'Make Booking Payment Not Required',
    },
  },
  MoreActionsMenuOptionType: {
    ViewInvoice: 'ViewInvoice',
    ViewSubscription: 'ViewSubscription',
    ViewEntitlement: 'ViewEntitlement',
    EditBooking: 'EditBooking',
    EditRecurringBooking: 'EditRecurringBooking',
    DeleteBooking: 'DeleteBooking',
    DeleteRecurringBooking: 'DeleteRecurringBooking',
    ConfirmBookingPayment: 'ConfirmBookingPayment',
    RejectBookingPayment: 'RejectBookingPayment',
    MakeBookingPaymentNotRequired: 'MakeBookingPaymentNotRequired',
  },
}));

vi.mock('@/components/icons', () => ({
  CalendarIcon: () => <span>calendar-icon</span>,
  EllipseMenuIcon: () => <span>menu</span>,
  JoinIcon: () => <span>join-icon</span>,
  NotesIcon: () => <span>notes-icon</span>,
  PaymentStatusIcon: () => <span>payment-icon</span>,
  PdfIcon: () => <span>pdf-icon</span>,
}));

vi.mock('@/components/resource', () => ({
  Resources: ({ resources }: { resources: Array<{ name: string }> }) => <div>{resources.map((item) => item.name).join(', ')}</div>,
}));

vi.mock('@/components/customTag', () => ({
  CustomTags: ({ customTags }: { customTags: Array<{ name: string }> }) => <div>{customTags.map((item) => item.name).join(', ')}</div>,
}));

vi.mock('@/components/zone', () => ({
  Zones: ({ zones }: { zones: Array<{ name: string }> }) => <div>{zones.map((item) => item.name).join(', ')}</div>,
}));

vi.mock('@/components/marketplaceRefund/marketplace-refund-admin-panel', () => ({
  default: () => <div>Refund panel</div>,
}));

vi.mock('react-relay', () => ({
  graphql: (value: TemplateStringsArray) => value[0],
  useFragment: (...args: unknown[]) => useFragmentMock(...args),
  useMutation: () => [vi.fn()],
}));

describe('BookingCard', () => {
  beforeEach(() => {
    useFragmentMock.mockReset();
    pushMock.mockReset();
    lastMenuOptions = [];
    useFragmentMock.mockImplementation((query: string) => {
      if (query.includes('fragment bookingCard_query')) {
        return queryFragmentData;
      }

      return bookingFragmentData;
    });
  });

  it('renders the compact organization booking card layout', () => {
    render(
      <BookingCard
        rootDataRelay={{} as never}
        bookingDetailsRelay={{} as never}
        organizationCustomDomain="acme"
        connectionIds={[]}
        canJoinBooking
        recurringMarketplaceSubscriptionIds={{}}
      />,
    );

    expect(screen.getByText('HQ Level 3')).toBeInTheDocument();
    expect(screen.getByText('Confirmed')).toBeInTheDocument();
    expect(screen.getByText('Recurring')).toBeInTheDocument();
    expect(screen.queryByText('People')).not.toBeInTheDocument();
    expect(screen.queryByText('Booking details')).not.toBeInTheDocument();
    expect(screen.getByText('Sam Carter, Alex Ng')).toBeInTheDocument();
    expect(screen.getByText('Desk A1 · Zones: North Wing')).toBeInTheDocument();
    expect(screen.queryByText('Monitor')).not.toBeInTheDocument();
    expect(screen.getByText('Needs projector access')).toBeInTheDocument();
    expect(lastMenuOptions.map((item) => item.label)).toContain('View invoice');
    expect(screen.getByRole('link', { name: 'HQ Level 3 · Zones: North Wing' })).toHaveAttribute('href', '/bookings/booking-1');
    expect(screen.queryByText('Weekly recurring booking')).not.toBeInTheDocument();
    expect(screen.queryByText('Recurring booking')).not.toBeInTheDocument();
    expect(screen.queryByText('Open booking')).not.toBeInTheDocument();
  });

  it('offers occurrence and series edit and delete actions for private recurring bookings', () => {
    useFragmentMock.mockImplementation((query: string) => {
      if (query.includes('fragment bookingCard_query')) {
        return queryFragmentData;
      }

      return {
        ...bookingFragmentData,
        channel: { channel: 'PRIVATE', name: 'Private' },
        marketplaceBooking: null,
      };
    });

    render(
      <BookingCard
        rootDataRelay={{} as never}
        bookingDetailsRelay={{} as never}
        organizationCustomDomain="acme"
        connectionIds={[]}
        canJoinBooking
        recurringMarketplaceSubscriptionIds={{}}
      />,
    );

    expect(screen.getByRole('link', { name: 'HQ Level 3 · Zones: North Wing' })).toHaveAttribute('href', '/bookings/booking-1');
    expect(screen.getByRole('button', { name: 'Remove this occurrence' })).toBeInTheDocument();
    expect(lastMenuOptions.map((item) => item.label)).toContain('Edit recurring booking');
    expect(lastMenuOptions.map((item) => item.label)).toContain('Remove recurring series');
    expect(lastMenuOptions.map((item) => item.label)).not.toContain('View occurrence details');
    expect(lastMenuOptions.map((item) => item.label)).not.toContain('Remove this occurrence');
  });

  it('shows the parent subscription link for generated recurring bookings', () => {
    render(
      <BookingCard
        rootDataRelay={{} as never}
        bookingDetailsRelay={{} as never}
        organizationCustomDomain="acme"
        connectionIds={[]}
        canJoinBooking
        recurringMarketplaceSubscriptionIds={{
          'recurring-booking-1': 'subscription-1',
        }}
      />,
    );
    expect(lastMenuOptions).toContainEqual(expect.objectContaining({ label: 'Subscription details', href: '/subscriptions/subscription-1' }));
  });
});
