import { formatRefundAmount } from '@/components/marketplaceRefund/refund-display';
import SubscriptionRefundHistory from './subscription-refund-history';
import { shouldHideUpcomingBookings } from './subscription-upcoming-bookings';
import { customerInvoiceUrl } from '@/components/booking/invoice-url';
import { ArrowLeftIcon, PaymentStatusIcon } from '@/components/icons';
import { getCustomerMarketplaceBookingsLink, getMarketplaceBookingDetailsLink, getMarketplaceBookingsLink, getMarketplaceProductLink } from '@/components/links';
import { Loading } from '@/components/loading';
import {
  SupportedMarketplaceBookingSubscriptionCancellationMode,
  SupportedMarketplaceBookingSubscriptionCancellationModeDetails,
  toSupportedMarketplaceBookingSubscriptionCancellationModeDetails,
} from '@/components/marketplaceProductSubscription/marketplace-booking-subscription-cancellation-mode';
import { toMarketplaceBookingSubscriptionLifecycleDisplay } from '@/components/marketplaceProductSubscription/marketplace-booking-subscription-lifecycle';
import { getResourceAssignmentPendingMessage } from '@/components/marketplaceProductSubscription/resource-assignment-status';
import SubscriptionCancellationSection from '@/components/marketplaceProductSubscription/subscription-cancellation-section';
import { errorNotificationOptions, NotificationContent } from '@/components/notification';
import { getCustomerFullName, getRelayErrorMessage, RelayError, toRootError, toStoredBookingTimeRange, useIntegratedPlatform } from '@skedular/shared';

import useKnownParams from '@/hooks/use-known-params';
import type { marketplaceProductSubscriptionDetails_deleteMarketplaceBookingSubscriptionMutation } from '@/queries/__generated__/marketplaceProductSubscriptionDetails_deleteMarketplaceBookingSubscriptionMutation.graphql';
import type { marketplaceProductSubscriptionDetails_relatedBookingsQuery } from '@/queries/__generated__/marketplaceProductSubscriptionDetails_relatedBookingsQuery.graphql';
import type { marketplaceProductSubscriptionDetails_rootQuery } from '@/queries/__generated__/marketplaceProductSubscriptionDetails_rootQuery.graphql';
import type { marketplaceProductSubscriptionDetails_createAutomaticPaymentRecoveryMutation } from '@/queries/__generated__/marketplaceProductSubscriptionDetails_createAutomaticPaymentRecoveryMutation.graphql';
import Accordion from '@mui/material/Accordion';
import AccordionDetails from '@mui/material/AccordionDetails';
import AccordionSummary from '@mui/material/AccordionSummary';
import Alert from '@mui/material/Alert';
import Box from '@mui/material/Box';
import Button from '@mui/material/Button';
import Card from '@mui/material/Card';
import CardContent from '@mui/material/CardContent';
import Chip from '@mui/material/Chip';
import Container from '@mui/material/Container';
import Dialog from '@mui/material/Dialog';
import DialogContent from '@mui/material/DialogContent';
import DialogContentText from '@mui/material/DialogContentText';
import Divider from '@mui/material/Divider';
import Link from '@mui/material/Link';
import TextField from '@mui/material/TextField';

import logger from '@/libs/logging';
import { logCustomerSelfServiceActionRejected, logCustomerSelfServiceActionStarted } from '@/libs/logging/aggregate-marketplace-telemetry';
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
import { useRouter } from 'next/navigation';
import { memo, ReactNode, useEffect, useMemo, useState } from 'react';
import { ErrorBoundary } from 'react-error-boundary';
import { graphql, PreloadedQuery, useLazyLoadQuery, useMutation, usePreloadedQuery, useQueryLoader, useSubscription } from 'react-relay';
import { toast } from 'react-toastify';
import { v7 as uuid } from 'uuid';
import MarketplaceProductBookingDetailsHero from '../marketplaceProductBooking/marketplace-product-booking-details-hero';
import MarketplaceProductBookingPaymentPanel from '../marketplaceProductBooking/marketplace-product-booking-payment-panel';
import MarketplaceRefundStatusCard from '../marketplaceProductBooking/marketplace-refund-status-card';
import { canRequestMarketplaceSubscriptionCancellation } from '../marketplaceProductBooking/marketplace-self-service-eligibility';
import { getSubscriptionOccurrenceModificationLabel } from './subscription-occurrence-display';
import { getFailureCleanupMessage } from '../marketplaceProductBooking/marketplace-booking-failure-eligibility';
import { type MarketplacePurchaseHistoryEvent, MarketplacePurchaseHistoryEventList } from '@/components/marketplacePurchaseHistory/marketplace-purchase-history-event-list';

const toCustomerSubscriptionCancellationErrorMessage = (message: string) =>
  message.toLowerCase().includes('cancellation') && message.toLowerCase().includes('not allowed')
    ? 'This subscription cannot be cancelled under the current cancellation policy.'
    : message;

type PendingCancellationConfirmation = {
  type: SupportedMarketplaceBookingSubscriptionCancellationMode;
  name: string;
  productTitle: string;
} | null;

const RootQuery = graphql`
  query marketplaceProductSubscriptionDetails_rootQuery($subscriptionId: String!) {
    marketplaceBookingSubscriptionCancellationModes {
      type
      name
    }
    marketplaceBookingSubscriptionRefundPreview(subscriptionId: $subscriptionId) {
      refundAmount
      baseAmount
      refundPercentage
      currencyToDisplay
      isRefundable
    }
    marketplaceBookingSubscription(id: $subscriptionId) {
      id
      history(first: 100) {
        edges {
          node {
            id
            type
            name
            occurredAt
            cancellationRequestedAt
            cancellationEffectiveAt
            paymentStatus
            refundStatus
            creditQuantity
            remainingCreditQuantity
            reason
          }
        }
      }
      cancellationPolicyOverridden
      cancellationOverrideReason
      cancellationAvailability {
        immediate {
          canCancel
          requiresReason
          isPolicyOverride
          unavailableReason
        }
        atPeriodEnd {
          canCancel
          requiresReason
          isPolicyOverride
          unavailableReason
        }
      }
      failure {
        id
        category {
          type
          name
        }
        customerAction {
          type
          name
        }
        resourceReleaseStatus {
          type
          name
        }
        accountingCleanupStatus {
          type
          name
        }
      }
      startedAt
      nextRenewalAt
      autoRenew
      cancelAtPeriodEnd
      automaticPaymentStatus {
        configured
        status
        currentPeriodEndsAt
        cancelAtPeriodEnd
      }
      weeklySelectedDays
      marketplaceBooking {
        id
        quantity
        totalAmountToDisplay
        invoiceUrl
        isPaymentRequired
        paymentExpiry
        productVersion {
          id
          listingMetadata {
            title
            subTitle
            about
            includedFeatures
          }
          featureImages {
            original {
              url
            }
          }
          organization {
            customerFacingTermsAndConditionsUrl
          }
        }
        bookingCheckoutSession {
          checkoutUrl
        }
        paymentMethod {
          type
          name
        }
        paymentStatus {
          type
          name
        }
      }
      refund {
        currency {
          type
          name
        }
        status {
          type
          name
        }
        requestedAt
        lastProcessedAt
        refundAmount
        refundPercentage
        currencyToDisplay
        reason
        lastError
        externalRefundNumber
        requestedByCustomerName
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
      status {
        type
        name
      }
      involvedCustomers {
        id
        name
        givenName
        middleName
        familyName
      }
      recurringBookings {
        id
        from
        until
        startDate
        endDate
        failure {
          id
          category {
            type
            name
          }
          customerAction {
            type
            name
          }
          resourceReleaseStatus {
            type
            name
          }
          accountingCleanupStatus {
            type
            name
          }
        }
        marketplaceBooking {
          id
          quantity
          totalAmountToDisplay
          invoiceUrl
          isPaymentRequired
          paymentExpiry
          productVersion {
            id
            listingMetadata {
              title
              subTitle
              about
              includedFeatures
            }
            featureImages {
              original {
                url
              }
            }
            organization {
              customerFacingTermsAndConditionsUrl
            }
          }
          bookingCheckoutSession {
            checkoutUrl
          }
          paymentMethod {
            type
            name
          }
          paymentStatus {
            type
            name
          }
        }
      }
      arrearsInvoices {
        invoiceNumber
        invoiceUrl
        billingPeriodStartInclusive
        billingPeriodEndExclusive
      }
    }
  }
`;

