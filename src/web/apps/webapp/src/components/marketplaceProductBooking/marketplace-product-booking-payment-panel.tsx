import InvoiceDownloadLinks, { type InvoiceLinkItem } from '@/components/booking/invoice-download-links';
import Button from '@mui/material/Button';
import Card from '@mui/material/Card';
import CardContent from '@mui/material/CardContent';
import CircularProgress from '@mui/material/CircularProgress';
import Stack from '@mui/material/Stack';
import { BodyIconTypography, CaptionIconTypography, SubtitleIconTypography } from '@skedular/ui';
import dayjs from 'dayjs';
import utc from 'dayjs/plugin/utc';
import { memo, useEffect, useState } from 'react';

dayjs.extend(utc);

type Props = {
  checkoutUrl: string | null;
  heading?: string;
  currentChargeLabel?: string | null;
  renewalMayChange?: boolean;
  paymentMethodLabel?: string;
  renewalLabel?: string | null;
  ctaLabel?: string;
  entityLabel?: string;
  invoices?: readonly InvoiceLinkItem[];
  invoiceUrl: string | null;
  invoiceNumber?: string | null;
  isPaymentRequired: boolean;
  pendingStatusMessage?: string;
  paymentInstructions?: string | null;
  paymentExpiry: string | null;
  paymentMethodType?: string | null;
  paymentStatusLabel: string;
  paymentStatusType: string | null;
};

const MarketplaceProductBookingPaymentPanel = ({
  checkoutUrl,
  heading = 'Payment progress',
  currentChargeLabel,
  renewalMayChange = false,
  paymentMethodLabel,
  renewalLabel,
  ctaLabel = 'Pay now',
  entityLabel = 'Booking',
  invoices = [],
  invoiceUrl,
  isPaymentRequired,
  pendingStatusMessage,
  paymentInstructions,
  paymentExpiry,
  paymentMethodType,
  paymentStatusLabel,
  paymentStatusType,
}: Props) => {
  const supportsHostedCheckout = paymentMethodType === 'CARD';
  const isWaitingForCheckout = isPaymentRequired && paymentStatusType === 'PENDING' && supportsHostedCheckout && !checkoutUrl;
  const isWaitingForManualConfirmation = isPaymentRequired && paymentStatusType === 'PENDING' && !supportsHostedCheckout;
  const isSettled = paymentStatusType === 'CONFIRMED' || paymentStatusType === 'NO_PAYMENT_REQUIRED';
  const canPayNow = isPaymentRequired && paymentStatusType === 'PENDING' && supportsHostedCheckout && !!checkoutUrl;
  const showsPendingStatusMessage = paymentStatusType === 'PENDING' && !isWaitingForCheckout && !isWaitingForManualConfirmation && !canPayNow && !!pendingStatusMessage;
  const [, setCountdownTick] = useState(0);
  const timeLeftToPay = getTimeLeftToPay(paymentExpiry);

  useEffect(() => {
    if (!paymentExpiry) {
      return;
    }

    const interval = window.setInterval(() => {
      setCountdownTick((current) => current + 1);
    }, 1000);

    return () => window.clearInterval(interval);
  }, [paymentExpiry]);

  if (!paymentStatusType) {
    return null;
  }

  return (
    <Card sx={{ mt: 2.5, borderRadius: 3, border: 1, borderColor: (theme) => theme.palette.divider }}>
      <CardContent sx={{ p: 2.5 }}>
        <CaptionIconTypography label={heading} sx={{ letterSpacing: '0.08em', textTransform: 'uppercase', opacity: 0.68 }} />
        <SubtitleIconTypography
          label={paymentStatusType === 'CONFIRMED' ? 'Payment confirmed' : paymentStatusType === 'NO_PAYMENT_REQUIRED' ? 'No payment required' : 'Payment status'}
          sx={{ mt: 1 }}
        />
        <BodyIconTypography
          label={
            isSettled
              ? paymentStatusType === 'NO_PAYMENT_REQUIRED'
                ? `No payment is due for this ${entityLabel.toLowerCase()}.`
                : 'Your payment for this period has been confirmed.'
              : isWaitingForCheckout
                ? 'We are preparing your payment link. This screen updates automatically when checkout is ready.'
                : isWaitingForManualConfirmation
                  ? 'We are waiting for your payment to be confirmed. Come back to this page later or refresh it to see the latest status.'
                  : showsPendingStatusMessage
                    ? pendingStatusMessage
                    : `Payment status: ${paymentStatusLabel}`
          }
          sx={{ mt: 1, opacity: 0.82 }}
        />
        {currentChargeLabel ? <BodyIconTypography label={`Current period: ${currentChargeLabel}`} sx={{ mt: 1 }} /> : null}
        {renewalMayChange ? <BodyIconTypography label="The renewal price may change with the plan's current pricing." sx={{ mt: 0.5, color: 'text.secondary' }} /> : null}
        {paymentMethodLabel ? <BodyIconTypography label={`Payment method: ${paymentMethodLabel}`} sx={{ mt: 1 }} /> : null}
        {renewalLabel ? <BodyIconTypography label={`Next renewal: ${renewalLabel}`} sx={{ mt: 0.5 }} /> : null}
        {isPaymentRequired && paymentStatusType === 'PENDING' && paymentExpiry ? (
          <BodyIconTypography label={`Time left to pay: ${timeLeftToPay ?? 'Expired'}`} sx={{ mt: 1, color: 'error.main' }} />
        ) : null}
        {paymentInstructions ? <BodyIconTypography label={paymentInstructions} sx={{ mt: 1, opacity: 0.82 }} /> : null}

        <Stack direction={{ xs: 'column', sm: 'row' }} spacing={1.25} sx={{ mt: 2 }}>
          {isWaitingForCheckout ? (
            <Button variant="outlined" disabled startIcon={<CircularProgress size={16} />}>
              Preparing checkout
            </Button>
          ) : null}

          {canPayNow ? (
            <Button variant="contained" href={checkoutUrl}>
              {ctaLabel}
            </Button>
          ) : null}

          {invoiceUrl || invoices.length > 0 ? <InvoiceDownloadLinks invoices={invoices} legacyInvoiceUrl={invoiceUrl} linkLabel="View invoice" size="body" /> : null}
        </Stack>
      </CardContent>
    </Card>
  );
};

const getTimeLeftToPay = (paymentExpiry: string | null) => {
  if (!paymentExpiry) {
    return null;
  }

  const expiryTime = dayjs(paymentExpiry).utc();
  const currentTime = dayjs().utc();
  if (expiryTime.isBefore(currentTime)) {
    return null;
  }

  const totalSeconds = expiryTime.diff(currentTime, 'second');
  if (totalSeconds > 24 * 60 * 60) {
    const totalDays = expiryTime.diff(currentTime, 'day');

    return `${totalDays} day(s) and ${new Date(totalSeconds * 1000).toISOString().slice(11, 19)}`;
  }

  return new Date(totalSeconds * 1000).toISOString().slice(11, 19);
};

export default memo(MarketplaceProductBookingPaymentPanel);
