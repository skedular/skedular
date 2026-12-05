import { getCurrentCyclePayment, isCurrentSubscriptionHistory } from './subscription-overview';
import { getMarketplaceEntitlementPurchaseDetailsLink, getMarketplaceSubscriptionDetailsLink } from '@/components/links';
import CustomerEntitlementsStrip from '@/components/marketplaceEntitlement/customer-entitlements-strip';
import { formatAmount } from '@/components/marketplaceRefund/refund-display';
import { Loading } from '@/components/loading';
import { toMarketplaceBookingSubscriptionLifecycleDisplay } from '@/components/marketplaceProductSubscription/marketplace-booking-subscription-lifecycle';
import MarketplacePurchaseHistorySection from '@/components/marketplacePurchaseHistory/marketplace-purchase-history-section';
import { RelayError, toRootError, useIntegratedPlatform } from '@skedular/shared';

import useKnownParams from '@/hooks/use-known-params';
import type { guestStoreFrontSubscriptions_currentPlansPaginationQuery } from '@/queries/__generated__/guestStoreFrontSubscriptions_currentPlansPaginationQuery.graphql';
import type { guestStoreFrontSubscriptions_currentPlans_query$key } from '@/queries/__generated__/guestStoreFrontSubscriptions_currentPlans_query.graphql';
import type { guestStoreFrontSubscriptions_historyPaginationQuery } from '@/queries/__generated__/guestStoreFrontSubscriptions_historyPaginationQuery.graphql';
import type { guestStoreFrontSubscriptions_history_query$key } from '@/queries/__generated__/guestStoreFrontSubscriptions_history_query.graphql';
import type { guestStoreFrontSubscriptions_rootQuery } from '@/queries/__generated__/guestStoreFrontSubscriptions_rootQuery.graphql';
import ChevronRightIcon from '@mui/icons-material/ChevronRight';
import Chip from '@mui/material/Chip';
import Button from '@mui/material/Button';
import Container from '@mui/material/Container';
import Link from '@mui/material/Link';
import Box from '@mui/system/Box';

import logger from '@/libs/logging';
import { logCustomerPurchaseHubLoaded } from '@/libs/logging/aggregate-marketplace-telemetry';
import { BodyIconTypography, CaptionIconTypography, LeadIconTypography, SmallIconTypography, StackColumn, StackRow, SubtitleIconTypography } from '@skedular/ui';
import dayjs from 'dayjs';
import NextLink from 'next/link';
import { memo, useEffect, useMemo } from 'react';
import { ErrorBoundary } from 'react-error-boundary';
import { graphql, PreloadedQuery, usePaginationFragment, usePreloadedQuery, useQueryLoader } from 'react-relay';

type Props = {
  queryReference: PreloadedQuery<guestStoreFrontSubscriptions_rootQuery, Record<string, unknown>>;
};

const RootQuery = graphql`
  query guestStoreFrontSubscriptions_rootQuery($organizationCustomDomain: String!) {
    ...guestStoreFrontSubscriptions_currentPlans_query @arguments(organizationCustomDomain: $organizationCustomDomain)
    ...guestStoreFrontSubscriptions_history_query @arguments(organizationCustomDomain: $organizationCustomDomain)
    organizationPublic(customDomain: $organizationCustomDomain) {
      name
    }
    entitlementPurchases {
      id
      paymentStatus
      paymentMethod
      amount
      currency
      creditQuantity
      paymentExpiry
      invoiceNumber
      invoiceUrl
    }
  }
`;

const CurrentPlansFragment = graphql`
  fragment guestStoreFrontSubscriptions_currentPlans_query on Query
  @argumentDefinitions(organizationCustomDomain: { type: "String!" }, count: { type: "Int", defaultValue: 24 }, cursor: { type: "String" })
  @refetchable(queryName: "guestStoreFrontSubscriptions_currentPlansPaginationQuery") {
    marketplaceBookingSubscriptions(
      first: $count
      after: $cursor
      where: { includeMineOnly: true, organizationCustomDomain: $organizationCustomDomain, statuses: [ACTIVE, PAUSED, RENEWAL_FAILED] }
      orderBy: [{ field: NEXT_RENEWAL_AT, direction: ASCENDING }]
    ) @connection(key: "guestStoreFrontSubscriptions_currentPlans_marketplaceBookingSubscriptions") {
      totalCount
      pageInfo {
        hasNextPage
        endCursor
      }
      edges {
        node {
          id
          startedAt
          nextRenewalAt
          autoRenew
          cancelAtPeriodEnd
          status {
            type
            name
          }
          marketplaceBooking {
            quantity
            paymentStatus {
              type
              name
            }
            productVersion {
              listingMetadata {
                title
                subTitle
              }
            }
          }
          recurringBookings {
            id
            startDate
            endDate
            marketplaceBooking {
              paymentStatus {
                type
                name
              }
            }
          }
        }
      }
    }
  }
`;

