import type { SupportedMarketplaceBookingSubscriptionCancellationModeDetails } from '@/components/marketplaceProductSubscription/marketplace-booking-subscription-cancellation-mode';
import Alert from '@mui/material/Alert';
import AlertTitle from '@mui/material/AlertTitle';
import Box from '@mui/material/Box';
import Button from '@mui/material/Button';
import { alpha } from '@mui/material/styles';
import type { SxProps, Theme } from '@mui/system';
import { BodyIconTypography, SmallIconTypography, StackColumn, SubtitleIconTypography } from '@skedular/ui';

const cancellationButtonSx: SxProps<Theme> = {
  borderColor: (theme) => alpha(theme.palette.mode === 'dark' ? theme.palette.info.light : theme.palette.info.main, 0.45),
  color: (theme) => (theme.palette.mode === 'dark' ? theme.palette.info.light : theme.palette.info.dark),
  backgroundColor: (theme) => alpha(theme.palette.mode === 'dark' ? theme.palette.info.light : theme.palette.info.main, theme.palette.mode === 'dark' ? 0.12 : 0.08),
  fontWeight: 600,
  px: 1.75,
  textTransform: 'none',
  '&:hover': {
    borderColor: (theme) => (theme.palette.mode === 'dark' ? theme.palette.info.light : theme.palette.info.main),
    backgroundColor: (theme) => alpha(theme.palette.mode === 'dark' ? theme.palette.info.light : theme.palette.info.main, theme.palette.mode === 'dark' ? 0.18 : 0.14),
  },
};

type Props = {
  entityLabel?: string;
  periodEndLabel?: string;
  isCancelled?: boolean;
  cancelAtPeriodEnd: boolean;
  isInFlight: boolean;
  hasConfirmedPayment: boolean;
  immediateCancellationMode: SupportedMarketplaceBookingSubscriptionCancellationModeDetails | null;
  atPeriodEndCancellationMode: SupportedMarketplaceBookingSubscriptionCancellationModeDetails | null;
  onImmediateCancellationClick: () => void;
  onAtPeriodEndCancellationClick: () => void;
  cancellationBlockedMessage?: string;
};

const SubscriptionCancellationSection = ({
  entityLabel = 'subscription',
  periodEndLabel,
  isCancelled = false,
  cancelAtPeriodEnd,
  isInFlight,
  hasConfirmedPayment,
  immediateCancellationMode,
  atPeriodEndCancellationMode,
  onImmediateCancellationClick,
  onAtPeriodEndCancellationClick,
  cancellationBlockedMessage,
}: Props) => (
  <StackColumn spacing={1.25}>
    <Box>
      <SmallIconTypography label="Subscription actions" sx={{ opacity: 0.62, textTransform: 'uppercase', letterSpacing: '0.06em' }} />
      <SubtitleIconTypography label={`Cancel ${entityLabel}`} sx={{ mt: 0.35 }} />
      <BodyIconTypography
        label={hasConfirmedPayment ? 'Any refund is assessed separately under the cancellation policy.' : 'Unconfirmed payments do not create a refund.'}
        sx={{ mt: 0.75, opacity: 0.82 }}
      />
    </Box>

    {isCancelled ? (
      <Alert severity="success" sx={{ borderRadius: 2 }}>
        This {entityLabel} has been cancelled. No further cancellation action is available.
      </Alert>
    ) : cancellationBlockedMessage ? (
      <Alert
        severity="warning"
        sx={{
          alignItems: 'flex-start',
          border: 1,
          borderColor: (theme) => alpha(theme.palette.warning.main, 0.32),
          borderRadius: 2.5,
          '& .MuiAlert-icon': { mt: 0.2 },
          '& .MuiAlert-message': { width: '100%' },
        }}
      >
        <AlertTitle sx={{ mb: 0.5, fontWeight: 700 }}>Cancel linked bookings first</AlertTitle>
        {cancellationBlockedMessage}
      </Alert>
    ) : cancelAtPeriodEnd ? (
      <Alert
        severity="info"
        sx={{ borderRadius: 2 }}
        action={
          immediateCancellationMode ? (
            <Button
              size="small"
              variant="outlined"
              disabled={isInFlight}
              onClick={onImmediateCancellationClick}
              aria-label={`Cancel ${entityLabel} now instead`}
              sx={cancellationButtonSx}
            >
              Cancel now
            </Button>
          ) : undefined
        }
      >
        This {entityLabel} is already set to stop at the end of the current period.
      </Alert>
    ) : (
      <StackColumn spacing={1.5}>
        {atPeriodEndCancellationMode ? (
          <Box>
            <SubtitleIconTypography label={periodEndLabel ? `At the end of this period · ${periodEndLabel}` : 'At the end of this period'} />
            <BodyIconTypography label="Keep your current period active and stop future renewals." sx={{ mb: 1 }} />
            <Button variant="outlined" disabled={isInFlight} onClick={onAtPeriodEndCancellationClick} aria-label={`Cancel ${entityLabel} at period end`} sx={cancellationButtonSx}>
              Cancel at period end
            </Button>
          </Box>
        ) : null}
        {immediateCancellationMode ? (
          <Box>
            <SubtitleIconTypography label="Immediately" />
            <BodyIconTypography label="Stop the subscription and future billing now." sx={{ mb: 1 }} />
            <Button variant="outlined" disabled={isInFlight} onClick={onImmediateCancellationClick} aria-label={`Cancel ${entityLabel} now`} sx={cancellationButtonSx}>
              Cancel now
            </Button>
          </Box>
        ) : null}
      </StackColumn>
    )}
  </StackColumn>
);

export default SubscriptionCancellationSection;
