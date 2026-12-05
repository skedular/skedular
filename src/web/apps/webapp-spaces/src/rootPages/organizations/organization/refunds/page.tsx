import { RelayError, startOfDay, toRootError, useIntegratedPlatform, useKnownParams } from '@skedular/shared';
import { ExternalRefundQueuePageInfo, RefundQueue } from '@/components/admin/refund/RefundQueue';
import { DayPicker } from '@/components/datePickers';
import CustomerProfileAvatarWithPhoto from '@/components/avatars/customer-profile-avatar';
import { Loading } from '@/components/loading';
import { formatRefundAmount } from '@/components/marketplaceRefund/refund-display';
import { RootShell } from '@/components/rootShell';
import { DefaultSelect } from '@/components/styled';
import type { pageOrganizationRefunds_resolveMarketplaceExternalRefundReconciliationMutation } from '@/queries/__generated__/pageOrganizationRefunds_resolveMarketplaceExternalRefundReconciliationMutation.graphql';
import type { pageOrganizationRefunds_rootQuery } from '@/queries/__generated__/pageOrganizationRefunds_rootQuery.graphql';
import {
  CollectionToolbar,
  defaultGridStyle,
  defaultPadding,
  GridContainer,
  LeadIconTypography,
  PageHeaderPanel,
  PushToRight,
  SmallIconTypography,
  StackColumn,
  StackRow,
  SubtitleIconTypography,
} from '@skedular/ui';
import Card from '@mui/material/Card';
import CardContent from '@mui/material/CardContent';
import Button from '@mui/material/Button';
import Chip from '@mui/material/Chip';
import Divider from '@mui/material/Divider';
import MenuItem from '@mui/material/MenuItem';
import TextField from '@mui/material/TextField';
import Box from '@mui/system/Box';
import type { SxProps, Theme } from '@mui/system';
import { DataGrid, type GridColDef } from '@mui/x-data-grid';
import { getOrganizationRefundBaseLink, getOrganizationSubscriptionBaseLink, getOrganizationUserProfileBaseLink } from '@/components/links';
import { ListGridToggle } from '@/components/listGridToggle';
import Grid from '@mui/material/Grid';
import Link from 'next/link';
import { useRouter, useSearchParams } from 'next/navigation';
import dayjs from 'dayjs';
import { memo, useEffect, useMemo, useState } from 'react';
import { ErrorBoundary } from 'react-error-boundary';
import { graphql, PreloadedQuery, useMutation, usePreloadedQuery, useQueryLoader } from 'react-relay';

type QueryVariables = {
  refundRequestedAtFrom?: string | null;
  refundRequestedAtTo?: string | null;
  refundStatuses?: string[] | null;
  refundSearch?: string | null;
  externalAfter?: string | null;
  externalFirst?: number | null;
  externalBefore?: string | null;
  externalLast?: number | null;
  externalProvider?: string | null;
  externalStatus?: string | null;
  refundAfter?: string | null;
  refundFirst?: number | null;
  refundBefore?: string | null;
  refundLast?: number | null;
};

const actionStatuses = ['Requested', 'UnderReview', 'Failed', 'ReconciliationRequired'];
const toStoredStatus = (status: string) =>
  status
    .toLowerCase()
    .split('_')
    .map((part) => part.charAt(0).toUpperCase() + part.slice(1))
    .join('');
const formatDate = (value: string) => dayjs(value).format('D MMM YYYY, h:mm:ss A');

const getRefundTypeLabel = (localEntityType: string) =>
  localEntityType === 'MarketplaceBookingSubscription' ? 'Subscription' : localEntityType === 'EntitlementPurchase' ? 'Entitlement' : 'Booking';