const HistoryFragment = graphql`
  fragment guestStoreFrontSubscriptions_history_query on Query
  @argumentDefinitions(organizationCustomDomain: { type: "String!" }, count: { type: "Int", defaultValue: 48 }, cursor: { type: "String" })
  @refetchable(queryName: "guestStoreFrontSubscriptions_historyPaginationQuery") {
    marketplacePurchases(
      first: $count
      after: $cursor
      where: { organizationCustomDomain: $organizationCustomDomain, includeMineOnly: true, lifecycleStates: [CANCELLED, DELETED, EXPIRED, PAYMENT_FAILED] }
      orderBy: [{ field: ACTIVITY_AT, direction: DESCENDING }]
    ) @connection(key: "guestStoreFrontSubscriptions_history_marketplacePurchases") {
      pageInfo {
        hasNextPage
        endCursor
      }
      edges {
        node {
          id
          sourceId
          sourceType
          sourceTypeName
          lifecycleState
          lifecycleStateName
          activityAt
          bookingFrom
          productTitle
          totalAmount
          currency
          bookingId
          creditQuantity
          paymentStatus
          refund {
            status {
              name
            }
            refundAmount
            currencyToDisplay
          }
        }
      }
    }
  }
`;

const GuestStoreFrontSubscriptions = ({ queryReference }: Props) => {
  const rootData = usePreloadedQuery<guestStoreFrontSubscriptions_rootQuery>(RootQuery, queryReference);
  const {
    data: plansData,
    hasNext: hasMorePlans,
    isLoadingNext: isLoadingPlans,
    loadNext: loadMorePlans,
  } = usePaginationFragment<guestStoreFrontSubscriptions_currentPlansPaginationQuery, guestStoreFrontSubscriptions_currentPlans_query$key>(CurrentPlansFragment, rootData);
  const {
    data: historyData,
    hasNext: hasMoreHistory,
    isLoadingNext: isLoadingHistory,
    loadNext: loadMoreHistory,
  } = usePaginationFragment<guestStoreFrontSubscriptions_historyPaginationQuery, guestStoreFrontSubscriptions_history_query$key>(HistoryFragment, rootData);
  const { integratedPlatform } = useIntegratedPlatform();
  const { isCustomDomain, organizationCustomDomain } = useKnownParams();
  const subscriptions = useMemo(
    () => plansData.marketplaceBookingSubscriptions.edges.map((edge) => edge.node).filter((item): item is NonNullable<typeof item> => !!item),
    [plansData.marketplaceBookingSubscriptions.edges],
  );
  const pendingEntitlementPurchases = useMemo(() => rootData.entitlementPurchases.filter((purchase) => purchase.paymentStatus === 'PENDING'), [rootData.entitlementPurchases]);

  useEffect(() => {
    logCustomerPurchaseHubLoaded({
      logger,
      customerIdHash: 'current-customer',
      bookingCount: 0,
      subscriptionCount: plansData.marketplaceBookingSubscriptions.totalCount,
    });
  }, [plansData.marketplaceBookingSubscriptions.totalCount, subscriptions.length]);
  const historyItems = historyData.marketplacePurchases.edges
    .map((edge) => edge.node)
    .filter((item): item is NonNullable<typeof item> => !!item)
    .filter((item) => !isCurrentSubscriptionHistory(item));
  const currentSubscriptions = subscriptions;

  return (
    <Box sx={{ minHeight: '100vh', pb: 8 }}>
      <Container maxWidth="xl" sx={{ pt: { xs: 3, md: 4 } }}>
        <Box>
          <LeadIconTypography label="Plans & credits" />
          <BodyIconTypography label={`Manage your plans and credits at ${rootData.organizationPublic?.name ?? 'this store'}.`} sx={{ mt: 0.75, color: 'text.secondary' }} />
        </Box>

        <CustomerEntitlementsStrip integratedPlatform={integratedPlatform} />

        <Box sx={{ mt: 4 }}>
          {pendingEntitlementPurchases.length > 0 ? (
            <Box sx={{ mb: 4 }}>
              <CaptionIconTypography
                label="Pending credit purchases"
                sx={{
                  letterSpacing: '0.08em',
                  textTransform: 'uppercase',
                  opacity: 0.66,
                }}
              />
              <LeadIconTypography label="Complete payment for your credits" sx={{ mt: 0.5 }} />
              <Box
                sx={{
                  mt: 2,
                  display: 'grid',
                  gap: 1.5,
                  gridTemplateColumns: { xs: '1fr', md: 'repeat(2, minmax(0, 1fr))' },
                }}
              >
                {pendingEntitlementPurchases.map((purchase) => (
                  <Link
                    key={purchase.id}
                    component={NextLink}
                    href={getMarketplaceEntitlementPurchaseDetailsLink(integratedPlatform, isCustomDomain, organizationCustomDomain, purchase.id)}
                    underline="none"
                    color="inherit"
                    sx={{
                      display: 'block',
                      borderRadius: 3,
                      border: 1,
                      borderColor: 'divider',
                      bgcolor: 'background.paper',
                      '&:hover': { borderColor: 'warning.main' },
                    }}
                  >
                    <Box sx={{ p: 2.25 }}>
                      <StackRow sx={{ justifyContent: 'space-between', alignItems: 'flex-start' }}>
                        <Box>
                          <SmallIconTypography
                            label="Credit entitlement"
                            sx={{
                              opacity: 0.62,
                              textTransform: 'uppercase',
                              letterSpacing: '0.06em',
                            }}
                          />
                          <SubtitleIconTypography label={`${purchase.creditQuantity} credits`} sx={{ mt: 0.4 }} />
                        </Box>
                        <Chip label="Payment pending" color="warning" />
                      </StackRow>
                      <StackColumn spacing={0.8} sx={{ mt: 2 }}>
                        <DetailsRow label="Amount" value={formatAmount(purchase.amount, purchase.currency) ?? 'Amount unavailable'} />
                        <DetailsRow label="Payment method" value={purchase.paymentMethod} />
                        <DetailsRow label="Payment deadline" value={toStoredDateTime(purchase.paymentExpiry)} />
                        {purchase.invoiceNumber ? <DetailsRow label="Invoice" value={purchase.invoiceNumber} /> : null}
                      </StackColumn>
                      <StackRow sx={{ mt: 2, justifyContent: 'space-between' }}>
                        <BodyIconTypography label="Open payment page" sx={{ color: 'primary.main', fontWeight: 600 }} />
                        <ChevronRightIcon fontSize="small" />
                      </StackRow>
                    </Box>
                  </Link>
                ))}
              </Box>
            </Box>
          ) : null}
          <LeadIconTypography label="Your plans" />
          {currentSubscriptions.length === 0 ? <BodyIconTypography label="You don't have any current plans." sx={{ mt: 1, color: 'text.secondary' }} /> : null}
          {currentSubscriptions.length > 0 ? (
            <Box sx={{ mt: 2 }}>
              <Box sx={{ display: 'grid', gap: 2, gridTemplateColumns: { xs: '1fr', md: 'repeat(2, minmax(0, 1fr))', xl: 'repeat(3, minmax(0, 1fr))' } }}>
                {currentSubscriptions.map((subscription) => {
                  const lifecycle = toMarketplaceBookingSubscriptionLifecycleDisplay({
                    autoRenew: subscription.autoRenew,
                    cancelAtPeriodEnd: subscription.cancelAtPeriodEnd,
                    isCancelled: subscription.status.type === 'CANCELLED',
                    statusType: subscription.status.type,
                    fallbackActiveLabel: subscription.status.name,
                  });
                  const showRenewal = subscription.status.type === 'ACTIVE' && subscription.autoRenew && !subscription.cancelAtPeriodEnd;
                  const isEnding = subscription.status.type === 'ACTIVE' && (!subscription.autoRenew || subscription.cancelAtPeriodEnd);
                  const payment = getCurrentCyclePayment(subscription.recurringBookings, subscription.marketplaceBooking.paymentStatus);
                  const subtitle = subscription.marketplaceBooking.productVersion.listingMetadata.subTitle;

                  return (
                    <Link
                      key={subscription.id}
                      component={NextLink}
                      href={getMarketplaceSubscriptionDetailsLink(integratedPlatform, isCustomDomain, organizationCustomDomain, subscription.id)}
                      underline="none"
                      color="inherit"
                      sx={{
                        display: 'block',
                        border: 1,
                        borderColor: 'divider',
                        borderRadius: 3,
                        bgcolor: 'background.paper',
                        '&:hover': { borderColor: 'primary.main' },
                        '&:focus-visible': { outline: '2px solid', outlineColor: 'primary.main', outlineOffset: 2 },
                      }}
                    >
                      <Box sx={{ p: 2.5 }}>
                        <StackRow sx={{ justifyContent: 'space-between', alignItems: 'flex-start', gap: 1 }}>
                          <Box>
                            <SubtitleIconTypography label={subscription.marketplaceBooking.productVersion.listingMetadata.title ?? 'Subscription'} />
                            {subtitle ? <SmallIconTypography label={subtitle} sx={{ mt: 0.5, color: 'text.secondary' }} /> : null}
                          </Box>
                          <Chip size="small" label={lifecycle.statusLabel} color={lifecycle.statusColor} variant={lifecycle.statusColor === 'default' ? 'outlined' : 'filled'} />
                        </StackRow>
                        <StackColumn spacing={0.75} sx={{ mt: 2 }}>
                          <BodyIconTypography label={`Quantity ${subscription.marketplaceBooking.quantity}`} sx={{ color: 'text.secondary' }} />
                          <BodyIconTypography label={`Started ${toStoredDate(subscription.startedAt)}`} sx={{ color: 'text.secondary' }} />
                          {showRenewal ? (
                            <BodyIconTypography label={subscription.nextRenewalAt ? `Renews ${toStoredDate(subscription.nextRenewalAt)}` : 'Renewal date not yet scheduled'} />
                          ) : null}
                          {isEnding ? <BodyIconTypography label="Ends after the current period" /> : null}
                          {payment.type !== 'CONFIRMED' && payment.type !== 'NOT_SET' ? (
                            <SmallIconTypography label={`Payment: ${payment.name}`} sx={{ color: 'text.secondary' }} />
                          ) : null}
                        </StackColumn>
                        <StackRow sx={{ mt: 2.5, justifyContent: 'space-between', alignItems: 'center' }}>
                          <BodyIconTypography label="View plan" sx={{ color: 'primary.main', fontWeight: 600 }} />
                          <ChevronRightIcon fontSize="small" />
                        </StackRow>
                      </Box>
                    </Link>
                  );
                })}
              </Box>
            </Box>
          ) : null}
          {hasMorePlans ? (
            <Button onClick={() => loadMorePlans(24)} disabled={isLoadingPlans} sx={{ mt: 2 }}>
              {isLoadingPlans ? 'Loading...' : 'Show more plans'}
            </Button>
          ) : null}
          <MarketplacePurchaseHistorySection
            items={historyItems}
            integratedPlatform={integratedPlatform}
            isCustomDomain={isCustomDomain}
            organizationCustomDomain={organizationCustomDomain}
          />
          {hasMoreHistory ? (
            <Button onClick={() => loadMoreHistory(48)} disabled={isLoadingHistory} sx={{ mt: 2 }}>
              {isLoadingHistory ? 'Loading...' : 'Show more history'}
            </Button>
          ) : null}
        </Box>
      </Container>
    </Box>
  );
};

