import { formatLocationAddress, locationAvailabilityLabel } from '@skedular/ui';
import { shouldNavigateCard } from '@skedular/ui';
import { getRelayErrorMessage, useIntegratedPlatform } from '@skedular/shared';
import { NewBookingButton } from '@/components/booking/addBooking';
import { bookingCardSx, BodyIconTypography, DefaultDialogTitle, LeadIconTypography, SmallIconTypography, StackColumn, StackRow, TwoButtonsDialogActions } from '@skedular/ui';
import { EllipseMenuIcon, LocationIcon } from '@/components/icons';
import { getOrganizationBookingsBaseLink, getOrganizationLocationBaseLink, getOrganizationLocationFloorPlansLink } from '@/components/links';
import { MoreActionsMenu, moreActionsMenuAllOptions, MoreActionsMenuItemType, MoreActionsMenuOptionType } from '@/components/moreActionsMenu';
import { errorNotificationOptions, NotificationContent } from '@/components/notification';
import { DialogTransition } from '@/components/transitions';

import type { locationCard_addCustomerPreferredLocationMutation } from '@/queries/__generated__/locationCard_addCustomerPreferredLocationMutation.graphql';
import type { locationCard_deleteLocationMutation } from '@/queries/__generated__/locationCard_deleteLocationMutation.graphql';
import type { locationCard_LocationDetails$key } from '@/queries/__generated__/locationCard_LocationDetails.graphql';
import type { locationCard_query$key } from '@/queries/__generated__/locationCard_query.graphql';
import type { locationCard_removeCustomerPreferredLocationMutation } from '@/queries/__generated__/locationCard_removeCustomerPreferredLocationMutation.graphql';
import Card from '@mui/material/Card';
import CardContent from '@mui/material/CardContent';
import Button from '@mui/material/Button';
import Dialog from '@mui/material/Dialog';
import DialogContent from '@mui/material/DialogContent';
import DialogContentText from '@mui/material/DialogContentText';
import IconButton from '@mui/material/IconButton';
import LinearProgress from '@mui/material/LinearProgress';
import Link from '@mui/material/Link';
import Tooltip from '@mui/material/Tooltip';
import Box from '@mui/system/Box';
import { Dayjs } from 'dayjs';
import NextLink from 'next/link';
import { useRouter } from 'next/navigation';
import { memo, useMemo, useState } from 'react';
import { graphql, useFragment, useMutation } from 'react-relay';
import { toast } from 'react-toastify';
import { v7 as uuid } from 'uuid';
import Image from 'next/image';

type Props = {
  rootDataRelay: locationCard_query$key;
  locationDetailsRelay: locationCard_LocationDetails$key;
  onReloadRequired: () => void;
  organizationCustomDomain: string;
  connectionIds: string[];
  availableResourcesCount: number | null;
  availabilityFiltered?: boolean;
  availablePercentage: number;
  defaultDate: Dayjs;
};

