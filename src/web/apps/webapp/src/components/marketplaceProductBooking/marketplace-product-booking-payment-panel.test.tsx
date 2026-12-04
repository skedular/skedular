import { render, screen } from '@testing-library/react';
import { describe, expect, it } from 'vitest';
import MarketplaceProductBookingPaymentPanel from './marketplace-product-booking-payment-panel';

describe('MarketplaceProductBookingPaymentPanel', () => {
  it('keeps a pending credit purchase payable from the marketplace page', () => {
    render(
      <MarketplaceProductBookingPaymentPanel
        checkoutUrl="https://checkout.stripe.test/session"
        ctaLabel="Pay now"
        entityLabel="credit purchase"
        invoiceUrl={null}
        isPaymentRequired
        paymentExpiry="2030-01-01T00:00:00Z"
        paymentMethodType="CARD"
        paymentStatusLabel="Pending"
        paymentStatusType="PENDING"
      />,
    );

    expect(screen.getByText('Time left to pay:', { exact: false })).toBeInTheDocument();
    expect(screen.getByRole('link', { name: 'Pay now' })).toHaveAttribute('href', 'https://checkout.stripe.test/session');
  });
  it('shows a pending manual payment without a checkout action', () => {
    render(
      <MarketplaceProductBookingPaymentPanel
        checkoutUrl={null}
        invoiceUrl={null}
        isPaymentRequired
        paymentExpiry={null}
        paymentMethodType="BANK_TRANSFER"
        paymentStatusLabel="Pending"
        paymentStatusType="PENDING"
      />,
    );
    expect(screen.getByText(/waiting for your payment to be confirmed/i)).toBeInTheDocument();
    expect(screen.queryByRole('link', { name: 'Pay now' })).not.toBeInTheDocument();
  });

  it('shows a rejected payment rather than a confirmed state', () => {
    render(
      <MarketplaceProductBookingPaymentPanel
        checkoutUrl={null}
        invoiceUrl={null}
        isPaymentRequired
        paymentExpiry={null}
        paymentStatusLabel="Rejected"
        paymentStatusType="REJECTED"
      />,
    );
    expect(screen.getByText('Payment status: Rejected')).toBeInTheDocument();
    expect(screen.queryByText('Payment confirmed')).not.toBeInTheDocument();
  });
});