const RootQuery = graphql`
  query pageOrganizationRefunds_rootQuery(
    $organizationCustomDomain: String!
    $externalAfter: String
    $externalFirst: Int
    $externalBefore: String
    $externalLast: Int
    $externalProvider: String
    $externalStatus: String
    $refundAfter: String
    $refundFirst: Int
    $refundBefore: String
    $refundLast: Int
    $refundRequestedAtFrom: DateTime
    $refundRequestedAtTo: DateTime
    $refundStatuses: [String!]
    $refundSearch: String
  ) {
    organization(customDomain: $organizationCustomDomain) {
      id
      name
      customDomain
    }
    marketplaceRefundStatuses {
      type
      name
    }
    marketplaceRefundQueue(
      after: $refundAfter
      first: $refundFirst
      before: $refundBefore
      last: $refundLast
      where: {
        organizationCustomDomain: $organizationCustomDomain
        requestedAtGte: $refundRequestedAtFrom
        requestedAtLte: $refundRequestedAtTo
        statuses: $refundStatuses
        search: $refundSearch
      }
    ) {
      pageInfo {
        hasNextPage
        hasPreviousPage
        startCursor
        endCursor
      }
      edges {
        node {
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
          requestedAt
          refundAmount
          currencyToDisplay
          requestedByCustomerName
          requestedByCustomerId
          paymentProvider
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
    }
    marketplaceExternalRefundReconciliations(
      organizationCustomDomain: $organizationCustomDomain
      after: $externalAfter
      first: $externalFirst
      before: $externalBefore
      last: $externalLast
      provider: $externalProvider
      status: $externalStatus
    ) {
      pageInfo {
        hasNextPage
        hasPreviousPage
        startCursor
        endCursor
      }
      edges {
        node {
          provider
          externalRefundId
          amount
          currency
          status
          lastSeenAt
          resolutionReason
        }
      }
    }
  }
`;

const surfaceSx: SxProps<Theme> = {
  borderRadius: 4,
  border: 1,
  borderColor: (theme) => (theme.palette.mode === 'light' ? 'rgba(15, 23, 42, 0.08)' : theme.palette.divider),
  backgroundColor: (theme) => (theme.palette.mode === 'light' ? 'rgba(255, 255, 255, 0.88)' : theme.palette.background.paper),
  boxShadow: (theme) => (theme.palette.mode === 'light' ? '0 8px 24px rgba(15, 23, 42, 0.06)' : '0 1px 3px rgba(0, 0, 0, 0.24)'),
};

const toStatusColor = (status: string): 'default' | 'error' | 'info' | 'success' | 'warning' => {
  if (status === 'Completed') return 'success';
  if (status === 'Failed' || status === 'Reconciliation required') return 'error';
  if (status === 'Under review') return 'warning';
  return 'info';
};