const LocationCard = ({
  rootDataRelay,
  locationDetailsRelay,
  connectionIds,
  onReloadRequired,
  organizationCustomDomain,
  availableResourcesCount,
  availabilityFiltered = false,
  availablePercentage,
  defaultDate,
}: Props) => {
  const rootData = useFragment(
    graphql`
      fragment locationCard_query on Query {
        me {
          preferredLocations {
            id
          }
        }
      }
    `,
    rootDataRelay,
  );

  const locationDetails = useFragment(
    graphql`
      fragment locationCard_LocationDetails on LocationDetails {
        id
        name
        zones {
          id
          name
          color
        }
        resources {
          totalCount
        }
        physicalAddress {
          multilinesFormattedAddress
        }
        featureImages {
          original {
            url
          }
          thumbnail {
            url
          }
        }
        floorPlanCount
        canDelete
        organization {
          customDomain
        }
        uniqueClaimCode
      }
    `,
    locationDetailsRelay,
  );

  const [commitDeleteLocation] = useMutation<locationCard_deleteLocationMutation>(graphql`
    mutation locationCard_deleteLocationMutation($connectionIds: [ID!]!, $input: DeleteLocationInput!) {
      deleteLocation(input: $input) {
        location {
          id @deleteEdge(connections: $connectionIds)
        }
      }
    }
  `);

  const [commitAddCustomerPreferredLocation] = useMutation<locationCard_addCustomerPreferredLocationMutation>(graphql`
    mutation locationCard_addCustomerPreferredLocationMutation($input: AddCustomerPreferredLocationInput!) {
      addCustomerPreferredLocation(input: $input) {
        customer {
          id
          preferredLocations {
            id
          }
        }
      }
    }
  `);

  const [commitRemoveCustomerPreferredLocation] = useMutation<locationCard_removeCustomerPreferredLocationMutation>(graphql`
    mutation locationCard_removeCustomerPreferredLocationMutation($input: RemoveCustomerPreferredLocationInput!) {
      removeCustomerPreferredLocation(input: $input) {
        customer {
          id
          preferredLocations {
            id
          }
        }
      }
    }
  `);

  const { integratedPlatform } = useIntegratedPlatform();
  const router = useRouter();
  const themedToast = toast;
  const [moreActionsAnchorEl, setMoreActionsAnchorEl] = useState<null | HTMLElement>(null);
  const moreActionsMenuOpen = Boolean(moreActionsAnchorEl);
  const [locationRemoveConfirmationDialogOpen, setLocationRemoveConfirmationDialogOpen] = useState(false);
  const isPreferred = useMemo(() => rootData.me?.preferredLocations.some((item) => item.id === locationDetails.id), [locationDetails.id, rootData.me?.preferredLocations]);

  let moreActionsOption: MoreActionsMenuItemType[] = [moreActionsMenuAllOptions[MoreActionsMenuOptionType.EditLocation]];

  if (locationDetails.canDelete) {
    moreActionsOption = moreActionsOption.concat(moreActionsMenuAllOptions[MoreActionsMenuOptionType.DeleteLocation]);
  }

  moreActionsOption = moreActionsOption.concat(
    isPreferred ? moreActionsMenuAllOptions[MoreActionsMenuOptionType.RemoveAsPreferredLocation] : moreActionsMenuAllOptions[MoreActionsMenuOptionType.SetAsPreferredLocation],
  );

  moreActionsOption = moreActionsOption.concat(moreActionsMenuAllOptions[MoreActionsMenuOptionType.ViewLocationBookings]);

  const editLink = getOrganizationLocationBaseLink(integratedPlatform, locationDetails.organization!.customDomain!, locationDetails.id);

  const handleMoreActionsMenuClick = (event: React.MouseEvent<HTMLElement>) => {
    setMoreActionsAnchorEl(event.currentTarget);
  };

  const handleMoreActionsMenuItemClick = (id: MoreActionsMenuOptionType) => {
    setMoreActionsAnchorEl(null);

    switch (id) {
      case MoreActionsMenuOptionType.EditLocation:
        router.push(editLink);
        break;

      case MoreActionsMenuOptionType.DeleteLocation:
        handleRemoveLocationClicked();
        break;

      case MoreActionsMenuOptionType.ViewLocationBookings:
        router.push(getOrganizationBookingsBaseLink(integratedPlatform, locationDetails.organization!.customDomain!, { locationId: locationDetails.id }));
        break;

      case MoreActionsMenuOptionType.SetAsPreferredLocation:
        handleSetAsPreferredLocationClicked();
        break;

      case MoreActionsMenuOptionType.RemoveAsPreferredLocation:
        handleRemoveAsPreferredLocationClicked();
        break;
    }
  };

  const handleRemoveLocationClicked = () => {
    setLocationRemoveConfirmationDialogOpen(true);
  };

  const handleCancelRemovingLocationClick = () => {
    setLocationRemoveConfirmationDialogOpen(false);
  };

  const handleViewFloorPlanClick = () => {
    router.push(getOrganizationLocationFloorPlansLink(integratedPlatform, organizationCustomDomain, locationDetails.id));
  };

  const handleConfirmRemovingLocationClick = () => {
    commitDeleteLocation({
      variables: {
        connectionIds: connectionIds,
        input: {
          clientMutationId: uuid(),
          id: locationDetails.id,
        },
      },
      onCompleted: (_, errors) => {
        if (errors && errors.length > 0) {
          themedToast(<NotificationContent content={`Failed to remove location '${locationDetails.name}'. Error: ${getRelayErrorMessage(errors)}.`} />, errorNotificationOptions);

          return;
        }
      },
      onError: (error) => {
        themedToast(<NotificationContent content={`Failed to remove location '${locationDetails.name}'. Error: ${error.message}.`} />, errorNotificationOptions);
      },
    });
  };

  const handleSetAsPreferredLocationClicked = () => {
    commitAddCustomerPreferredLocation({
      variables: {
        input: {
          clientMutationId: uuid(),
          locationId: locationDetails.id,
        },
      },
      onCompleted: (_, errors) => {
        if (errors && errors.length > 0) {
          themedToast(
            <NotificationContent content={`Failed to set location '${locationDetails.name}' as your preferred location. Error: ${getRelayErrorMessage(errors)}.`} />,
            errorNotificationOptions,
          );

          return;
        }
      },
      onError: (error) => {
        themedToast(
          <NotificationContent content={`Failed to set location '${locationDetails.name}' as your preferred location. Error: ${error.message}.`} />,
          errorNotificationOptions,
        );
      },
    });
  };

  const handleRemoveAsPreferredLocationClicked = () => {
    commitRemoveCustomerPreferredLocation({
      variables: {
        input: {
          clientMutationId: uuid(),
          locationId: locationDetails.id,
        },
      },
      onCompleted: (_, errors) => {
        if (errors && errors.length > 0) {
          themedToast(
            <NotificationContent content={`Failed to remove the location '${locationDetails.name}' as your preferred location. Error: ${getRelayErrorMessage(errors)}.`} />,
            errorNotificationOptions,
          );

          return;
        }
      },
      onError: (error) => {
        themedToast(
          <NotificationContent content={`Failed to remove the location '${locationDetails.name}' as your preferred location. Error: ${error.message}.`} />,
          errorNotificationOptions,
        );
      },
    });
  };

  const resourcesCount = locationDetails.resources.totalCount;
  const hasFloorPlans = locationDetails.floorPlanCount > 0;
  const zones = locationDetails.zones.map(({ id, name, color }) => ({ id, name, color }));
  const primaryFeatureImage = locationDetails.featureImages[0]?.thumbnail?.url ?? locationDetails.featureImages[0]?.original?.url;
  const safeAvailablePercentage = Number.isFinite(availablePercentage) ? Math.max(0, Math.min(100, availablePercentage)) : 0;
  const availableTodayLabel = locationAvailabilityLabel(availableResourcesCount, resourcesCount, availabilityFiltered);
  const fullAddressLabel = formatLocationAddress(locationDetails.physicalAddress?.multilinesFormattedAddress) || 'No address configured';
  const compactAddressLabel = fullAddressLabel;
  const zoneNames = zones.map((zone) => zone.name).filter((name): name is string => Boolean(name));
  const zonesLabel = zoneNames.length ? `Zones: ${zoneNames.slice(0, 2).join(', ')}${zoneNames.length > 2 ? ` +${zoneNames.length - 2}` : ''}` : '';

  return (
    <>
      <Card
        sx={bookingCardSx}
        onClick={(event) => {
          if (shouldNavigateCard(event)) router.push(editLink);
        }}
      >
        <CardContent sx={{ p: 2.5, height: '100%', '&:last-child': { pb: 2.5 } }}>
          <StackColumn spacing={1.75} sx={{ height: '100%' }}>
            <StackRow sx={{ alignItems: 'center', flexWrap: 'nowrap', gap: 2, minHeight: 56 }}>
              <Box
                sx={{
                  width: 56,
                  height: 56,
                  borderRadius: 3,
                  border: 1,
                  borderColor: (theme) => (theme.palette.mode === 'light' ? 'rgba(15, 23, 42, 0.08)' : theme.palette.divider),
                  display: 'flex',
                  alignItems: 'center',
                  justifyContent: 'center',
                  overflow: 'hidden',
                  position: 'relative',
                  flexShrink: 0,
                  bgcolor: (theme) => (theme.palette.mode === 'light' ? 'rgba(15, 23, 42, 0.04)' : theme.palette.action.hover),
                }}
              >
                {primaryFeatureImage ? (
                  <>
                    <Image width={56} height={56} unoptimized alt="" src={primaryFeatureImage} style={{ width: '100%', height: '100%', objectFit: 'cover' }} />
                  </>
                ) : (
                  <LocationIcon excludeTooltip />
                )}
              </Box>

              <StackColumn spacing={0.75} sx={{ minWidth: 0, flexGrow: 1, justifyContent: 'center' }}>
                <Tooltip title={[locationDetails.name, fullAddressLabel, zoneNames.length ? `Zones: ${zoneNames.join(', ')}` : ''].filter(Boolean).join(' · ')}>
                  <Link component={NextLink} className="booking-card-link" href={editLink} underline="none" color="inherit" sx={{ display: 'block', minWidth: 0 }}>
                    <LeadIconTypography label={locationDetails.name} sx={{ minWidth: 0, overflowWrap: 'anywhere' }} />
                  </Link>
                </Tooltip>
                <SmallIconTypography label={compactAddressLabel} sx={{ color: 'text.secondary', overflowWrap: 'anywhere' }} />
              </StackColumn>

              <StackRow sx={{ gap: 0.5, flexWrap: 'nowrap' }}>
                {moreActionsOption.length > 0 && (
                  <IconButton onClick={handleMoreActionsMenuClick} aria-label="Open location actions">
                    <EllipseMenuIcon />
                  </IconButton>
                )}
              </StackRow>
            </StackRow>

            <StackColumn spacing={0.75} sx={{ flexGrow: 1 }}>
              <BodyIconTypography label={availableTodayLabel} />
              {availableResourcesCount !== null && resourcesCount > 0 && !availabilityFiltered && (
                <LinearProgress
                  aria-label={availableTodayLabel}
                  value={safeAvailablePercentage}
                  variant="determinate"
                  sx={{ width: '100%', height: 6, borderRadius: 999, bgcolor: 'action.hover' }}
                />
              )}
              {zonesLabel && <SmallIconTypography label={zonesLabel} sx={{ color: 'text.secondary', overflowWrap: 'anywhere' }} />}
              {locationDetails.uniqueClaimCode && <SmallIconTypography label={`Claim code ${locationDetails.uniqueClaimCode}`} />}
            </StackColumn>

            <StackRow
              sx={{
                gap: 1,
                flexWrap: 'wrap',
                mt: 'auto',
                pt: 1.5,
                borderTop: 1,
                borderColor: (theme) => (theme.palette.mode === 'light' ? 'rgba(15, 23, 42, 0.08)' : theme.palette.divider),
                justifyContent: 'space-between',
              }}
            >
              {hasFloorPlans && (
                <Button size="small" onClick={handleViewFloorPlanClick} sx={{ textTransform: 'none', color: 'text.primary', textDecoration: 'underline' }}>
                  View floor plan
                </Button>
              )}
              <Box sx={{ flexGrow: 1 }} />
              {locationDetails.organization?.customDomain !== 'skedularpubliclocations' && (
                <NewBookingButton
                  onReloadRequired={onReloadRequired}
                  defaultDate={defaultDate}
                  organizationCustomDomain={organizationCustomDomain}
                  defaultLocationId={locationDetails.id}
                  label="Book"
                  hideIcon
                  variant="contained"
                  size="small"
                  invertDefaultColor
                  sx={{
                    textTransform: 'none',
                    minWidth: 88,
                    backgroundColor: 'primary.main',
                    borderColor: 'primary.main',
                    color: 'primary.contrastText',
                    '&:hover': {
                      backgroundColor: 'primary.dark',
                      borderColor: 'primary.dark',
                    },
                  }}
                />
              )}
            </StackRow>
          </StackColumn>
        </CardContent>
      </Card>

      <MoreActionsMenu anchorEl={moreActionsAnchorEl} open={moreActionsMenuOpen} onMenuItemClick={handleMoreActionsMenuItemClick} options={moreActionsOption} />

      <Dialog slots={{ transition: DialogTransition }} open={locationRemoveConfirmationDialogOpen} onClose={handleCancelRemovingLocationClick}>
        <DefaultDialogTitle title="Remove Location" />
        <DialogContent sx={{ marginTop: 2 }}>
          <DialogContentText>{`Are you sure you want to remove the location "${locationDetails.name}"?`}</DialogContentText>
          <TwoButtonsDialogActions
            onPrimaryClicked={handleConfirmRemovingLocationClick}
            onSecondaryClicked={handleCancelRemovingLocationClick}
            primaryLabel="Remove"
            secondaryLabel="Cancel"
          />
        </DialogContent>
      </Dialog>
    </>
  );
};

export default memo(LocationCard);
