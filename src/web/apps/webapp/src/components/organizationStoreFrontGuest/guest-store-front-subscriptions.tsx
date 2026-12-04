import { PaymentStatusIcon, QuantityIcon } from '@/components/icons';
import { getMarketplaceEntitlementPurchaseDetailsLink, getMarketplaceSubscriptionDetailsLink } from '@/components/links';
import CustomerEntitlementsStrip from '@/components/marketplaceEntitlement/customer-entitlements-strip';
import { Loading } from '@/components/loading';
import {
  SupportedMarketplaceBookingSubscriptionCancellationMode,
  SupportedMarketplaceBookingSubscriptionCancellationModeDetails,
  toSupportedMarketplaceBookingSubscriptionCancellationModeDetails,
} from '@/components/marketplaceProductSubscription/marketplace-booking-subscription-cancellation-mode';
import { toMarketplaceBookingSubscriptionLifecycleDisplay } from '@/components/marketplaceProductSubscription/marketplace-booking-subscription-lifecycle';
import SubscriptionCancellationSection from '@/components/marketplaceProductSubscription/subscription-cancellation-section';
import MarketplacePurchaseHistorySection from '@/components/marketplacePurchaseHistory/marketplace-purchase-history-section';
import { errorNotificationOptions, NotificationContent } from '@/components/notification';
import { getRelayErrorMessage, RelayError, toRootError, useIntegratedPlatform } from '@skedular/shared';

import useKnownParams from '@/hooks/use-known-params';
import type { guestStoreFrontSubscriptions_deleteMarketplaceBookingSubscriptionMutation } from '@/queries/__generated__/guestStoreFrontSubscriptions_deleteMarketplaceBookingSubscriptionMutation.graphql';
import type { guestStoreFrontSubscriptions_rootQuery } from '@/queries/__generated__/guestStoreFrontSubscriptions_rootQuery.graphql';
import ChevronRightIcon from '@mui/icons-material/ChevronRight';
import Card from '@mui/material/Card';
import CardContent from '@mui/material/CardContent';
import Chip from '@mui/material/Chip';
import Container from '@mui/material/Container';
import Dialog from '@mui/material/Dialog';
import DialogContent from '@mui/material/DialogContent';
import DialogContentText from '@mui/material/DialogContentText';
import Divider from '@mui/material/Divider';
import Link from '@mui/material/Link';
import { alpha } from '@mui/material/styles';
import Box from '@mui/system/Box';

import logger from '@/libs/logging';
import { logCustomerPurchaseHubLoaded } from '@/libs/logging/aggregate-marketplace-telemetry';
import {
  BodyIconTypography,
  CaptionIconTypography,
  DefaultDialogTitle,
  LeadIconTypography,
  SmallIconTypography,
  StackColumn,
  StackRow,
  SubtitleIconTypography,
  TwoButtonsDialogActions,
} from '@skedular/ui';
import dayjs from 'dayjs';
import NextLink from 'next/link';
import { memo, useEffect, useMemo, useState, useTransition } from 'react';
import { ErrorBoundary } from 'react-error-boundary';
import { graphql, PreloadedQuery, useMutation, usePreloadedQuery, useQueryLoader } from 'react-relay';
import { toast } from 'react-toastify';
import { v7 as uuid } from 'uuid';

type Props = {
  queryReference: PreloadedQuery<guestStoreFrontSubscriptions_rootQuery, Record<string, unknown>>;
  onReloadRequired: () => void;
};

type PendingCancellationConfirmation = {
  subscriptionId: string;
  productTitle: string;
  mode: SupportedMarketplaceBookingSubscriptionCancellationModeDetails;
} | null;