const RefundManagement = ({
  queryReference,
  variables,
  setVariables,
}: {
  queryReference: PreloadedQuery<pageOrganizationRefunds_rootQuery, Record<string, unknown>>;
  variables: QueryVariables;
  setVariables: (variables: QueryVariables) => void;
}) => {
  const data = usePreloadedQuery<pageOrganizationRefunds_rootQuery>(RootQuery, queryReference);
  const { integratedPlatform } = useIntegratedPlatform();
  const router = useRouter();
  const searchParams = useSearchParams();
  const [commitResolveExternal] = useMutation<pageOrganizationRefunds_resolveMarketplaceExternalRefundReconciliationMutation>(graphql`
    mutation pageOrganizationRefunds_resolveMarketplaceExternalRefundReconciliationMutation($input: ResolveMarketplaceExternalRefundReconciliationInput!) {
      resolveMarketplaceExternalRefundReconciliation(input: $input) {
        reconciliation {
          provider
          externalRefundId
          status
          resolutionReason
        }
      }
    }
  `);
  const [resolved, setResolved] = useState<string[]>([]);
  const viewMode = searchParams.get('view') === 'grid' ? 'grid' : 'list';
  const statusFilter = searchParams.get('status') ?? 'All';
  const search = searchParams.get('search') ?? '';
  const allDates = searchParams.get('dates') === 'all' || (statusFilter === 'action' && !searchParams.get('from') && !searchParams.get('to'));
  const fromDate = useMemo(() => dayjs(searchParams.get('from') ?? startOfDay().subtract(1, 'month').format('YYYY-MM-DD')), [searchParams]);
  const toDate = useMemo(() => dayjs(searchParams.get('to') ?? startOfDay().format('YYYY-MM-DD')), [searchParams]);
  const updateFilterUrl = (updates: Record<string, string | undefined>) => {
    const params = new URLSearchParams(searchParams.toString());
    Object.entries(updates).forEach(([key, value]) => (value ? params.set(key, value) : params.delete(key)));
    router.push(`?${params.toString()}`);
  };
  useEffect(() => {
    setVariables({
      ...variables,
      refundAfter: undefined,
      refundBefore: undefined,
      refundFirst: 50,
      refundLast: undefined,
      refundRequestedAtFrom: allDates ? undefined : fromDate.startOf('day').toISOString(),
      refundRequestedAtTo: allDates ? undefined : toDate.endOf('day').toISOString(),
      refundSearch: search || undefined,
      refundStatuses: statusFilter === 'All' ? undefined : statusFilter === 'action' ? actionStatuses : [toStoredStatus(statusFilter)],
    });
    // Keep the filter effect scoped to filter changes; including query variables would reset pagination after every fetch.
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [fromDate, statusFilter, toDate, search, allDates]);
  const externalRefunds = data.marketplaceExternalRefundReconciliations.edges
    .map(({ node }) => ({
      ...node,
      amount: node.amount == null ? null : node.amount.toString(),
    }))
    .filter((item) => !resolved.includes(`${item.provider}:${item.externalRefundId}`));
  const refunds = data.marketplaceRefundQueue.edges.map(({ node }) => node);
  const openRefund = (refundId: string) => getOrganizationRefundBaseLink(integratedPlatform, data.organization?.customDomain ?? '', refundId);
  const rows = refunds.map((refund) => ({
    id: refund.id,
    type: getRefundTypeLabel(refund.localEntityType),
    purchaseName: refund.purchaseName,
    customerId: refund.requestedByCustomerId,
    customer: refund.requestedByCustomerName ?? 'Customer unavailable',
    amount: formatRefundAmount(refund.refundAmount, refund.currency?.type, refund.currencyToDisplay) ?? 'Amount unavailable',
    reason: refund.reason || 'Not provided',
    status: refund.status.name,
    requestedAt: refund.requestedAt,
  }));
  const columns: GridColDef[] = [
    {
      field: 'customer',
      headerName: 'Customer / refund',
      minWidth: 190,
      flex: 1.5,
      renderCell: ({ row, tabIndex }) => (
        <Box sx={{ lineHeight: 1.4, overflow: 'hidden', py: 0.75 }}>
          {row.customerId && row.customer !== 'Customer unavailable' ? (
            <StackRow spacing={0.75} sx={{ alignItems: 'center', minWidth: 0 }}>
              <CustomerProfileAvatarWithPhoto customerId={row.customerId} name={row.customer} />
              <Box
                component={Link}
                href={getOrganizationUserProfileBaseLink(integratedPlatform, data.organization?.customDomain ?? '', row.customerId)}
                tabIndex={tabIndex}
                sx={{ color: 'text.primary', textDecoration: 'underline' }}
              >
                <SmallIconTypography label={row.customer} />
              </Box>
            </StackRow>
          ) : (
            <SmallIconTypography label={row.customer} />
          )}
          <SmallIconTypography label={`${row.purchaseName ? `${row.purchaseName} · ` : ''}${row.type}`} sx={{ color: 'text.secondary' }} />
        </Box>
      ),
    },
    { field: 'amount', headerName: 'Amount', minWidth: 105, flex: 0.7 },
    {
      field: 'status',
      headerName: 'Status',
      minWidth: 155,
      flex: 0.9,
      renderCell: ({ value }) => <Chip size="small" label={value} color={toStatusColor(value)} variant="outlined" />,
    },
    {
      field: 'requestedAt',
      headerName: 'Requested',
      minWidth: 155,
      flex: 1,
      valueFormatter: (value) => formatDate(value),
    },
  ];

  return (
    <RootShell>
      <Box sx={{ width: '100%', display: 'flex', justifyContent: 'center', p: 2 }}>
        <StackColumn spacing={2} sx={{ width: '100%', maxWidth: 1200, mx: 'auto', pb: defaultPadding }}>
          <PageHeaderPanel title="Refunds" description="Review requests, track refunds, and resolve cases that need attention." />
          <CollectionToolbar
            filters={
              <GridContainer spacing={1} sx={{ alignItems: 'center' }}>
                <Box
                  component="form"
                  onSubmit={(event) => {
                    event.preventDefault();
                    const value = new FormData(event.currentTarget).get('search');
                    updateFilterUrl({ search: typeof value === 'string' ? value.trim() || undefined : undefined });
                  }}
                  sx={{ display: 'flex', gap: 1, alignItems: 'center' }}
                >
                  <TextField key={search} size="small" label="Search customer" name="search" defaultValue={search} />
                  <Button type="submit" variant="outlined">
                    Search
                  </Button>
                </Box>
                <DefaultSelect
                  displayEmpty
                  size="small"
                  value={statusFilter}
                  onChange={(event) =>
                    updateFilterUrl({
                      status: event.target.value === 'All' ? undefined : (event.target.value as string),
                    })
                  }
                  renderValue={() => (
                    <StackRow>
                      <LeadIconTypography label="Status" />
                      <Divider orientation="vertical" flexItem />
                      <PushToRight />
                      <SmallIconTypography
                        label={
                          statusFilter === 'All'
                            ? 'All statuses'
                            : statusFilter === 'action'
                              ? 'Action needed'
                              : (data.marketplaceRefundStatuses?.find((status) => status.type === statusFilter)?.name ?? statusFilter)
                        }
                      />
                    </StackRow>
                  )}
                  aria-label="Refund status"
                >
                  <MenuItem value="All">All statuses</MenuItem>
                  <MenuItem value="action">Action needed</MenuItem>
                  {(data.marketplaceRefundStatuses ?? []).map((status) => (
                    <MenuItem key={status.type} value={status.type}>
                      {status.name}
                    </MenuItem>
                  ))}
                </DefaultSelect>
                <Box sx={{ display: 'flex', flexWrap: 'wrap', alignItems: 'center', gap: 1 }}>
                  {allDates ? (
                    <Button
                      onClick={() =>
                        updateFilterUrl({
                          from: fromDate.format('YYYY-MM-DD'),
                          to: toDate.format('YYYY-MM-DD'),
                          dates: undefined,
                        })
                      }
                    >
                      All dates · Set date range
                    </Button>
                  ) : (
                    <>
                      <DayPicker label="From" value={fromDate} onDateChanged={(date) => updateFilterUrl({ from: date.format('YYYY-MM-DD') })} />
                      <DayPicker label="To" value={toDate} onDateChanged={(date) => updateFilterUrl({ to: date.format('YYYY-MM-DD') })} />
                      <Button onClick={() => updateFilterUrl({ dates: 'all', from: undefined, to: undefined })}>All dates</Button>
                    </>
                  )}
                </Box>
              </GridContainer>
            }
            actions={<ListGridToggle defaultValue={viewMode} onChange={(view) => updateFilterUrl({ view })} />}
          />
          <SmallIconTypography
            label={allDates ? 'Showing refunds from all dates.' : `Showing refunds requested from ${fromDate.format('D MMM YYYY')} to ${toDate.format('D MMM YYYY')}.`}
          />
          {refunds.length === 0 ? (
            <Box sx={{ ...surfaceSx, px: 3, py: 4 }}>
              <SmallIconTypography label="No refunds match the current filters." sx={{ opacity: 0.78 }} />
              <Button
                onClick={() =>
                  updateFilterUrl({
                    status: undefined,
                    search: undefined,
                    dates: undefined,
                    from: undefined,
                    to: undefined,
                  })
                }
                sx={{
                  color: 'text.primary',
                  textDecoration: 'underline',
                  mt: 1,
                }}
              >
                Clear filters
              </Button>
            </Box>
          ) : (
            <>
              {viewMode === 'list' && (
                <Box sx={{ ...surfaceSx, p: 1.5, display: { xs: 'none', md: 'block' } }}>
                  <DataGrid
                    rows={rows}
                    columns={columns}
                    autoHeight
                    rowHeight={64}
                    disableRowSelectionOnClick
                    hideFooter
                    onCellKeyDown={(params, event) => {
                      if (event.key === 'Enter' && !(event.target instanceof Element && event.target.closest('a'))) {
                        router.push(openRefund(params.row.id));
                      }
                    }}
                    onRowClick={(params, event) => {
                      if (event.target instanceof Element && event.target.closest('a')) return;
                      router.push(openRefund(params.row.id));
                    }}
                    sx={{ ...defaultGridStyle, '& .MuiDataGrid-row': { cursor: 'pointer', borderBottom: 1, borderColor: 'divider', '&:last-child': { borderBottom: 0 } } }}
                    localeText={{ noRowsLabel: 'No refunds found' }}
                  />
                </Box>
              )}
              <Grid container spacing={2} sx={{ display: viewMode === 'list' ? { xs: 'flex', md: 'none' } : 'flex' }}>
                {refunds.map((refund) => (
                  <Grid key={refund.id} size={{ xs: 12, md: 6 }}>
                    <Card sx={{ ...surfaceSx, height: '100%' }}>
                      <CardContent sx={{ p: 2.5, height: '100%' }}>
                        <StackColumn spacing={1.5} sx={{ height: '100%' }}>
                          <StackRow sx={{ alignItems: 'flex-start', gap: 1 }}>
                            <StackColumn spacing={0.5}>
                              <SubtitleIconTypography label={refund.purchaseName ?? `${getRefundTypeLabel(refund.localEntityType)} refund`} />
                              {refund.requestedByCustomerId && refund.requestedByCustomerName ? (
                                <StackRow spacing={0.75} sx={{ alignItems: 'center' }}>
                                  <CustomerProfileAvatarWithPhoto customerId={refund.requestedByCustomerId} name={refund.requestedByCustomerName} />
                                  <Box
                                    component={Link}
                                    href={getOrganizationUserProfileBaseLink(integratedPlatform, data.organization?.customDomain ?? '', refund.requestedByCustomerId)}
                                    sx={{ color: 'text.primary', textDecoration: 'underline' }}
                                  >
                                    <SmallIconTypography label={refund.requestedByCustomerName} />
                                  </Box>
                                </StackRow>
                              ) : (
                                <SmallIconTypography label={refund.requestedByCustomerName ?? 'Customer unavailable'} sx={{ opacity: 0.72 }} />
                              )}
                            </StackColumn>
                            <PushToRight />
                            <Chip label={refund.status.name} size="small" color={toStatusColor(refund.status.name)} variant="outlined" />
                          </StackRow>
                          <Divider />
                          <StackColumn spacing={0.5}>
                            <SmallIconTypography label={formatRefundAmount(refund.refundAmount, refund.currency?.type, refund.currencyToDisplay) ?? 'Amount unavailable'} />
                            <SmallIconTypography label={`Cancellation reason: ${refund.reason || 'Not provided'}`} />
                            <SmallIconTypography label={`Requested ${formatDate(refund.requestedAt)}`} sx={{ opacity: 0.72 }} />
                          </StackColumn>
                          <Button
                            component={Link}
                            href={openRefund(refund.id)}
                            sx={{
                              alignSelf: 'flex-start',
                              mt: 'auto',
                              color: 'text.primary',
                              textDecoration: 'underline',
                            }}
                          >
                            View details
                          </Button>
                          {refund.localEntityType === 'MarketplaceBookingSubscription' ? (
                            <Button
                              component={Link}
                              href={getOrganizationSubscriptionBaseLink(integratedPlatform, data.organization?.customDomain ?? '', refund.localEntityId)}
                              sx={{
                                alignSelf: 'flex-start',
                                color: 'text.primary',
                                textDecoration: 'underline',
                              }}
                            >
                              View subscription
                            </Button>
                          ) : null}
                        </StackColumn>
                      </CardContent>
                    </Card>
                  </Grid>
                ))}
              </Grid>
            </>
          )}
          {(data.marketplaceRefundQueue.pageInfo.hasPreviousPage || data.marketplaceRefundQueue.pageInfo.hasNextPage) && (
            <StackRow sx={{ gap: 1 }}>
              <Button
                disabled={!data.marketplaceRefundQueue.pageInfo.hasPreviousPage}
                onClick={() =>
                  setVariables({
                    ...variables,
                    refundBefore: data.marketplaceRefundQueue.pageInfo.startCursor,
                    refundLast: 50,
                    refundAfter: undefined,
                    refundFirst: undefined,
                  })
                }
              >
                Previous
              </Button>
              <Button
                disabled={!data.marketplaceRefundQueue.pageInfo.hasNextPage}
                onClick={() =>
                  setVariables({
                    ...variables,
                    refundAfter: data.marketplaceRefundQueue.pageInfo.endCursor,
                    refundFirst: 50,
                    refundBefore: undefined,
                    refundLast: undefined,
                  })
                }
              >
                Next
              </Button>
            </StackRow>
          )}
          {externalRefunds.length > 0 && (
            <RefundQueue
              refunds={[]}
              statusOptions={data.marketplaceRefundStatuses ?? []}
              externalRefunds={externalRefunds}
              externalProvider={variables.externalProvider}
              externalStatus={variables.externalStatus}
              externalPageInfo={data.marketplaceExternalRefundReconciliations.pageInfo as ExternalRefundQueuePageInfo}
              onExternalFilterChange={(provider, status) =>
                setVariables({
                  ...variables,
                  externalFirst: 50,
                  externalProvider: provider,
                  externalStatus: status,
                  refundAfter: variables.refundAfter,
                  refundFirst: variables.refundFirst,
                  refundBefore: variables.refundBefore,
                  refundLast: variables.refundLast,
                })
              }
              onExternalPageChange={(direction) =>
                setVariables(
                  direction === 'next'
                    ? {
                        ...variables,
                        externalBefore: undefined,
                        externalLast: undefined,
                        externalAfter: data.marketplaceExternalRefundReconciliations.pageInfo.endCursor ?? undefined,
                        externalFirst: 50,
                        externalProvider: variables.externalProvider,
                        externalStatus: variables.externalStatus,
                        refundAfter: variables.refundAfter,
                        refundFirst: variables.refundFirst,
                        refundBefore: variables.refundBefore,
                        refundLast: variables.refundLast,
                      }
                    : {
                        ...variables,
                        externalAfter: undefined,
                        externalFirst: undefined,
                        externalBefore: data.marketplaceExternalRefundReconciliations.pageInfo.startCursor ?? undefined,
                        externalLast: 50,
                        externalProvider: variables.externalProvider,
                        externalStatus: variables.externalStatus,
                        refundAfter: variables.refundAfter,
                        refundFirst: variables.refundFirst,
                        refundBefore: variables.refundBefore,
                        refundLast: variables.refundLast,
                      },
                )
              }
              onResolveExternal={(provider, externalRefundId, status, reason) => {
                commitResolveExternal({
                  variables: {
                    input: {
                      organizationId: data.organization?.id ?? '',
                      provider,
                      externalRefundId,
                      status,
                      reason,
                    },
                  },
                  onCompleted: () => setResolved((current) => [...current, `${provider}:${externalRefundId}`]),
                });
              }}
            />
          )}
        </StackColumn>
      </Box>
    </RootShell>
  );
};

const Page = () => {
  const { organizationCustomDomain } = useKnownParams();
  const [queryReference, loadQuery] = useQueryLoader<pageOrganizationRefunds_rootQuery>(RootQuery);
  const [variables, setVariables] = useState<QueryVariables>(() => {
    const to = startOfDay();
    return {
      externalFirst: 50,
      externalStatus: 'Open',
      refundFirst: 50,
      refundRequestedAtFrom: to.subtract(1, 'month').startOf('day').toISOString(),
      refundRequestedAtTo: to.endOf('day').toISOString(),
    };
  });
  if (!organizationCustomDomain) throw new Error('organizationCustomDomain is required');

  useEffect(() => {
    loadQuery({ organizationCustomDomain, ...variables }, { fetchPolicy: 'store-and-network' });
  }, [loadQuery, organizationCustomDomain, variables]);

  if (!queryReference) return <Loading />;
  return (
    <ErrorBoundary fallbackRender={({ error }) => <RelayError error={toRootError(error)} />}>
      <RefundManagement queryReference={queryReference} variables={variables} setVariables={setVariables} />
    </ErrorBoundary>
  );
};

export default memo(Page);