const CreateAutomaticPaymentRecoveryMutation = graphql`
  mutation marketplaceProductSubscriptionDetails_createAutomaticPaymentRecoveryMutation($input: CreateMarketplaceBookingSubscriptionAutomaticPaymentRecoveryInput!) {
    createMarketplaceBookingSubscriptionAutomaticPaymentRecovery(input: $input) {
      automaticPaymentRecoveryUrl
      error
      clientMutationId
    }
  }
`;

const RelatedBookingsQuery = graphql`
  query marketplaceProductSubscriptionDetails_relatedBookingsQuery(
    $organizationCustomDomain: String!
    $recurringBookingIds: [String!]
    $relatedBookingsFirst: Int!
    $hasRecurringBookings: Boolean!
  ) {
    bookings(
      first: $relatedBookingsFirst
      where: {
        includeMineOnly: true
        organizationCustomDomain: $organizationCustomDomain
        channel: MARKETPLACE
        recurringBookingIds: $recurringBookingIds
        upcomingAtLocation: true
      }
      orderBy: [{ field: FROM, direction: ASCENDING }]
    ) @include(if: $hasRecurringBookings) {
      totalCount
      edges {
        node {
          id
          recurringBooking {
            id
          }
          hasRecurringInstanceOverrides
          from
          until
          involvedLocations {
            name
          }
          bookingResources {
            resource {
              id
              name
            }
          }
          marketplaceBooking {
            quantity
            paymentStatus {
              type
              name
            }
          }
        }
      }
    }
    unresolved: bookings(
      first: $relatedBookingsFirst
      where: {
        includeMineOnly: true
        organizationCustomDomain: $organizationCustomDomain
        channel: MARKETPLACE
        recurringBookingIds: $recurringBookingIds
        locationTimeZoneUnresolved: true
      }
      orderBy: [{ field: FROM, direction: ASCENDING }]
    ) @include(if: $hasRecurringBookings) {
      totalCount
      edges {
        node {
          id
          from
          involvedLocations {
            name
          }
        }
      }
    }
  }
`;

const SubscriptionUpdates = graphql`
  subscription marketplaceProductSubscriptionDetails_subscription_Subscription($subscriptionId: String!) {
    marketplaceBookingSubscription(id: $subscriptionId) {
      id
      startedAt
      nextRenewalAt
      autoRenew
      cancelAtPeriodEnd
      automaticPaymentStatus {
        configured
        status
        currentPeriodEndsAt
        cancelAtPeriodEnd
      }
      weeklySelectedDays
      marketplaceBooking {
        id
        quantity
        totalAmountToDisplay
        invoiceUrl
        isPaymentRequired
        paymentExpiry
        productVersion {
          id
          listingMetadata {
            title
            subTitle
            about
            includedFeatures
          }
          featureImages {
            original {
              url
            }
          }
          organization {
            customerFacingTermsAndConditionsUrl
          }
        }
        bookingCheckoutSession {
          checkoutUrl
        }
        paymentMethod {
          type
          name
        }
        paymentStatus {
          type
          name
        }
      }
      refund {
        currency {
          type
          name
        }
        status {
          type
          name
        }
        requestedAt
        lastProcessedAt
        refundAmount
        refundPercentage
        currencyToDisplay
        reason
        lastError
        externalRefundNumber
        requestedByCustomerName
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
      status {
        type
        name
      }
      involvedCustomers {
        id
        name
        givenName
        middleName
        familyName
      }
      recurringBookings {
        id
        startDate
        endDate
        from
        until
        marketplaceBooking {
          id
          quantity
          totalAmountToDisplay
          invoiceUrl
          isPaymentRequired
          paymentExpiry
          productVersion {
            id
            listingMetadata {
              title
              subTitle
              about
              includedFeatures
            }
            featureImages {
              original {
                url
              }
            }
            organization {
              customerFacingTermsAndConditionsUrl
            }
          }
          bookingCheckoutSession {
            checkoutUrl
          }
          paymentMethod {
            type
            name
          }
          paymentStatus {
            type
            name
          }
        }
      }
      arrearsInvoices {
        invoiceNumber
        invoiceUrl
        billingPeriodStartInclusive
        billingPeriodEndExclusive
      }
    }
  }
`;

