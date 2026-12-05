import Accordion from '@mui/material/Accordion';
import AccordionDetails from '@mui/material/AccordionDetails';
import AccordionSummary from '@mui/material/AccordionSummary';
import { SubtitleIconTypography } from '@skedular/ui';
import type { ComponentProps } from 'react';
import MarketplaceRefundTimeline from '../marketplaceRefund/marketplace-refund-timeline';

type Props = {
  refund?: ComponentProps<typeof MarketplaceRefundTimeline>['refund'] | null;
};

const SubscriptionRefundHistory = ({ refund }: Props) => {
  if (!refund) return null;

  return (
    <Accordion
      disableGutters
      sx={{
        borderRadius: 3,
        border: 1,
        borderColor: 'divider',
        overflow: 'hidden',
        '&:before': { display: 'none' },
        '&:last-of-type': { borderRadius: 3 },
      }}
    >
      <AccordionSummary expandIcon={<span aria-hidden="true">⌄</span>}>
        <SubtitleIconTypography label="Refund history" />
      </AccordionSummary>
      <AccordionDetails>
        <MarketplaceRefundTimeline refund={refund} showHeading={false} />
      </AccordionDetails>
    </Accordion>
  );
};

export default SubscriptionRefundHistory;
