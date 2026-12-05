'use client';

import Box from '@mui/material/Box';
import Button from '@mui/material/Button';
import Card from '@mui/material/Card';
import CardContent from '@mui/material/CardContent';
import Chip from '@mui/material/Chip';
import Divider from '@mui/material/Divider';
import Link from '@mui/material/Link';
import Table from '@mui/material/Table';
import TableBody from '@mui/material/TableBody';
import TableCell from '@mui/material/TableCell';
import TableHead from '@mui/material/TableHead';
import TableRow from '@mui/material/TableRow';
import TableContainer from '@mui/material/TableContainer';
import Menu from '@mui/material/Menu';
import { BodyIconTypography, SmallHeadingIconTypography, SmallIconTypography, StackColumn, StackRow, SubtitleIconTypography } from '@skedular/ui';
import type { ReactNode } from 'react';
import { useState } from 'react';
import { usePathname, useRouter, useSearchParams } from 'next/navigation';
import { PurchaseDetailNavigation } from './purchase-detail-navigation';

export type PurchaseDetailValue = { label: string; value: ReactNode };
export type PurchaseDetailBooking = { id: string; title: string; meta: string; href: string };
export type PurchaseDetailAction = { label: string; onClick: () => void; tone?: 'default' | 'destructive'; disabled?: boolean };
export type PurchaseDetailHistoryEvent = {
  title: string;
  meta: string;
  details?: string;
  isUpcoming?: boolean;
};

const formatHistoryValue = (value: string | null | undefined) =>
  value
    ? value
        .toLowerCase()
        .replaceAll('_', ' ')
        .replace(/(^| )\S/g, (character) => character.toUpperCase())
    : null;

export const formatPurchaseHistoryEventDetails = (
  event: {
    type?: string | null;
    previousPaymentStatus?: string | null;
    paymentStatus?: string | null;
    previousRefundStatus?: string | null;
    refundStatus?: string | null;
    creditQuantity?: number | null;
    remainingCreditQuantity?: number | null;
    amount?: number | null;
    currency?: string | null;
    cancellationRequestedAt?: string | null;
    cancellationEffectiveAt?: string | null;
    reason?: string | null;
  },
  isUpcoming = false,
) => {
  const details: string[] = [];
  const previousPayment = formatHistoryValue(event.previousPaymentStatus);
  const payment = formatHistoryValue(event.paymentStatus);
  const isCancellationEvent = event.type === 'CANCELLATION_SCHEDULED' || event.type === 'CANCELLATION_COMPLETED';
  if (payment && payment !== 'Not Set' && !isCancellationEvent && !isUpcoming)
    details.push(`Payment: ${previousPayment && previousPayment !== 'Not Set' ? `${previousPayment} → ` : ''}${payment}`);

  const previousRefund = formatHistoryValue(event.previousRefundStatus);
  const refund = formatHistoryValue(event.refundStatus);
  if (refund && !isCancellationEvent && !isUpcoming) details.push(`Refund: ${previousRefund ? `${previousRefund} → ` : ''}${refund}`);
  if (event.creditQuantity !== null && event.creditQuantity !== undefined) details.push(`Credits: ${event.creditQuantity}`);
  if (event.remainingCreditQuantity !== null && event.remainingCreditQuantity !== undefined) details.push(`Remaining: ${event.remainingCreditQuantity}`);
  if (event.amount !== null && event.amount !== undefined) details.push(`Amount: ${event.currency ? `${event.currency} ` : ''}${event.amount}`);
  if (event.cancellationRequestedAt) details.push(`Requested: ${new Date(event.cancellationRequestedAt).toLocaleString()}`);
  if (event.cancellationEffectiveAt) details.push(`Cancellation effective: ${new Date(event.cancellationEffectiveAt).toLocaleString()}`);
  if (event.reason) details.push(`Reason: ${event.reason}`);
  return details.join(' · ');
};

type Props = {
  title: string;
  purchaseType: string;
  customer: string;
  customerHref?: string;
  customerAvatar?: ReactNode;
  status: string;
  statusColor?: 'default' | 'success' | 'warning' | 'error' | 'primary';
  headline: string;
  summary: PurchaseDetailValue[];
  payment: ReactNode;
  refund?: ReactNode;
  actions?: PurchaseDetailAction[];
  linkedBookings?: PurchaseDetailBooking[];
  history?: PurchaseDetailHistoryEvent[];
};

const cardSx = { borderRadius: 4, border: 1, borderColor: 'divider', boxShadow: 'none' };