const MarketplaceProductSubscriptionDetails = ({
  queryReference,
}: {
  queryReference: PreloadedQuery<marketplaceProductSubscriptionDetails_rootQuery, Record<string, unknown>>;
}) => {
  const rootData = usePreloadedQuery<marketplaceProductSubscriptionDetails_rootQuery>(RootQuery, queryReference);
  const [commitDeleteMarketplaceBookingSubscription, isDeleteMarketplaceBookingSubscriptionInFlight] =
    useMutation<marketplaceProductSubscriptionDetails_deleteMarketplaceBookingSubscriptionMutation>(graphql`
      mutation marketplaceProductSubscriptionDetails_deleteMarketplaceBookingSubscriptionMutation($input: DeleteMarketplaceBookingSubscriptionInput!) {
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
  const router = useRouter();
  const { integratedPlatform } = useIntegratedPlatform();
  const { isCustomDomain, organizationCustomDomain } = useKnownParams();
  const [relatedBookingsFirst, setRelatedBookingsFirst] = useState(3);
  const [bookingRefreshKey, setBookingRefreshKey] = useState(0);
  useEffect(() => {
    const interval = window.setInterval(() => {
      if (document.visibilityState === 'visible') setBookingRefreshKey((current) => current + 1);
    }, 60_000);
    return () => window.clearInterval(interval);
  }, []);
  const subscription = rootData.marketplaceBookingSubscription;
  const [commitAutomaticPaymentRecovery, isAutomaticPaymentRecoveryInFlight] =
    useMutation<marketplaceProductSubscriptionDetails_createAutomaticPaymentRecoveryMutation>(CreateAutomaticPaymentRecoveryMutation);

  useSubscription({
    variables: { subscriptionId: subscription?.id ?? '' },
    subscription: SubscriptionUpdates,
  });

  const currentCycle = useMemo(
    () => [...(subscription?.recurringBookings ?? [])].sort((left, right) => new Date(right.startDate).getTime() - new Date(left.startDate).getTime())[0] ?? null,
    [subscription?.recurringBookings],
  );
  const recurringBookingIds = useMemo(() => subscription?.recurringBookings.map((item) => item.id) ?? [], [subscription?.recurringBookings]);
  const relatedBookingsData = useLazyLoadQuery<marketplaceProductSubscriptionDetails_relatedBookingsQuery>(
    RelatedBookingsQuery,
    {
      organizationCustomDomain,
      recurringBookingIds,
      relatedBookingsFirst,
      hasRecurringBookings: recurringBookingIds.length > 0,
    },
    {
      fetchPolicy: 'store-and-network',
      fetchKey: bookingRefreshKey,
    },
  );
  const relatedBookings = useMemo(
    () => relatedBookingsData.bookings?.edges.map((edge) => edge.node).filter((item): item is NonNullable<typeof item> => !!item) ?? [],
    [relatedBookingsData.bookings?.edges],
  );
  const displayMarketplaceBooking = currentCycle?.marketplaceBooking ?? subscription?.marketplaceBooking ?? null;
  const hideUpcomingBookings = shouldHideUpcomingBookings({
    isCancelled: subscription?.status.type === 'CANCELLED',
    hasRecurringBookings: recurringBookingIds.length > 0,
    upcomingCount: relatedBookingsData.bookings?.totalCount,
    unresolvedCount: relatedBookingsData.unresolved?.totalCount,
  });
  const weeklySelectedDaysSummary = subscription?.weeklySelectedDays.length ? subscription.weeklySelectedDays.map(toDayLabel).join(', ') : null;
  const lifecycleDisplay = subscription
    ? toMarketplaceBookingSubscriptionLifecycleDisplay({
        autoRenew: subscription.autoRenew,
        cancelAtPeriodEnd: subscription.cancelAtPeriodEnd,
        isCancelled: subscription.status.type === 'CANCELLED',
        statusType: subscription.status.type,
        fallbackActiveLabel: subscription.status.name,
      })
    : null;
  const nextRenewalLabel =
    subscription?.nextRenewalAt && subscription.autoRenew && !subscription.cancelAtPeriodEnd && subscription.status.type === 'ACTIVE'
      ? toStoredDate(subscription.nextRenewalAt)
      : (lifecycleDisplay?.nextRenewalFallbackLabel ?? 'Not scheduled');
  const renewalLabel =
    subscription?.autoRenew && !subscription.cancelAtPeriodEnd && subscription.status.type === 'ACTIVE'
      ? 'Renews automatically'
      : (lifecycleDisplay?.renewalLabel ?? 'Not scheduled');
  const productVersion = displayMarketplaceBooking?.productVersion ?? null;
  const productTitle = productVersion?.listingMetadata.title ?? 'subscription';
  const automaticPaymentNeedsRecovery = ['PAST_DUE', 'ACTION_REQUIRED', 'FINALIZATION_FAILED', 'INCOMPLETE'].includes(subscription?.automaticPaymentStatus?.status ?? '');
  const recoverAutomaticPayment = () => {
    if (!subscription) return;
    commitAutomaticPaymentRecovery({
      variables: {
        input: {
          clientMutationId: subscription.id,
          subscriptionId: subscription.id,
          returnUrl: typeof window === 'undefined' ? '/' : window.location.href,
        },
      },
      onCompleted: (response) => {
        const result = response.createMarketplaceBookingSubscriptionAutomaticPaymentRecovery;
        if (result.error) toast(<NotificationContent content={result.error} />, errorNotificationOptions);
        else if (result.automaticPaymentRecoveryUrl) window.location.assign(result.automaticPaymentRecoveryUrl);
        else toast(<NotificationContent content="Automatic payment recovery is not available for this subscription." />, errorNotificationOptions);
      },
    });
  };
  const hasConfirmedCurrentCyclePayment = displayMarketplaceBooking?.paymentStatus.type === 'CONFIRMED';
  const cancellationModes = rootData.marketplaceBookingSubscriptionCancellationModes;
  const [pendingCancellationConfirmation, setPendingCancellationConfirmation] = useState<PendingCancellationConfirmation>(null);
  const [cancellationOverrideReason, setCancellationOverrideReason] = useState('');
  const canCancelImmediately = subscription?.cancellationAvailability.immediate.canCancel === true;
  const canCancelAtPeriodEnd = subscription?.cancellationAvailability.atPeriodEnd.canCancel === true;
  const subscriptionAutoRenew = subscription?.autoRenew === true;
  const immediateCancellationMode = useMemo((): SupportedMarketplaceBookingSubscriptionCancellationModeDetails | null => {
    if (!canCancelImmediately) {
      return null;
    }
    const mode = cancellationModes.find((item) => item.type === 'IMMEDIATE');

    return mode ? toSupportedMarketplaceBookingSubscriptionCancellationModeDetails(mode.type, mode.name) : null;
  }, [cancellationModes, canCancelImmediately]);
  const atPeriodEndCancellationMode = useMemo((): SupportedMarketplaceBookingSubscriptionCancellationModeDetails | null => {
    if (!subscriptionAutoRenew || !canCancelAtPeriodEnd) {
      return null;
    }

    const mode = cancellationModes.find((item) => item.type === 'AT_PERIOD_END');

    return mode ? toSupportedMarketplaceBookingSubscriptionCancellationModeDetails(mode.type, mode.name) : null;
  }, [cancellationModes, subscriptionAutoRenew, canCancelAtPeriodEnd]);
  const handleDeleteMarketplaceBookingSubscriptionClick = (cancellationModeType: SupportedMarketplaceBookingSubscriptionCancellationMode) => {
    if (!subscription) {
      return;
    }

    logCustomerSelfServiceActionStarted({
      logger,
      actionType: `cancel_subscription_${cancellationModeType.toLowerCase()}`,
      purchaseId: subscription.id,
      purchaseType: 'subscription',
    });

    commitDeleteMarketplaceBookingSubscription({
      variables: {
        input: {
          clientMutationId: uuid(),
          id: subscription.id,
          cancellationMode: cancellationModeType,
          cancellationOverrideReason:
            cancellationModeType === 'IMMEDIATE' && subscription.cancellationAvailability.immediate.requiresReason ? cancellationOverrideReason.trim() : null,
        },
      },
      onCompleted: (data, errors) => {
        const cancellationError = data?.deleteMarketplaceBookingSubscription?.cancellationError;
        if (cancellationError) {
          toast(
            <NotificationContent content={`Failed to cancel subscription. ${toCustomerSubscriptionCancellationErrorMessage(cancellationError.message)}`} />,
            errorNotificationOptions,
          );
          return;
        }
        if (errors && errors.length > 0) {
          logCustomerSelfServiceActionRejected({
            logger,
            actionType: `cancel_subscription_${cancellationModeType.toLowerCase()}`,
            purchaseType: 'subscription',
            reasonCode: getRelayErrorMessage(errors),
          });
          toast(
            <NotificationContent content={`Failed to update ${productTitle}. ${toCustomerSubscriptionCancellationErrorMessage(getRelayErrorMessage(errors))}`} />,
            errorNotificationOptions,
          );

          return;
        }

        router.refresh();
      },
      onError: (error) => {
        logCustomerSelfServiceActionRejected({
          logger,
          actionType: `cancel_subscription_${cancellationModeType.toLowerCase()}`,
          purchaseType: 'subscription',
          reasonCode: getRelayErrorMessage(error),
        });
        toast(
          <NotificationContent content={`Failed to update ${productTitle}. ${toCustomerSubscriptionCancellationErrorMessage(getRelayErrorMessage(error))}`} />,
          errorNotificationOptions,
        );
      },
    });
  };
  const handleRequestCancellationClick = (mode: SupportedMarketplaceBookingSubscriptionCancellationModeDetails | null) => {
    if (!mode) {
      return;
    }

    setPendingCancellationConfirmation({
      type: mode.type,
      name: mode.name,
      productTitle,
    });
  };
  const handleCancelImmediateCancellationClick = () => {
    setPendingCancellationConfirmation(null);
  };
  const handleConfirmImmediateCancellationClick = () => {
    if (!pendingCancellationConfirmation) {
      return;
    }

    handleDeleteMarketplaceBookingSubscriptionClick(pendingCancellationConfirmation.type);
    setPendingCancellationConfirmation(null);
  };

  return (
    <Box
      sx={{
        minHeight: '100vh',
        pb: 8,
        background:
          'radial-gradient(circle at top left, rgba(23, 93, 175, 0.14), transparent 28%), radial-gradient(circle at top right, rgba(255, 159, 67, 0.12), transparent 22%)',
      }}
    >
      <Container maxWidth="xl" sx={{ pt: { xs: 3, md: 4 } }}>
        <Button variant="text" onClick={() => router.back()} sx={{ textTransform: 'none', px: 0, mb: 2 }}>
          <StackRow spacing={0.5} sx={{ flexWrap: 'nowrap' }}>
            <ArrowLeftIcon fontSize="small" />
            <BodyIconTypography label="Back" />
          </StackRow>
        </Button>

        {productVersion ? (
          <MarketplaceProductBookingDetailsHero
            compact
            about={productVersion.listingMetadata.about}
            imageUrl={productVersion.featureImages[0]?.original?.url}
            includedFeatures={productVersion.listingMetadata.includedFeatures}
            subTitle={productVersion.listingMetadata.subTitle}
            title={productVersion.listingMetadata.title}
          />
        ) : null}

        {!subscription ? (
          <Alert severity="info" sx={{ mt: 2, borderRadius: 3 }}>
            We couldn&apos;t find this subscription anymore.
          </Alert>
        ) : !displayMarketplaceBooking ? (
          <Box
            sx={{
              mt: 1,
              display: 'grid',
              gap: { xs: 3, lg: 4 },
              gridTemplateColumns: { xs: '1fr', lg: 'minmax(0, 1.15fr) 380px' },
              alignItems: 'start',
            }}
          >
            <Card
              sx={{
                borderRadius: 4,
                border: 1,
                borderColor: (theme) => theme.palette.divider,
              }}
            >
              <CardContent sx={{ p: { xs: 2.5, md: 3 } }}>
                <CaptionIconTypography
                  label="Subscription details"
                  sx={{
                    letterSpacing: '0.08em',
                    textTransform: 'uppercase',
                    opacity: 0.66,
                  }}
                />
                <LeadIconTypography label="Preparing subscription details" sx={{ mt: 1 }} />
                <BodyIconTypography label="We’re still preparing the current cycle details and payment state for this subscription." sx={{ mt: 1, opacity: 0.82 }} />

                <StackRow sx={{ mt: 2, rowGap: 1 }}>
                  <Chip label={lifecycleDisplay?.statusLabel ?? subscription.status.name} color={lifecycleDisplay?.statusColor ?? 'default'} />
                </StackRow>

                <StackColumn spacing={2} sx={{ mt: 3 }}>
                  {currentCycle ? <DetailsRow label="Booking time" value={toStoredBookingTimeRange(currentCycle.from, currentCycle.until)} /> : null}
                  <DetailsRow
                    label="Next renewal"
                    value={
                      subscription.nextRenewalAt && subscription.autoRenew && !subscription.cancelAtPeriodEnd && subscription.status.type === 'ACTIVE'
                        ? toStoredDate(subscription.nextRenewalAt)
                        : (lifecycleDisplay?.nextRenewalFallbackLabel ?? 'Not scheduled')
                    }
                  />
                  <DetailsRow label="Booked for" value={subscription.involvedCustomers.map((item) => getCustomerFullName(item)).join(', ') || 'Not available'} />
                  <DetailsRow label="Renewal" value={lifecycleDisplay?.renewalLabel ?? (subscription.autoRenew ? 'Auto-renew on' : 'Ends after this period')} />
                  {subscription.automaticPaymentStatus?.configured ? (
                    <DetailsRow label="Automatic payment" value={subscription.automaticPaymentStatus.status.replaceAll('_', ' ').toLowerCase()} />
                  ) : null}
                  {automaticPaymentNeedsRecovery ? (
                    <Button variant="outlined" onClick={recoverAutomaticPayment} disabled={isAutomaticPaymentRecoveryInFlight} sx={{ textTransform: 'none' }}>
                      Resolve automatic payment
                    </Button>
                  ) : null}
                  {subscription.cancellationPolicyOverridden ? (
                    <DetailsRow label="Cancellation reason" value={subscription.cancellationOverrideReason ?? 'Policy overridden'} />
                  ) : null}
                  {weeklySelectedDaysSummary ? <DetailsRow label="Weekly selected days" value={weeklySelectedDaysSummary} /> : null}
                </StackColumn>
              </CardContent>
            </Card>

            <Card
              sx={{
                borderRadius: 4,
                border: 1,
                borderColor: (theme) => theme.palette.divider,
              }}
            >
              <CardContent sx={{ p: 2.5 }}>
                <CaptionIconTypography
                  label="Payment progress"
                  sx={{
                    letterSpacing: '0.08em',
                    textTransform: 'uppercase',
                    opacity: 0.68,
                  }}
                />
                <LeadIconTypography label="Setting up payment" sx={{ mt: 1 }} />
                <BodyIconTypography label="This page updates automatically as soon as the current subscription cycle and payment link are ready." sx={{ mt: 1, opacity: 0.82 }} />
              </CardContent>
            </Card>
          </Box>
        ) : (
          <Box
            sx={{
              mt: 1,
              display: 'grid',
              gap: { xs: 3, lg: 4 },
              gridTemplateColumns: { xs: '1fr', lg: 'minmax(0, 1.15fr) 380px' },
              gridTemplateAreas: {
                xs: '"summary" "billing" "bookings"',
                lg: '"summary billing" "bookings billing"',
              },
              alignItems: 'start',
            }}
          >
            <Card
              sx={{
                gridArea: 'summary',
                borderRadius: 4,
                border: 1,
                borderColor: (theme) => theme.palette.divider,
              }}
            >
              <CardContent sx={{ p: { xs: 2.5, md: 3 } }}>
                <CaptionIconTypography
                  label="Subscription details"
                  sx={{
                    letterSpacing: '0.08em',
                    textTransform: 'uppercase',
                    opacity: 0.66,
                  }}
                />
                <LeadIconTypography label="Your subscription" sx={{ mt: 1 }} />

                <StackRow sx={{ mt: 2, rowGap: 1 }}>
                  <Chip label={lifecycleDisplay?.statusLabel ?? subscription.status.name} color={lifecycleDisplay?.statusColor ?? 'default'} />
                  <Chip label={displayMarketplaceBooking.paymentMethod.name} variant="outlined" />
                </StackRow>
                {hideUpcomingBookings ? (
                  <Link
                    component={NextLink}
                    href={
                      organizationCustomDomain
                        ? getMarketplaceBookingsLink(integratedPlatform, isCustomDomain, organizationCustomDomain)
                        : getCustomerMarketplaceBookingsLink(integratedPlatform)
                    }
                    sx={{ display: 'inline-flex', mt: 2 }}
                  >
                    View recent bookings
                  </Link>
                ) : null}

                <Divider sx={{ my: 2.5 }} />

                {subscription.failure ? (
                  <Alert severity="warning" sx={{ mb: 2.5, borderRadius: 3 }}>
                    <SubtitleIconTypography label={subscription.failure.category.name} />
                    <BodyIconTypography label={subscription.failure.customerAction.name} sx={{ mt: 0.5 }} />
                    <BodyIconTypography label={getFailureCleanupMessage(subscription.failure)} sx={{ mt: 0.5 }} />
                  </Alert>
                ) : null}

                {subscription.refund ? (
                  <MarketplaceRefundStatusCard
                    entityLabel="subscription"
                    hasInvoice={Boolean(displayMarketplaceBooking.invoiceUrl) || (subscription.arrearsInvoices?.length ?? 0) > 0}
                    isCancelAtPeriodEnd={subscription.cancelAtPeriodEnd}
                    isCancelled={subscription.status.type === 'CANCELLED'}
                    isPaymentRequired={displayMarketplaceBooking.isPaymentRequired}
                    paymentStatusType={displayMarketplaceBooking.paymentStatus.type}
                    refund={subscription.refund}
                    showTimeline={false}
                  />
                ) : null}

                <Box
                  sx={{
                    mt: subscription.refund ? 3 : 0,
                    display: 'grid',
                    gridTemplateColumns: {
                      xs: '1fr',
                      sm: 'repeat(2, minmax(0, 1fr))',
                    },
                    gap: 2.5,
                  }}
                >
                  {currentCycle ? <DetailsRow label="Current period" value={`${toStoredDate(currentCycle.startDate)} - ${toStoredDate(currentCycle.endDate)}`} /> : null}
                  {currentCycle ? <DetailsRow label="Booking time" value={toStoredBookingTimeRange(currentCycle.from, currentCycle.until)} /> : null}
                  <DetailsRow label="Next renewal" value={nextRenewalLabel} />
                  <DetailsRow label="Booked for" value={subscription.involvedCustomers.map((item) => getCustomerFullName(item)).join(', ') || 'Not available'} />
                  <DetailsRow label="Started" value={toStoredDate(subscription.startedAt)} />
                  <DetailsRow label="Quantity" value={`${displayMarketplaceBooking.quantity}`} />
                  {renewalLabel !== nextRenewalLabel ? <DetailsRow label="Renewal" value={renewalLabel} /> : null}
                  {subscription.automaticPaymentStatus?.configured ? (
                    <DetailsRow
                      label="Automatic payment"
                      value={subscription.automaticPaymentStatus.status === 'ACTIVE' ? 'Enabled' : subscription.automaticPaymentStatus.status.replaceAll('_', ' ').toLowerCase()}
                    />
                  ) : null}
                  {automaticPaymentNeedsRecovery ? (
                    <Button variant="outlined" onClick={recoverAutomaticPayment} disabled={isAutomaticPaymentRecoveryInFlight} sx={{ textTransform: 'none' }}>
                      Resolve automatic payment
                    </Button>
                  ) : null}
                  {subscription.cancellationPolicyOverridden ? (
                    <DetailsRow label="Cancellation reason" value={subscription.cancellationOverrideReason ?? 'Policy overridden'} />
                  ) : null}
                  {weeklySelectedDaysSummary ? <DetailsRow label="Weekly selected days" value={weeklySelectedDaysSummary} /> : null}
                  {productVersion ? (
                    <DetailsRow
                      label="Product"
                      value={
                        <Link
                          component={NextLink}
                          href={getMarketplaceProductLink(integratedPlatform, isCustomDomain, organizationCustomDomain, productVersion.id)}
                          underline="none"
                          color="inherit"
                          sx={{
                            display: 'inline-flex',
                            width: 'fit-content',
                            px: 1.25,
                            py: 0.75,
                            borderRadius: 2,
                            bgcolor: (theme) => theme.palette.action.hover,
                            border: 1,
                            borderColor: (theme) => theme.palette.divider,
                            transition: 'background-color 120ms ease, border-color 120ms ease, transform 120ms ease',
                            '&:hover': {
                              bgcolor: (theme) => theme.palette.action.selected,
                              borderColor: (theme) => theme.palette.primary.main,
                              transform: 'translateY(-1px)',
                            },
                          }}
                        >
                          <SubtitleIconTypography label={productVersion.listingMetadata.title ?? 'View product'} />
                        </Link>
                      }
                    />
                  ) : null}
                  {productVersion?.organization.customerFacingTermsAndConditionsUrl ? (
                    <DetailsRow
                      label="Terms and conditions"
                      value={
                        <Link href={productVersion.organization.customerFacingTermsAndConditionsUrl} target="_blank" rel="noreferrer" underline="hover">
                          Review pricing terms and conditions
                        </Link>
                      }
                    />
                  ) : null}
                </Box>
              </CardContent>
            </Card>
            {!hideUpcomingBookings ? (
              <Card sx={{ gridArea: 'bookings', borderRadius: 4, border: 1, borderColor: 'divider' }}>
                <CardContent sx={{ p: { xs: 2.5, md: 3 } }}>
                  <Box>
                    <CaptionIconTypography
                      label="Upcoming bookings"
                      sx={{
                        letterSpacing: '0.08em',
                        textTransform: 'uppercase',
                        opacity: 0.66,
                      }}
                    />
                    <LeadIconTypography label={`Your upcoming bookings (${relatedBookingsData.bookings?.totalCount ?? 0})`} sx={{ mt: 0.75 }} />
                    <SmallIconTypography label="Times are shown in each location's local time." sx={{ color: 'text.secondary', mt: 0.5 }} />
                    {relatedBookings.length > 0 ? (
                      <>
                        <Box
                          sx={{
                            mt: 2,
                            display: 'grid',
                            gap: 1.25,
                            gridTemplateColumns: '1fr',
                          }}
                        >
                          {relatedBookings.map((booking, bookingIndex) => {
                            const bookingLink = getMarketplaceBookingDetailsLink(integratedPlatform, isCustomDomain, organizationCustomDomain, booking.id);
                            const locationLabel = booking.involvedLocations[0]?.name ?? 'Location to be confirmed';
                            const resourcesLabel = booking.bookingResources.map((item) => item.resource.name).join(', ') || 'Assigned later';
                            const isResourceAssignmentPending = booking.bookingResources.length === 0;
                            const isConfirmed = booking.marketplaceBooking?.paymentStatus.type === 'CONFIRMED';

                            return (
                              <Link
                                key={booking.id}
                                component={NextLink}
                                href={bookingLink}
                                underline="none"
                                color="inherit"
                                sx={{
                                  display: 'block',
                                  borderRadius: 3,
                                  border: 1,
                                  borderColor: (theme) => theme.palette.divider,
                                  bgcolor: (theme) => theme.palette.background.paper,
                                  transition: 'transform 120ms ease, box-shadow 120ms ease, border-color 120ms ease',
                                  '&:focus-visible': {
                                    outline: '3px solid',
                                    outlineColor: 'primary.main',
                                    outlineOffset: 2,
                                  },
                                  '&:hover': {
                                    transform: 'translateY(-2px)',
                                    boxShadow: (theme) => theme.shadows[3],
                                    borderColor: (theme) => theme.palette.primary.main,
                                  },
                                }}
                              >
                                <Box
                                  sx={{
                                    p: 1.5,
                                    pr: 4,
                                    position: 'relative',
                                    display: 'flex',
                                    gap: 2,
                                    alignItems: 'center',
                                    flexWrap: 'wrap',
                                  }}
                                >
                                  <Box sx={{ minWidth: 62, textAlign: 'center' }}>
                                    <SmallIconTypography
                                      label={dayjs.utc(booking.from).format('ddd')}
                                      sx={{
                                        textTransform: 'uppercase',
                                        color: 'text.secondary',
                                      }}
                                    />
                                    <SubtitleIconTypography label={dayjs.utc(booking.from).format('D MMM')} />
                                  </Box>
                                  <Box sx={{ flex: '1 1 180px', minWidth: 0 }}>
                                    <SubtitleIconTypography label={toStoredBookingTimeRange(booking.from, booking.until) || 'All day'} />
                                    <BodyIconTypography
                                      label={`${locationLabel} · ${resourcesLabel}`}
                                      sx={{
                                        color: 'text.secondary',
                                        overflowWrap: 'anywhere',
                                      }}
                                    />
                                    {(booking.marketplaceBooking?.quantity ?? displayMarketplaceBooking.quantity) !== 1 ? (
                                      <SmallIconTypography label={`Quantity ${booking.marketplaceBooking?.quantity ?? displayMarketplaceBooking.quantity}`} />
                                    ) : null}
                                    {isResourceAssignmentPending ? (
                                      <SmallIconTypography label={getResourceAssignmentPendingMessage(Boolean(booking.hasRecurringInstanceOverrides))} />
                                    ) : null}
                                  </Box>
                                  <StackRow sx={{ gap: 0.75, flexWrap: 'wrap' }}>
                                    {bookingIndex === 0 ? <Chip size="small" label="Next or in progress" color="primary" /> : null}
                                    {isResourceAssignmentPending ? <Chip size="small" label="Awaiting assignment" color="warning" variant="outlined" /> : null}
                                    {getSubscriptionOccurrenceModificationLabel(booking.hasRecurringInstanceOverrides) ? (
                                      <Chip size="small" label={getSubscriptionOccurrenceModificationLabel(booking.hasRecurringInstanceOverrides)!} variant="outlined" />
                                    ) : null}
                                    {!isConfirmed ? (
                                      <Chip
                                        size="small"
                                        icon={<PaymentStatusIcon />}
                                        label={booking.marketplaceBooking?.paymentStatus.name ?? displayMarketplaceBooking.paymentStatus.name}
                                        variant="outlined"
                                      />
                                    ) : null}
                                  </StackRow>
                                  <Box
                                    component="span"
                                    aria-hidden="true"
                                    sx={{
                                      position: 'absolute',
                                      right: 12,
                                      top: '50%',
                                      transform: 'translateY(-50%)',
                                    }}
                                  >
                                    →
                                  </Box>
                                </Box>
                              </Link>
                            );
                          })}
                        </Box>

                        {(relatedBookingsData.bookings?.totalCount ?? 0) > relatedBookings.length ? (
                          <Button variant="text" onClick={() => setRelatedBookingsFirst((current) => current + 8)} sx={{ mt: 1.5, textTransform: 'none', px: 0 }}>
                            Show more bookings
                          </Button>
                        ) : null}
                      </>
                    ) : (
                      <Box sx={{ mt: 2, p: 2, borderRadius: 2, bgcolor: 'action.hover' }}>
                        <BodyIconTypography
                          label={
                            subscription.status.type === 'CANCELLED'
                              ? 'No recent bookings remain for this canceled subscription. Earlier bookings are still available in your booking history.'
                              : 'No bookings are available for this subscription yet.'
                          }
                          sx={{ opacity: 0.8 }}
                        />
                      </Box>
                    )}
                    {relatedBookingsData.unresolved?.totalCount ? (
                      <Alert severity="warning" sx={{ mt: 2 }}>
                        <BodyIconTypography
                          label={`We cannot determine whether ${relatedBookingsData.unresolved.totalCount} booking(s) have ended because their location time zone is missing, conflicting, or in a repeated daylight-saving hour. Contact the space if this does not resolve.`}
                        />
                        <StackColumn spacing={0.5} sx={{ mt: 1 }}>
                          {relatedBookingsData.unresolved.edges.map(({ node }) =>
                            node ? (
                              <Link
                                key={node.id}
                                component={NextLink}
                                href={getMarketplaceBookingDetailsLink(integratedPlatform, isCustomDomain, organizationCustomDomain, node.id)}
                              >
                                {toStoredDate(node.from)} · {node.involvedLocations[0]?.name ?? 'Location not available'}
                              </Link>
                            ) : null,
                          )}
                        </StackColumn>
                        {relatedBookingsData.unresolved.totalCount > relatedBookingsData.unresolved.edges.length ? (
                          <Button onClick={() => setRelatedBookingsFirst((current) => current + 8)} sx={{ mt: 1, textTransform: 'none' }}>
                            Show more bookings needing review
                          </Button>
                        ) : null}
                      </Alert>
                    ) : null}
                  </Box>
                </CardContent>
              </Card>
            ) : null}

            <Box sx={{ gridArea: 'billing', minWidth: 0, display: 'flex', flexDirection: 'column', gap: 2 }}>
              {subscription.status.type !== 'CANCELLED' ? (
                <MarketplaceProductBookingPaymentPanel
                  checkoutUrl={displayMarketplaceBooking.bookingCheckoutSession?.checkoutUrl ?? null}
                  ctaLabel="Pay for plan"
                  entityLabel="subscription"
                  heading="Billing"
                  paymentMethodLabel={displayMarketplaceBooking.paymentMethod.name}
                  currentChargeLabel={displayMarketplaceBooking.isPaymentRequired ? displayMarketplaceBooking.totalAmountToDisplay : null}
                  renewalMayChange={subscription.autoRenew && !subscription.cancelAtPeriodEnd && subscription.status.type === 'ACTIVE'}
                  invoices={subscription.arrearsInvoices ?? []}
                  invoiceUrl={displayMarketplaceBooking.invoiceUrl ?? null}
                  isPaymentRequired={displayMarketplaceBooking.isPaymentRequired}
                  pendingStatusMessage="Payment status: Pending. The first invoice for this subscription period is ready here now and can be paid using the selected payment method."
                  paymentExpiry={displayMarketplaceBooking.paymentExpiry}
                  paymentMethodType={displayMarketplaceBooking.paymentMethod.type}
                  paymentStatusLabel={displayMarketplaceBooking.paymentStatus.name}
                  paymentStatusType={displayMarketplaceBooking.paymentStatus.type}
                />
              ) : null}
              {subscription.status.type === 'ACTIVE' ? (
                <Accordion
                  disableGutters
                  sx={{
                    borderRadius: 3,
                    border: 1,
                    borderColor: 'divider',
                    overflow: 'hidden',
                    '&:before': { display: 'none' },
                  }}
                >
                  <AccordionSummary expandIcon={<span aria-hidden="true">⌄</span>}>
                    <SubtitleIconTypography label="Manage subscription" />
                  </AccordionSummary>
                  <AccordionDetails>
                    {subscription.status.type === 'ACTIVE' && !immediateCancellationMode && !atPeriodEndCancellationMode ? (
                      <Alert severity="info" sx={{ mt: 2, borderRadius: 3 }}>
                        {subscription.cancellationAvailability.immediate.unavailableReason ??
                          subscription.cancellationAvailability.atPeriodEnd.unavailableReason ??
                          'This subscription cannot be cancelled at the moment.'}
                      </Alert>
                    ) : null}

                    {canRequestMarketplaceSubscriptionCancellation({
                      isActive: subscription.status.type === 'ACTIVE',
                      cancellationModeAvailable: Boolean(immediateCancellationMode || atPeriodEndCancellationMode),
                    }) ? (
                      <StackColumn spacing={2}>
                        <SubscriptionCancellationSection
                          cancelAtPeriodEnd={subscription.cancelAtPeriodEnd}
                          periodEndLabel={currentCycle ? toStoredDate(currentCycle.endDate) : undefined}
                          hasConfirmedPayment={hasConfirmedCurrentCyclePayment}
                          isInFlight={isDeleteMarketplaceBookingSubscriptionInFlight}
                          immediateCancellationMode={immediateCancellationMode}
                          atPeriodEndCancellationMode={atPeriodEndCancellationMode}
                          onImmediateCancellationClick={() => handleRequestCancellationClick(immediateCancellationMode)}
                          onAtPeriodEndCancellationClick={() => handleRequestCancellationClick(atPeriodEndCancellationMode)}
                        />
                        <Divider />
                      </StackColumn>
                    ) : null}
                  </AccordionDetails>
                </Accordion>
              ) : null}
              <SubscriptionRefundHistory refund={subscription.refund} />
              {subscription.recurringBookings.some((item) => subscription.status.type === 'CANCELLED' || item.id !== currentCycle?.id) ? (
                <Accordion disableGutters>
                  <AccordionSummary expandIcon={<span aria-hidden="true">⌄</span>}>
                    <SubtitleIconTypography label={subscription.status.type === 'CANCELLED' ? 'Subscription periods' : 'Previous periods'} />
                  </AccordionSummary>
                  <AccordionDetails>
                    <Box>
                      <StackColumn spacing={0} sx={{ mt: 1.5 }}>
                        {[...subscription.recurringBookings]
                          .filter((item) => subscription.status.type === 'CANCELLED' || item.id !== currentCycle?.id)
                          .sort((left, right) => new Date(right.startDate).getTime() - new Date(left.startDate).getTime())
                          .map((recurringBooking, recurringBookingIndex, recurringBookings) => {
                            const isCurrentCycle = recurringBooking.id === currentCycle?.id;

                            return (
                              <StackColumn key={recurringBooking.id} spacing={0}>
                                <Box sx={{ py: 1.75 }}>
                                  <StackRow
                                    sx={{
                                      justifyContent: 'space-between',
                                      alignItems: 'flex-start',
                                      flexWrap: 'nowrap',
                                      gap: 2,
                                    }}
                                  >
                                    <Box>
                                      <SmallIconTypography
                                        label={isCurrentCycle ? 'Current period' : 'Subscription period'}
                                        sx={{
                                          opacity: 0.62,
                                          textTransform: 'uppercase',
                                          letterSpacing: '0.06em',
                                        }}
                                      />
                                      <SubtitleIconTypography label={`${toStoredDate(recurringBooking.startDate)} - ${toStoredDate(recurringBooking.endDate)}`} sx={{ mt: 0.35 }} />
                                    </Box>
                                    <Chip
                                      size="small"
                                      icon={<PaymentStatusIcon />}
                                      label={
                                        isCurrentCycle
                                          ? subscription.status.type === 'CANCELLED'
                                            ? (lifecycleDisplay?.statusLabel ?? subscription.status.name)
                                            : displayMarketplaceBooking.paymentStatus.name
                                          : (recurringBooking.marketplaceBooking?.paymentStatus.name ?? 'Preparing')
                                      }
                                      color={isCurrentCycle && displayMarketplaceBooking.paymentStatus.type === 'CONFIRMED' ? 'success' : 'default'}
                                      variant={isCurrentCycle && displayMarketplaceBooking.paymentStatus.type === 'CONFIRMED' ? 'filled' : 'outlined'}
                                    />
                                  </StackRow>
                                  {recurringBooking.failure ? (
                                    <StackColumn spacing={0.35} sx={{ mt: 0.75 }}>
                                      <BodyIconTypography
                                        label={`${recurringBooking.failure.category.name}: ${recurringBooking.failure.customerAction.name}`}
                                        sx={{ color: 'warning.main' }}
                                      />
                                      <BodyIconTypography label={getFailureCleanupMessage(recurringBooking.failure)} sx={{ color: 'warning.main' }} />
                                    </StackColumn>
                                  ) : null}
                                  {recurringBooking.marketplaceBooking?.invoiceUrl ? (
                                    <Link
                                      href={customerInvoiceUrl(recurringBooking.marketplaceBooking.invoiceUrl)}
                                      target="_blank"
                                      rel="noreferrer"
                                      underline="hover"
                                      sx={{ mt: 1.25, display: 'inline-flex' }}
                                    >
                                      View invoice
                                    </Link>
                                  ) : null}
                                </Box>
                                {recurringBookingIndex < recurringBookings.length - 1 ? <Divider /> : null}
                              </StackColumn>
                            );
                          })}
                      </StackColumn>
                    </Box>
                  </AccordionDetails>
                </Accordion>
              ) : null}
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
                  <SubtitleIconTypography label="Purchase history" />
                </AccordionSummary>
                <AccordionDetails>
                  <CustomerSubscriptionHistory events={subscription.history.edges.map(({ node }) => node)} />
                </AccordionDetails>
              </Accordion>
            </Box>
          </Box>
        )}
      </Container>

      <Dialog open={!!pendingCancellationConfirmation} onClose={handleCancelImmediateCancellationClick}>
        <DefaultDialogTitle title={pendingCancellationConfirmation?.type === 'AT_PERIOD_END' ? 'Cancel at period end' : 'Cancel subscription now'} />
        <DialogContent sx={{ mt: 2 }}>
          <DialogContentText>
            {pendingCancellationConfirmation?.type === 'AT_PERIOD_END'
              ? `Cancel ${pendingCancellationConfirmation.productTitle} at the end of the current period${currentCycle ? ` on ${toStoredDate(currentCycle.endDate)}` : ''}? Your current period stays active and future renewals will stop.`
              : `Cancel ${pendingCancellationConfirmation?.productTitle ?? 'this subscription'} now? Future billing will stop right away. Previous invoices will still stay on record.`}
          </DialogContentText>
          {pendingCancellationConfirmation?.type === 'IMMEDIATE' ? (
            <DialogContentText sx={{ mt: 1.5 }}>
              {hasConfirmedCurrentCyclePayment
                ? 'If the current period has already been billed, any refund will still be reviewed separately using the cancellation policy and payment status.'
                : 'If payment for the current period was never confirmed, this will stop future billing without creating a refund.'}
            </DialogContentText>
          ) : null}
          {pendingCancellationConfirmation?.type === 'IMMEDIATE' && hasConfirmedCurrentCyclePayment && rootData.marketplaceBookingSubscriptionRefundPreview.isRefundable ? (
            <Alert severity="info" sx={{ mt: 1.5 }}>
              Estimated refund:{' '}
              {formatRefundAmount(
                rootData.marketplaceBookingSubscriptionRefundPreview.refundAmount ?? 0,
                undefined,
                rootData.marketplaceBookingSubscriptionRefundPreview.currencyToDisplay,
              )}
              {rootData.marketplaceBookingSubscriptionRefundPreview.refundPercentage != null
                ? ` (${rootData.marketplaceBookingSubscriptionRefundPreview.refundPercentage}% of the eligible amount)`
                : ''}
            </Alert>
          ) : null}
          {pendingCancellationConfirmation?.type === 'IMMEDIATE' && subscription?.cancellationAvailability.immediate.requiresReason ? (
            <TextField
              autoFocus
              fullWidth
              required
              label="Cancellation reason"
              value={cancellationOverrideReason}
              onChange={(event) => setCancellationOverrideReason(event.target.value)}
              helperText="This reason is recorded because you are overriding the published cancellation policy."
              multiline
              minRows={3}
              sx={{ mt: 2 }}
            />
          ) : null}
          <TwoButtonsDialogActions
            primaryDisabled={
              isDeleteMarketplaceBookingSubscriptionInFlight ||
              (pendingCancellationConfirmation?.type === 'IMMEDIATE' &&
                subscription?.cancellationAvailability.immediate.requiresReason === true &&
                !cancellationOverrideReason.trim())
            }
            onPrimaryClicked={handleConfirmImmediateCancellationClick}
            onSecondaryClicked={handleCancelImmediateCancellationClick}
            primaryLabel={pendingCancellationConfirmation?.type === 'AT_PERIOD_END' ? 'Cancel at period end' : 'Cancel now'}
            secondaryLabel="Keep subscription"
          />
        </DialogContent>
      </Dialog>
    </Box>
  );
};

const CustomerSubscriptionHistory = ({ events }: { events: ReadonlyArray<MarketplacePurchaseHistoryEvent> }) => {
  const milestones = events.filter(
    (event) =>
      ['PURCHASE_CREATED', 'SUBSCRIPTION_STARTED', 'CANCELLATION_SCHEDULED', 'CANCELLATION_COMPLETED', 'REFUND_STATE_CHANGED'].includes(event.type) ||
      (event.type === 'PAYMENT_STATE_CHANGED' && ['CONFIRMED', 'REJECTED', 'EXPIRED'].includes(event.paymentStatus ?? '')),
  );
  const seen = new Set<string>();
  const visible = milestones.filter((event) => {
    const key = `${event.type}:${event.paymentStatus ?? ''}:${event.refundStatus ?? ''}:${event.occurredAt}`;
    if (seen.has(key)) return false;
    seen.add(key);
    return true;
  });
  return (
    <StackColumn spacing={1.5}>
      {visible.length ? (
        visible.map((event) => (
          <Box key={event.id}>
            <SubtitleIconTypography label={event.type === 'PAYMENT_STATE_CHANGED' ? `Payment ${(event.paymentStatus ?? '').toLowerCase()}` : event.name} />
            <SmallIconTypography
              label={new Date(event.occurredAt).toLocaleString(undefined, {
                dateStyle: 'medium',
                timeStyle: 'short',
              })}
            />
          </Box>
        ))
      ) : (
        <BodyIconTypography label="No activity is available yet." />
      )}
      <Accordion disableGutters elevation={0}>
        <AccordionSummary expandIcon={<span aria-hidden="true">⌄</span>}>
          <SubtitleIconTypography label="Technical details" />
        </AccordionSummary>
        <AccordionDetails>
          <MarketplacePurchaseHistoryEventList
            events={events.map((event) =>
              event.type === 'SUBSCRIPTION_RENEWED'
                ? {
                    ...event,
                    name: 'Renewal date recorded',
                  }
                : event,
            )}
          />
        </AccordionDetails>
      </Accordion>
    </StackColumn>
  );
};

const DetailsRow = ({ label, value }: { label: string; value: ReactNode }) => (
  <StackColumn spacing={0.35} sx={{ minWidth: 0, overflowWrap: 'anywhere' }}>
    <SmallIconTypography
      label={label}
      sx={{
        opacity: 0.62,
        textTransform: 'uppercase',
        letterSpacing: '0.06em',
      }}
    />
    {typeof value === 'string' ? <SubtitleIconTypography label={value} /> : value}
  </StackColumn>
);

const toStoredDate = (date?: string | null) => (date ? dayjs.utc(date).format('dddd, Do MMM YYYY') : '');

const toDayLabel = (day: string) => `${day.slice(0, 1)}${day.slice(1).toLowerCase()}`;

const MemoMarketplaceProductSubscriptionDetails = memo(MarketplaceProductSubscriptionDetails);

const MarketplaceProductSubscriptionDetailsWithRelay = () => {
  const [queryReference, loadQuery] = useQueryLoader<marketplaceProductSubscriptionDetails_rootQuery>(RootQuery);
  const { subscriptionId } = useKnownParams();

  if (!subscriptionId) {
    throw new Error('subscriptionId is required');
  }

  useEffect(() => {
    loadQuery(
      {
        subscriptionId,
      },
      {
        fetchPolicy: 'store-and-network',
      },
    );
  }, [loadQuery, subscriptionId]);

  if (!queryReference) {
    return <Loading />;
  }

  return (
    <ErrorBoundary fallbackRender={({ error }) => <RelayError error={toRootError(error)} />}>
      <MemoMarketplaceProductSubscriptionDetails queryReference={queryReference} />
    </ErrorBoundary>
  );
};

export default memo(MarketplaceProductSubscriptionDetailsWithRelay);