const DetailsRow = ({ label, value }: { label: string; value: string }) => (
  <StackColumn spacing={0.35}>
    <SmallIconTypography label={label} sx={{ opacity: 0.62, textTransform: 'uppercase', letterSpacing: '0.06em' }} />
    <BodyIconTypography label={value} sx={{ opacity: 0.88 }} />
  </StackColumn>
);

const toStoredDate = (date?: string | null) => (date ? dayjs.utc(date).format('dddd, Do MMM YYYY') : '');
const toStoredDateTime = (date?: string | null) => (date ? dayjs.utc(date).format('dddd, Do MMM YYYY, HH:mm') : '');

const MemoGuestStoreFrontSubscriptions = memo(GuestStoreFrontSubscriptions);

const GuestStoreFrontSubscriptionsWithRelay = () => {
  const [queryReference, loadQuery] = useQueryLoader<guestStoreFrontSubscriptions_rootQuery>(RootQuery);
  const { organizationCustomDomain } = useKnownParams();

  if (!organizationCustomDomain) {
    throw new Error('organizationCustomDomain is required');
  }

  useEffect(() => {
    loadQuery(
      {
        organizationCustomDomain,
      },
      {
        fetchPolicy: 'store-and-network',
      },
    );
  }, [loadQuery, organizationCustomDomain]);

  if (!queryReference) {
    return <Loading />;
  }

  return (
    <ErrorBoundary fallbackRender={({ error }) => <RelayError error={toRootError(error)} />}>
      <MemoGuestStoreFrontSubscriptions queryReference={queryReference} />
    </ErrorBoundary>
  );
};

export default memo(GuestStoreFrontSubscriptionsWithRelay);
