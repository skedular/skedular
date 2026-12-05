import { RelayError, toRootError, useIntegratedPlatform, useKnownParams } from '@skedular/shared';
import { getOrganizationRefundsBaseLink, getOrganizationSubscriptionBaseLink, getOrganizationUserProfileBaseLink } from '@/components/links';
import { Loading } from '@/components/loading';
import MarketplaceRefundAdminPanel from '@/components/marketplaceRefund/marketplace-refund-admin-panel';
import { RootShell } from '@/components/rootShell';
import type { pageOrganizationRefundDetail_rootQuery } from '@/queries/__generated__/pageOrganizationRefundDetail_rootQuery.graphql';
import Button from '@mui/material/Button';
import Card from '@mui/material/Card';
import CardContent from '@mui/material/CardContent';
import Box from '@mui/material/Box';
import Chip from '@mui/material/Chip';
import { formatRefundAmount } from '@/components/marketplaceRefund/refund-display';
import { PageHeaderPanel, SmallIconTypography, LeadIconTypography, SubtitleIconTypography, StackColumn } from '@skedular/ui';
import Link from 'next/link';
import dayjs from 'dayjs';
import { useParams } from 'next/navigation';
import { memo, useEffect } from 'react';
import { ErrorBoundary } from 'react-error-boundary';
import { graphql, PreloadedQuery, usePreloadedQuery, useQueryLoader } from 'react-relay';