export const PurchaseDetailPage = ({
  title,
  purchaseType,
  customer,
  customerHref,
  customerAvatar,
  status,
  statusColor = 'default',
  headline,
  summary,
  payment,
  refund,
  actions,
  linkedBookings,
  history = [],
}: Props) => (
  <PurchaseDetailPageContent
    title={title}
    purchaseType={purchaseType}
    customer={customer}
    customerHref={customerHref}
    status={status}
    statusColor={statusColor}
    headline={headline}
    customerAvatar={customerAvatar}
    summary={summary}
    payment={payment}
    refund={refund}
    actions={actions}
    linkedBookings={linkedBookings}
    history={history}
  />
);

const PurchaseDetailPageContent = ({
  title,
  purchaseType,
  customer,
  customerHref,
  customerAvatar,
  status,
  statusColor = 'default',
  headline,
  summary,
  payment,
  refund,
  actions,
  linkedBookings,
  history = [],
}: Props) => {
  const searchParams = useSearchParams();
  const router = useRouter();
  const pathname = usePathname();
  const [actionsAnchor, setActionsAnchor] = useState<null | HTMLElement>(null);
  const activeSection =
    searchParams.get('tab') === 'bookings' ? 'bookings' : searchParams.get('tab') === 'billing' ? 'billing' : searchParams.get('tab') === 'refunds' ? 'refunds' : 'overview';
  const upcomingHistory = history.filter((event) => event.isUpcoming);
  const recentHistory = history.filter((event) => !event.isUpcoming);
  const groupedRecentHistory = Object.values(
    recentHistory.reduce<Record<string, PurchaseDetailHistoryEvent & { count: number }>>((groups, event) => {
      const key = `${event.title}|${event.meta}|${event.details ?? ''}`;
      const group = groups[key] ?? { ...event, count: 0 };
      group.count += 1;
      groups[key] = group;
      return groups;
    }, {}),
  );
  const primarySummaryLabels = new Set(['Payment', 'Next renewal', 'Amount', 'Purchase amount']);
  const primarySummary = summary.filter((item) => primarySummaryLabels.has(item.label));
  const additionalSummary = summary.filter((item) => !primarySummaryLabels.has(item.label));
  const bookingGroups = Object.values(
    (linkedBookings ?? []).reduce<Record<string, { meta: string; bookings: PurchaseDetailBooking[] }>>((groups, booking) => {
      const group = groups[booking.meta] ?? { meta: booking.meta, bookings: [] };
      group.bookings.push(booking);
      groups[booking.meta] = group;
      return groups;
    }, {}),
  );
  const refundsHref = pathname.includes('/purchases/') ? `${pathname.split('/purchases/')[0]}/refunds` : undefined;
  const purchasePath = pathname.includes('/purchases/') ? pathname.split('/purchases/')[0] : undefined;
  const purchaseId = purchasePath ? pathname.split('/').filter(Boolean).at(-1) : undefined;

  return (
    <Box sx={{ width: '100%', display: 'flex', justifyContent: 'center', p: { xs: 1, sm: 2 } }}>
      <StackColumn sx={{ width: '100%', maxWidth: 1480, pb: 4 }} spacing={2}>
        <Card sx={cardSx}>
          <CardContent sx={{ p: { xs: 2, sm: 3 } }}>
            <StackColumn spacing={0.5} sx={{ mb: 1 }}>
              {purchasePath ? <Link href={`${purchasePath}/purchases`}>Purchases</Link> : <SmallIconTypography label={title} />}
            </StackColumn>
            <Box sx={{ pb: 2 }}>
              <StackRow sx={{ justifyContent: 'space-between', alignItems: 'flex-start', gap: 2, flexWrap: 'wrap' }}>
                <StackColumn spacing={0.75}>
                  <SmallHeadingIconTypography label={headline} />
                  <StackRow spacing={1} sx={{ alignItems: 'center', flexWrap: 'wrap' }}>
                    <Chip label={purchaseType} size="small" variant="outlined" />
                    <StackRow spacing={0.75} sx={{ alignItems: 'center' }}>
                      {customerAvatar}
                      {customerHref ? (
                        <Link href={customerHref} underline="always" color="inherit">
                          {customer}
                        </Link>
                      ) : (
                        <BodyIconTypography label={customer} />
                      )}
                    </StackRow>
                  </StackRow>
                  {purchaseId ? <SmallIconTypography label={`Purchase reference: ${purchaseId}`} sx={{ color: 'text.secondary' }} /> : null}
                </StackColumn>
                <StackRow sx={{ gap: 1, alignItems: 'center' }}>
                  {actions?.length ? (
                    <Button
                      size="small"
                      color="inherit"
                      variant="outlined"
                      onClick={(event) => setActionsAnchor(event.currentTarget)}
                      aria-haspopup="menu"
                      aria-expanded={Boolean(actionsAnchor)}
                    >
                      Actions
                    </Button>
                  ) : null}
                </StackRow>
              </StackRow>
              <Divider sx={{ my: 2 }} />
              <Box sx={{ display: 'grid', gridTemplateColumns: { xs: '1fr', sm: 'repeat(2, minmax(0, 1fr))', lg: 'repeat(4, minmax(0, 1fr))' }, gap: 1.25 }}>
                <StackColumn spacing={0.5} sx={{ p: 1.5, borderRadius: 2, bgcolor: 'action.hover' }}>
                  <SmallIconTypography label="Purchase status" sx={{ opacity: 0.7, textTransform: 'uppercase', letterSpacing: '0.06em' }} />
                  <Chip label={status} color={statusColor} variant="outlined" size="small" sx={{ alignSelf: 'flex-start' }} />
                </StackColumn>
                {primarySummary.map((item) => (
                  <StackColumn key={item.label} spacing={0.5} sx={{ p: 1.5, borderRadius: 2, bgcolor: 'action.hover', minWidth: 0 }}>
                    <SmallIconTypography label={item.label} sx={{ opacity: 0.7, textTransform: 'uppercase', letterSpacing: '0.06em' }} />
                    <BodyIconTypography label={item.value} />
                  </StackColumn>
                ))}
              </Box>
              {additionalSummary.length ? (
                <Box sx={{ display: 'grid', gridTemplateColumns: { xs: '1fr 1fr', md: 'repeat(4, minmax(0, 1fr))' }, gap: 1.5, mt: 2 }}>
                  {additionalSummary.map((item) => (
                    <StackColumn key={item.label} spacing={0.35}>
                      <SmallIconTypography label={item.label} sx={{ opacity: 0.62, textTransform: 'uppercase', letterSpacing: '0.06em' }} />
                      <BodyIconTypography label={item.value} />
                    </StackColumn>
                  ))}
                </Box>
              ) : null}
            </Box>
            <PurchaseDetailNavigation hasLinkedBookings={!!linkedBookings} />
          </CardContent>
        </Card>
        {actions?.length ? (
          <Menu anchorEl={actionsAnchor} open={Boolean(actionsAnchor)} onClose={() => setActionsAnchor(null)}>
            {actions.map((action, index) => {
              const paymentAction = action.label.toLowerCase().includes('payment');
              const previousPaymentAction = index > 0 && actions[index - 1].label.toLowerCase().includes('payment');
              return (
                <Box key={action.label}>
                  {index > 0 && paymentAction !== previousPaymentAction ? <Divider /> : null}
                  <Button
                    fullWidth
                    disabled={action.disabled}
                    onClick={() => {
                      setActionsAnchor(null);
                      action.onClick();
                    }}
                    color={action.tone === 'destructive' ? 'error' : 'inherit'}
                    sx={{ justifyContent: 'flex-start', px: 2, py: 1, textTransform: 'none' }}
                  >
                    {action.label}
                  </Button>
                </Box>
              );
            })}
          </Menu>
        ) : null}
        <Box sx={{ display: 'grid', gridTemplateColumns: { xs: '1fr', xl: 'minmax(0, 1.2fr) 360px' }, gap: 2, alignItems: 'start' }}>
          <StackColumn spacing={2} sx={{ gridColumn: { xl: '1 / -1' } }}>
            {activeSection === 'overview' ? (
              <Card id="purchase-section-overview" sx={cardSx}>
                <CardContent sx={{ p: { xs: 1, sm: 2 } }}>
                  {upcomingHistory.length ? (
                    <Box sx={{ mb: 2, p: { xs: 1.5, sm: 2 }, borderRadius: 2, bgcolor: 'action.hover' }}>
                      <SmallIconTypography label="Upcoming" sx={{ opacity: 0.7, textTransform: 'uppercase', letterSpacing: '0.06em' }} />
                      {upcomingHistory.map((event) => (
                        <StackRow key={`${event.title}-${event.meta}`} sx={{ justifyContent: 'space-between', alignItems: 'flex-start', gap: 2, mt: 0.75, flexWrap: 'wrap' }}>
                          <StackColumn spacing={0.25}>
                            <BodyIconTypography label={event.title === 'Subscription renewed' ? 'Subscription renewal scheduled' : event.title} />
                            {event.details ? <SmallIconTypography label={event.details} sx={{ opacity: 0.72 }} /> : null}
                          </StackColumn>
                          <SmallIconTypography label={event.meta} sx={{ opacity: 0.72 }} />
                        </StackRow>
                      ))}
                    </Box>
                  ) : null}
                  <SubtitleIconTypography label="Recent activity" />
                  {recentHistory.length ? (
                    <TableContainer component={Box} sx={{ overflowX: 'auto' }}>
                      <Table size="small" aria-label="Recent purchase activity" sx={{ mt: 1, minWidth: 520 }}>
                        <TableHead>
                          <TableRow
                            sx={{
                              '& th': { fontWeight: 700, textTransform: 'uppercase', letterSpacing: '0.04em', color: 'text.primary', borderBottom: 1, borderColor: 'divider' },
                            }}
                          >
                            <TableCell>Date</TableCell>
                            <TableCell>Event</TableCell>
                          </TableRow>
                        </TableHead>
                        <TableBody>
                          {groupedRecentHistory.map((event) => (
                            <TableRow key={`${event.title}-${event.meta}-${event.details ?? ''}`} hover sx={{ '& td': { py: 1.25, borderBottom: 1, borderColor: 'divider' } }}>
                              <TableCell>{event.meta}</TableCell>
                              <TableCell>
                                <StackColumn spacing={0.25}>
                                  <BodyIconTypography label={event.count > 1 ? `${event.title} (${event.count} updates)` : event.title} />
                                  {event.details ? <SmallIconTypography label={event.details} sx={{ opacity: 0.72 }} /> : null}
                                </StackColumn>
                              </TableCell>
                            </TableRow>
                          ))}
                        </TableBody>
                      </Table>
                    </TableContainer>
                  ) : (
                    <BodyIconTypography
                      label={upcomingHistory.length ? 'No completed activity yet.' : 'Activity will appear here as this purchase changes.'}
                      sx={{ opacity: 0.7, mt: 2 }}
                    />
                  )}
                </CardContent>
              </Card>
            ) : null}
            {activeSection === 'billing' ? (
              <Card id="purchase-section-billing" sx={cardSx}>
                <CardContent sx={{ p: { xs: 1, sm: 2 } }}>{payment}</CardContent>
              </Card>
            ) : null}
            {activeSection === 'refunds' ? (
              <Card id="purchase-section-refunds" sx={cardSx}>
                <CardContent sx={{ p: { xs: 2, sm: 3 } }}>
                  <SubtitleIconTypography label="Refunds" />
                  {refund ?? (
                    <StackColumn spacing={0.75} sx={{ mt: 2 }}>
                      <BodyIconTypography label="No refund has been requested for this purchase." sx={{ opacity: 0.75 }} />
                      {refundsHref ? <Link href={refundsHref}>View organization refunds</Link> : null}
                    </StackColumn>
                  )}
                </CardContent>
              </Card>
            ) : null}
            {activeSection === 'bookings' && linkedBookings ? (
              <Card id="purchase-section-bookings" sx={cardSx}>
                <CardContent sx={{ p: { xs: 2, sm: 3 } }}>
                  <SubtitleIconTypography label="Linked bookings" />
                  {linkedBookings.length ? (
                    <StackColumn spacing={1.5} sx={{ mt: 1.5 }}>
                      {bookingGroups.map((group) => (
                        <Box key={group.meta} sx={{ border: 1, borderColor: 'divider', borderRadius: 2, overflow: 'hidden' }}>
                          <StackRow sx={{ justifyContent: 'space-between', alignItems: 'center', gap: 1, px: 2, py: 1.25, bgcolor: 'action.hover', flexWrap: 'wrap' }}>
                            <BodyIconTypography label={group.meta} />
                            <SmallIconTypography label={`${group.bookings.length} ${group.bookings.length === 1 ? 'booking' : 'bookings'}`} sx={{ opacity: 0.7 }} />
                          </StackRow>
                          {group.bookings.map((booking) => (
                            <StackRow
                              key={booking.id}
                              sx={{ justifyContent: 'space-between', alignItems: 'center', gap: 2, px: 2, py: 1.25, borderTop: 1, borderColor: 'divider', flexWrap: 'wrap' }}
                            >
                              <BodyIconTypography label={booking.title} />
                              <Button size="small" onClick={() => router.push(booking.href)}>
                                View booking
                              </Button>
                            </StackRow>
                          ))}
                        </Box>
                      ))}
                    </StackColumn>
                  ) : (
                    <BodyIconTypography label="No linked bookings yet." sx={{ opacity: 0.7, mt: 2 }} />
                  )}
                </CardContent>
              </Card>
            ) : null}
          </StackColumn>
          <StackColumn spacing={2}></StackColumn>
        </Box>
      </StackColumn>
    </Box>
  );
};
