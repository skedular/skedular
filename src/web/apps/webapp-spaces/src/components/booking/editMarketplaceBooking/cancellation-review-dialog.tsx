import { formatAmount } from '@/components/marketplaceRefund/refund-display';
import Alert from '@mui/material/Alert';
import Checkbox from '@mui/material/Checkbox';
import Dialog from '@mui/material/Dialog';
import DialogContent from '@mui/material/DialogContent';
import FormControlLabel from '@mui/material/FormControlLabel';
import TextField from '@mui/material/TextField';
import { BodyIconTypography, DefaultDialogTitle, StackColumn, TwoButtonsDialogActions } from '@skedular/ui';
import { useState } from 'react';

type Props = {
  kind: 'booking' | 'series';
  scope: string;
  previewState: 'loading' | 'ready' | 'unavailable';
  preview: {
    readonly isRefundable: boolean;
    readonly refundAmount: number | null;
    readonly refundPercentage: number;
    readonly currencyToDisplay: string;
  } | null;
  reason: string;
  onReasonChange: (value: string) => void;
  onConfirm: () => void;
  onClose: () => void;
};

const CancellationReviewDialog = ({ kind, scope, previewState, preview, reason, onReasonChange, onConfirm, onClose }: Props) => {
  const [acknowledged, setAcknowledged] = useState(false);
  const previewLabel =
    previewState === 'loading'
      ? 'Calculating refund estimate…'
      : previewState === 'unavailable'
        ? 'Refund estimate unavailable. The refund outcome will be determined by the cancellation policy and payment status.'
        : preview?.isRefundable && preview.refundAmount != null
          ? `Estimated refund: ${formatAmount(preview.refundAmount, preview.currencyToDisplay)} (${preview.refundPercentage}% of the eligible amount). The final outcome may require review.`
          : preview?.isRefundable
            ? 'A refund may be eligible, but the amount is unavailable. Review the refund after cancellation.'
            : 'No refund is currently estimated under the policy and payment status.';
  const unavailable = previewState === 'unavailable' || (previewState === 'ready' && preview?.isRefundable && preview.refundAmount == null);

  return (
    <Dialog open onClose={onClose} fullWidth maxWidth="sm">
      <DefaultDialogTitle title={kind === 'series' ? 'Cancel recurring series' : 'Cancel booking'} />
      <DialogContent sx={{ marginTop: 2 }}>
        <StackColumn spacing={1.5}>
          <BodyIconTypography label={scope} />
          <BodyIconTypography label="Refund eligibility depends on confirmed payment and the product policy. A refund or accounting follow-up may require review; existing invoices are not automatically retracted." />
          {unavailable ? <Alert severity="warning">{previewLabel}</Alert> : <BodyIconTypography label={previewLabel} />}
          {unavailable ? (
            <FormControlLabel
              control={<Checkbox checked={acknowledged} onChange={(event) => setAcknowledged(event.target.checked)} />}
              label="I understand the refund amount is unavailable."
            />
          ) : null}
          <TextField
            label="Cancellation reason"
            value={reason}
            onChange={(event) => onReasonChange(event.target.value)}
            required
            multiline
            minRows={2}
            helperText="A reason is required to confirm cancellation."
            fullWidth
            autoFocus
          />
          <TwoButtonsDialogActions
            primaryLabel={kind === 'series' ? 'Cancel series' : 'Cancel booking'}
            primaryDisabled={!reason.trim() || previewState === 'loading' || (!!unavailable && !acknowledged)}
            secondaryLabel={kind === 'series' ? 'Keep series' : 'Keep booking'}
            onPrimaryClicked={onConfirm}
            onSecondaryClicked={onClose}
          />
        </StackColumn>
      </DialogContent>
    </Dialog>
  );
};

export default CancellationReviewDialog;