const RootQuery = graphql`
  query pageOrganizationRefundDetail_rootQuery($refundId: String!) {
    marketplaceRefund(id: $refundId) {
      id
      localEntityType
      localEntityId
      purchaseName
      currency {
        type
        name
      }
      status {
        type
        name
      }
      requestedByCustomerId
      requestedByCustomerName
      requestedAt
      lastProcessedAt
      refundAmount
      baseAmount
      paymentProvider
      paymentRefundStatus
      currencyToDisplay
      reason
      lastError
      externalRefundNumber
      events {
        id
        eventType {
          type
          name
        }
        occurredAt
        refundAmount
        currencyToDisplay
        reason
        lastError
        externalRefundNumber
        actorName
      }
    }
  }
`;
const Content = ({
  queryReference,
  organizationCustomDomain,
}: {
  queryReference: PreloadedQuery<pageOrganizationRefundDetail_rootQuery, Record<string, unknown>>;
  organizationCustomDomain: string;
}) => {
  const data = usePreloadedQuery<pageOrganizationRefundDetail_rootQuery>(RootQuery, queryReference);
  const { integratedPlatform } = useIntegratedPlatform();
  if (!data.marketplaceRefund)
    return (
      <RootShell>
        <PageHeaderPanel title="Refund not found" description="This refund may no longer be available." />
      </RootShell>
    );
  const refund = data.marketplaceRefund;
  const purchaseType = refund.localEntityType === 'MarketplaceBookingSubscription' ? 'Subscription' : refund.localEntityType === 'EntitlementPurchase' ? 'Entitlement' : 'Booking';
  const amount = formatRefundAmount(refund.refundAmount, refund.currency?.type, refund.currencyToDisplay) ?? 'Amount unavailable';
  const completed = ['COMPLETED', 'MANUAL_COMPLETED'].includes(refund.status.type.replace(/([a-z])([A-Z])/g, '$1_$2').toUpperCase());
  const fields = [
    ['Purchase', refund.purchaseName || purchaseType],
    ['Purchase type', purchaseType],
    ['Requested by', refund.requestedByCustomerName || 'Unavailable'],
    ['Requested', refund.requestedAt ? dayjs(refund.requestedAt).format('D MMM YYYY, h:mm A') : 'Unavailable'],
    ...(refund.baseAmount != null ? [['Original amount', formatRefundAmount(refund.baseAmount, refund.currency?.type, refund.currencyToDisplay) ?? 'Unavailable']] : []),
    ...(refund.paymentProvider ? [['Payment provider', refund.paymentProvider]] : []),
    ...(refund.paymentRefundStatus ? [['Payment refund status', refund.paymentRefundStatus]] : []),
  ];
  return (
    <RootShell>
      <StackColumn spacing={2} sx={{ maxWidth: 1000, mx: 'auto', width: '100%' }}>
        <Button component={Link} href={getOrganizationRefundsBaseLink(integratedPlatform, organizationCustomDomain)} sx={{ alignSelf: 'flex-start', color: 'text.primary' }}>
          ← Back to refunds
        </Button>
        <Card variant="outlined" sx={{ borderRadius: 3 }}>
          <CardContent sx={{ p: { xs: 2, sm: 3 } }}>
            <SmallIconTypography label="Refund details" sx={{ color: 'text.secondary' }} />
            <Box sx={{ display: 'flex', alignItems: 'center', gap: 1.5, flexWrap: 'wrap', mt: 1 }}>
              <LeadIconTypography label={amount} />
              <Chip label={refund.status.name} color={completed ? 'success' : 'default'} size="small" />
            </Box>
            <SmallIconTypography
              label={completed ? 'This refund is marked completed. See the activity below for recorded details.' : 'Review the refund status and any next steps below.'}
              sx={{ mt: 1, color: 'text.secondary' }}
            />
            <Box sx={{ borderTop: 1, borderColor: 'divider', mt: 3, pt: 3 }}>
              <SubtitleIconTypography label="Refund summary" />
              <Box component="dl" sx={{ display: 'grid', gridTemplateColumns: { xs: '1fr', sm: 'repeat(2, minmax(0, 1fr))' }, gap: 2, m: 0, mt: 2 }}>
                {fields.map(([label, value]) => (
                  <Box key={label} sx={{ minWidth: 0 }}>
                    <Box component="dt">
                      <SmallIconTypography label={label} sx={{ color: 'text.secondary' }} />
                    </Box>
                    <Box component="dd" sx={{ m: 0, mt: 0.5, overflowWrap: 'anywhere' }}>
                      {label === 'Requested by' && refund.requestedByCustomerId && refund.requestedByCustomerName ? (
                        <Box
                          component={Link}
                          href={getOrganizationUserProfileBaseLink(integratedPlatform, organizationCustomDomain, refund.requestedByCustomerId)}
                          sx={{ color: 'text.primary', textDecoration: 'underline' }}
                        >
                          <SubtitleIconTypography label={value} />
                        </Box>
                      ) : (
                        <SubtitleIconTypography label={value} />
                      )}
                    </Box>
                  </Box>
                ))}
              </Box>
              {refund.localEntityType === 'MarketplaceBookingSubscription' ? (
                <Button
                  component={Link}
                  href={getOrganizationSubscriptionBaseLink(integratedPlatform, organizationCustomDomain, refund.localEntityId)}
                  sx={{ mt: 1.5, px: 0, color: 'text.primary', textDecoration: 'underline' }}
                >
                  View subscription →
                </Button>
              ) : null}
            </Box>
            <MarketplaceRefundAdminPanel entityLabel={purchaseType.toLowerCase()} refund={refund} summaryVisible />
          </CardContent>
        </Card>
      </StackColumn>
    </RootShell>
  );
};
const Page = () => {
  const { organizationCustomDomain } = useKnownParams();
  const { refundId } = useParams<{ refundId: string }>();
  const [queryReference, loadQuery] = useQueryLoader<pageOrganizationRefundDetail_rootQuery>(RootQuery);
  if (!organizationCustomDomain || !refundId) throw new Error('organizationCustomDomain and refundId are required');
  useEffect(() => {
    loadQuery({ refundId }, { fetchPolicy: 'store-and-network' });
  }, [loadQuery, refundId]);
  return !queryReference ? (
    <Loading />
  ) : (
    <ErrorBoundary fallbackRender={({ error }) => <RelayError error={toRootError(error)} />}>
      <Content queryReference={queryReference} organizationCustomDomain={organizationCustomDomain} />
    </ErrorBoundary>
  );
};
export default memo(Page);