const RootQuery = graphql`
  query guestStoreFrontSubscriptions_rootQuery($organizationCustomDomain: String!) {
    marketplacePurchases(
      first: 48
      where: { organizationCustomDomain: $organizationCustomDomain, includeMineOnly: true, lifecycleStates: [CANCELLED, DELETED, EXPIRED, PAYMENT_FAILED] }
      orderBy: [{ field: ACTIVITY_AT, direction: DESCENDING }]
    ) {
      edges {
        node {
          id
          sourceId
          sourceType
          sourceTypeName
          lifecycleStateName
          renewalStateName
          activityAt
          bookingFrom
          bookingUntil
          productTitle
          totalAmount
          currency
          bookingId
          creditQuantity
          isDeleted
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
    marketplaceBookingSubscriptionCancellationModes {
      type
      name
    }
    organizationPublic(customDomain: $organizationCustomDomain) {
      name
      marketplaceListingMetadata {
        title
        subTitle
      }
    }
    marketplaceBookingSubscriptions(
      first: 24
      where: { includeMineOnly: true, organizationCustomDomain: $organizationCustomDomain }
      orderBy: [{ field: NEXT_RENEWAL_AT, direction: ASCENDING }]
    ) {
      totalCount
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
            paymentMethod {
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
          }
        }
      }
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

const GuestStoreFrontSubscriptions = ({ queryReference, onReloadRequired }: Props) => {
  const rootData = usePreloadedQuery<guestStoreFrontSubscriptions_rootQuery>(RootQuery, queryReference);
  const { integratedPlatform } = useIntegratedPlatform();
  const { isCustomDomain, organizationCustomDomain } = useKnownParams();
  const [pendingCancellationConfirmation, setPendingCancellationConfirmation] = useState<PendingCancellationConfirmation>(null);
  const [commitDeleteMarketplaceBookingSubscription, isDeleteMarketplaceBookingSubscriptionInFlight] =
    useMutation<guestStoreFrontSubscriptions_deleteMarketplaceBookingSubscriptionMutation>(graphql`
      mutation guestStoreFrontSubscriptions_deleteMarketplaceBookingSubscriptionMutation($input: DeleteMarketplaceBookingSubscriptionInput!) {
        deleteMarketplaceBookingSubscription(input: $input) {
          cancellationError {
            code
            message
          }
          marketplaceBookingSubscription {
            id
            cancelAtPeriodEnd
            nextRenewalAt
            status {
              type
              name
            }
          }
        }
      }
    `);
  const subscriptions = useMemo(
    () => rootData.marketplaceBookingSubscriptions.edges.map((edge) => edge.node).filter((item): item is NonNullable<typeof item> => !!item),
    [rootData.marketplaceBookingSubscriptions.edges],
  );
  const pendingEntitlementPurchases = useMemo(() => rootData.entitlementPurchases.filter((purchase) => purchase.paymentStatus === 'PENDING'), [rootData.entitlementPurchases]);

  useEffect(() => {
    logCustomerPurchaseHubLoaded({
      logger,
      customerIdHash: 'current-customer',
      bookingCount: 0,
      subscriptionCount: rootData.marketplaceBookingSubscriptions.totalCount,
    });
  }, [rootData.marketplaceBookingSubscriptions.totalCount, subscriptions.length]);
  const immediateCancellationMode = useMemo((): SupportedMarketplaceBookingSubscriptionCancellationModeDetails | null => {
    const mode = rootData.marketplaceBookingSubscriptionCancellationModes.find((item) => item.type === 'IMMEDIATE');

    return mode ? toSupportedMarketplaceBookingSubscriptionCancellationModeDetails(mode.type, mode.name) : null;
  }, [rootData.marketplaceBookingSubscriptionCancellationModes]);
  const atPeriodEndCancellationMode = useMemo((): SupportedMarketplaceBookingSubscriptionCancellationModeDetails | null => {
    const mode = rootData.marketplaceBookingSubscriptionCancellationModes.find((item) => item.type === 'AT_PERIOD_END');

    return mode ? toSupportedMarketplaceBookingSubscriptionCancellationModeDetails(mode.type, mode.name) : null;
  }, [rootData.marketplaceBookingSubscriptionCancellationModes]);
  const handleDeleteMarketplaceBookingSubscriptionClick = (
    subscriptionId: string,
    productTitle: string,
    cancellationModeType: SupportedMarketplaceBookingSubscriptionCancellationMode,
  ) => {
    commitDeleteMarketplaceBookingSubscription({
      variables: {
        input: {
          clientMutationId: uuid(),
          id: subscriptionId,
          cancellationMode: cancellationModeType,
        },
      },
      onCompleted: (data, errors) => {
        const cancellationError = data?.deleteMarketplaceBookingSubscription?.cancellationError;
        if (cancellationError) {
          toast(<NotificationContent content={`Failed to update ${productTitle}. ${cancellationError.message}`} />, errorNotificationOptions);
          return;
        }
        if (errors && errors.length > 0) {
          toast(<NotificationContent content={`Failed to update ${productTitle}. ${getRelayErrorMessage(errors)}`} />, errorNotificationOptions);

          return;
        }

        onReloadRequired();
      },
      onError: (error) => {
        toast(<NotificationContent content={`Failed to update ${productTitle}. ${getRelayErrorMessage(error)}`} />, errorNotificationOptions);
      },
    });
  };
  const handleRequestImmediateCancellationClick = (
    subscriptionId: string,
    productTitle: string,
    cancellationMode: SupportedMarketplaceBookingSubscriptionCancellationModeDetails,
  ) => {
    setPendingCancellationConfirmation({
      subscriptionId,
      productTitle,
      mode: cancellationMode,
    });
  };
  const handleCancelImmediateCancellationClick = () => {
    setPendingCancellationConfirmation(null);
  };
  const handleConfirmImmediateCancellationClick = () => {
    if (!pendingCancellationConfirmation) {
      return;
    }

    handleDeleteMarketplaceBookingSubscriptionClick(
      pendingCancellationConfirmation.subscriptionId,
      pendingCancellationConfirmation.productTitle,
      pendingCancellationConfirmation.mode.type,
    );
    setPendingCancellationConfirmation(null);
  };

  return (
    <Box
      sx={{
        minHeight: '100vh',
        pb: 8,
        background: 'radial-gradient(circle at top left, rgba(46, 125, 50, 0.12), transparent 24%), radial-gradient(circle at top right, rgba(23, 93, 175, 0.1), transparent 20%)',
      }}
    >
      <Container maxWidth="xl" sx={{ pt: { xs: 3, md: 4 } }}>
        <Card
          sx={{
            borderRadius: 4,
            overflow: 'hidden',
            border: 1,
            borderColor: (theme) => alpha(theme.palette.success.main, 0.18),
            background: (theme) =>
              `linear-gradient(135deg, ${alpha(theme.palette.success.light, 0.12)} 0%, ${alpha(theme.palette.background.paper, 1)} 42%, ${alpha(theme.palette.info.light, 0.08)} 100%)`,
          }}
        >
          <CardContent sx={{ p: { xs: 2.5, md: 3.5 } }}>
            <CaptionIconTypography
              label="Marketplace subscriptions"
              sx={{
                letterSpacing: '0.08em',
                textTransform: 'uppercase',
                opacity: 0.66,
              }}
            />
            <LeadIconTypography label={`Your subscriptions at ${rootData.organizationPublic?.name ?? 'this store'}`} sx={{ mt: 0.75 }} />
            <BodyIconTypography
              label="Open any subscription to review the current cycle, payment progress, and cancellation options. Stopping a plan ends future billing, but issued invoices stay on record."
              sx={{ mt: 0.9, opacity: 0.82, maxWidth: 760 }}
            />

            <StackRow sx={{ mt: 2 }}>
              <Chip label={`${rootData.marketplaceBookingSubscriptions.totalCount} total`} color="success" variant="outlined" />
              {rootData.organizationPublic?.marketplaceListingMetadata.title ? (
                <Chip label={rootData.organizationPublic.marketplaceListingMetadata.title} variant="filled" />
              ) : null}
            </StackRow>
          </CardContent>
        </Card>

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
                        <DetailsRow label="Amount" value={`${purchase.amount} ${purchase.currency}`} />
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
          <CaptionIconTypography label="Subscriptions" sx={{ letterSpacing: '0.08em', textTransform: 'uppercase', opacity: 0.66 }} />
          <LeadIconTypography label="Current and past subscriptions" sx={{ mt: 0.5 }} />

          {subscriptions.length > 0 ? (
            <Box
              sx={{
                mt: 2,
                display: 'grid',
                gap: 1.5,
                gridTemplateColumns: {
                  xs: '1fr',
                  md: 'repeat(2, minmax(0, 1fr))',
                  xl: 'repeat(3, minmax(0, 1fr))',
                },
              }}
            >
              {subscriptions.map((subscription) => {
                const subscriptionLink = getMarketplaceSubscriptionDetailsLink(integratedPlatform, isCustomDomain, organizationCustomDomain, subscription.id);
                const latestRecurringBooking = [...subscription.recurringBookings].sort(
                  (left, right) => new Date(right.startDate).getTime() - new Date(left.startDate).getTime(),
                )[0];
                const paymentStatusType = subscription.marketplaceBooking.paymentStatus.type;
                const isConfirmed = paymentStatusType === 'CONFIRMED';
                const isPending = paymentStatusType === 'PENDING';
                const lifecycleDisplay = toMarketplaceBookingSubscriptionLifecycleDisplay({
                  autoRenew: subscription.autoRenew,
                  cancelAtPeriodEnd: subscription.cancelAtPeriodEnd,
                  isCancelled: subscription.status.type === 'CANCELLED',
                  statusType: subscription.status.type,
                  fallbackActiveLabel: subscription.status.name,
                });

                return (
                  <Link
                    key={subscription.id}
                    component={NextLink}
                    href={subscriptionLink}
                    underline="none"
                    color="inherit"
                    sx={{
                      display: 'block',
                      borderRadius: 3,
                      border: 1,
                      borderColor: (theme) => alpha(theme.palette.divider, 0.9),
                      bgcolor: (theme) => alpha(theme.palette.background.paper, 0.86),
                      backdropFilter: 'blur(10px)',
                      transition: 'transform 120ms ease, box-shadow 120ms ease, border-color 120ms ease',
                      '&:hover': {
                        transform: 'translateY(-2px)',
                        boxShadow: (theme) => theme.shadows[4],
                        borderColor: (theme) => theme.palette.success.main,
                      },
                    }}
                  >
                    <Box sx={{ p: 2.25 }}>
                      <StackRow
                        sx={{
                          justifyContent: 'space-between',
                          alignItems: 'flex-start',
                          flexWrap: 'nowrap',
                        }}
                      >
                        <Box>
                          <SmallIconTypography
                            label="Subscription"
                            sx={{
                              opacity: 0.62,
                              textTransform: 'uppercase',
                              letterSpacing: '0.06em',
                            }}
                          />
                          <SubtitleIconTypography label={subscription.marketplaceBooking.productVersion.listingMetadata.title ?? 'Subscription'} sx={{ mt: 0.4 }} />
                        </Box>
                        <Chip
                          size="small"
                          icon={<PaymentStatusIcon />}
                          label={subscription.status.type === 'CANCELLED' ? lifecycleDisplay.statusLabel : subscription.marketplaceBooking.paymentStatus.name}
                          color={isConfirmed ? 'success' : isPending ? 'warning' : 'default'}
                          variant={isConfirmed || isPending ? 'filled' : 'outlined'}
                        />
                      </StackRow>

                      <StackColumn spacing={1.1} sx={{ mt: 2 }}>
                        <StackRow sx={{ flexWrap: 'nowrap' }}>
                          <QuantityIcon fontSize="small" />
                          <BodyIconTypography label={`Quantity ${subscription.marketplaceBooking.quantity}`} sx={{ opacity: 0.88 }} />
                        </StackRow>
                        <DetailsRow
                          label="Current period"
                          value={latestRecurringBooking ? `${toStoredDate(latestRecurringBooking.startDate)} - ${toStoredDate(latestRecurringBooking.endDate)}` : 'Preparing cycle'}
                        />
                        <DetailsRow label="Started" value={toStoredDate(subscription.startedAt)} />
                        <DetailsRow
                          label="Next renewal"
                          value={subscription.nextRenewalAt ? toStoredDate(subscription.nextRenewalAt) : lifecycleDisplay.nextRenewalFallbackLabel}
                        />
                        <DetailsRow label="Cancellation" value={lifecycleDisplay.renewalLabel} />
                        <DetailsRow label="Payment method" value={subscription.marketplaceBooking.paymentMethod.name} />
                      </StackColumn>

                      {subscription.status.type === 'ACTIVE' ? (
                        <Box sx={{ mt: 2 }} onClick={(event) => event.preventDefault()}>
                          <Divider sx={{ mb: 2 }} />
                          <SubscriptionCancellationSection
                            cancelAtPeriodEnd={subscription.cancelAtPeriodEnd}
                            hasConfirmedPayment={subscription.marketplaceBooking.paymentStatus.type === 'CONFIRMED'}
                            isInFlight={isDeleteMarketplaceBookingSubscriptionInFlight}
                            immediateCancellationMode={immediateCancellationMode}
                            atPeriodEndCancellationMode={subscription.autoRenew ? atPeriodEndCancellationMode : null}
                            onImmediateCancellationClick={() =>
                              immediateCancellationMode
                                ? handleRequestImmediateCancellationClick(
                                    subscription.id,
                                    subscription.marketplaceBooking.productVersion.listingMetadata.title ?? 'Subscription',
                                    immediateCancellationMode,
                                  )
                                : undefined
                            }
                            onAtPeriodEndCancellationClick={() =>
                              atPeriodEndCancellationMode
                                ? handleDeleteMarketplaceBookingSubscriptionClick(
                                    subscription.id,
                                    subscription.marketplaceBooking.productVersion.listingMetadata.title ?? 'Subscription',
                                    atPeriodEndCancellationMode.type,
                                  )
                                : undefined
                            }
                          />
                        </Box>
                      ) : null}

                      <Divider sx={{ mt: 2 }} />

                      <StackRow sx={{ mt: 2, justifyContent: 'space-between', flexWrap: 'nowrap' }}>
                        <BodyIconTypography label="Open subscription" sx={{ color: 'primary.main', fontWeight: 600 }} />
                        <ChevronRightIcon fontSize="small" />
                      </StackRow>
                    </Box>
                  </Link>
                );
              })}
            </Box>
          ) : (
            <Card sx={{ mt: 2, borderRadius: 3, border: 1, borderColor: 'divider', boxShadow: 'none' }}>
              <CardContent sx={{ p: 2.5 }}>
                <BodyIconTypography label="You don't have any subscriptions yet." sx={{ opacity: 0.8 }} />
              </CardContent>
            </Card>
          )}
          <MarketplacePurchaseHistorySection
            items={rootData.marketplacePurchases.edges.map((edge) => edge.node).filter((item): item is NonNullable<typeof item> => !!item)}
            integratedPlatform={integratedPlatform}
            isCustomDomain={isCustomDomain}
            organizationCustomDomain={organizationCustomDomain}
          />
        </Box>
      </Container>

      <Dialog open={!!pendingCancellationConfirmation} onClose={handleCancelImmediateCancellationClick}>
        <DefaultDialogTitle title="Cancel subscription now" />
        <DialogContent sx={{ mt: 2 }}>
          <DialogContentText>
            {`Cancel ${pendingCancellationConfirmation?.productTitle ?? 'this subscription'} now? Future billing will stop right away. Previous invoices will still stay on record.`}
          </DialogContentText>
          <TwoButtonsDialogActions
            onPrimaryClicked={handleConfirmImmediateCancellationClick}
            onSecondaryClicked={handleCancelImmediateCancellationClick}
            primaryLabel="Cancel now"
            secondaryLabel="Keep subscription"
          />
        </DialogContent>
      </Dialog>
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
  const [triggerReloadId, setTriggerReloadId] = useState(uuid());
  const [, startTransition] = useTransition();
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
  }, [loadQuery, organizationCustomDomain, triggerReloadId]);

  const handleReloadRequired = () => {
    startTransition(() => {
      setTriggerReloadId(uuid());
    });
  };

  if (!queryReference) {
    return <Loading />;
  }

  return (
    <ErrorBoundary fallbackRender={({ error }) => <RelayError error={toRootError(error)} />}>
      <MemoGuestStoreFrontSubscriptions queryReference={queryReference} onReloadRequired={handleReloadRequired} />
    </ErrorBoundary>
  );
};

export default memo(GuestStoreFrontSubscriptionsWithRelay);
