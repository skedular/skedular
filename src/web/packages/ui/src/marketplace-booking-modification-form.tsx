'use client';

import Alert from '@mui/material/Alert';
import Autocomplete from '@mui/material/Autocomplete';
import Box from '@mui/material/Box';
import Button from '@mui/material/Button';
import FormControlLabel from '@mui/material/FormControlLabel';
import Dialog from '@mui/material/Dialog';
import DialogTitle from '@mui/material/DialogTitle';
import DialogContent from '@mui/material/DialogContent';
import Switch from '@mui/material/Switch';
import TextField from '@mui/material/TextField';
import { createFilterOptions } from '@mui/material/useAutocomplete';
import { TimePicker } from '@mui/x-date-pickers/TimePicker';
import type { DateRange } from '@mui/x-date-pickers-pro/models';
import { DatePicker } from '@mui/x-date-pickers/DatePicker';
import dayjs, { type Dayjs } from 'dayjs';
import utc from 'dayjs/plugin/utc';
import timezone from 'dayjs/plugin/timezone';

dayjs.extend(utc);
dayjs.extend(timezone);
import { useEffect, useMemo, useRef, useState } from 'react';
import TwoButtonsDialogActions from './commons/two-buttons-dialog-actions';
import SettingsSectionCard from './settings-section-card';
import StackColumn from './stack-column';
import StackRow from './stack-row';
import { BodyIconTypography } from './typography';

export type MarketplaceBookingResourceOption = { id: string; name: string; available: boolean };
export type MarketplaceBookingLocationOption = { id: string; name: string; timezone?: string | null };
export type MarketplaceBookingModificationFormValues = {
  from: string;
  until: string;
  reason: string | null;
  resourceIds: ReadonlyArray<string>;
  locationId: string | null;
};

type Props = {
  legacyDraftKey?: string;
  contextLabel?: string;
  scopeLabel?: string;
  initialFrom: string;
  initialUntil: string;
  currentResourceIds: ReadonlyArray<string>;
  currentResources: ReadonlyArray<{ id: string; name: string }>;
  currentLocationId: string | null;
  initialTimezone?: string | null;
  requireLocationTimezone?: boolean;
  locationSettingsHref?: (locationId: string) => string | null;
  availabilityLoading?: boolean;
  availabilityFailed?: boolean;
  locations: ReadonlyArray<MarketplaceBookingLocationOption>;
  resources: ReadonlyArray<MarketplaceBookingResourceOption>;
  canSelectResources: boolean;
  maximumResourceCount: number;
  isSubmitting?: boolean;
  error?: string | null;
  onWindowChange?: (values: { from: string; until: string; locationId: string | null }) => void;
  onSubmit: (values: MarketplaceBookingModificationFormValues) => void;
  onCancel: () => void;
};

const isMidnight = (value: Dayjs) => value.hour() === 0 && value.minute() === 0 && value.second() === 0;

const MarketplaceBookingModificationForm = ({
  legacyDraftKey,
  contextLabel,
  scopeLabel,
  initialFrom,
  initialUntil,
  currentResourceIds,
  currentResources,
  currentLocationId,
  initialTimezone,
  requireLocationTimezone = false,
  locationSettingsHref,
  availabilityLoading = false,
  availabilityFailed = false,
  locations,
  resources,
  canSelectResources,
  maximumResourceCount,
  isSubmitting = false,
  error = null,
  onWindowChange,
  onSubmit,
  onCancel,
}: Props) => {
  const [locationId, setLocationId] = useState<string | null>(currentLocationId);
  const candidateTimezone = locations.find((location) => location.id === locationId)?.timezone ?? (locationId === currentLocationId ? initialTimezone : null);
  const timezoneValid = useMemo(() => {
    try {
      if (!candidateTimezone) return false;
      Intl.DateTimeFormat(undefined, { timeZone: candidateTimezone });
      return true;
    } catch {
      return false;
    }
  }, [candidateTimezone]);
  const zone = useMemo(() => {
    try {
      if (candidateTimezone) {
        Intl.DateTimeFormat(undefined, { timeZone: candidateTimezone });
        return candidateTimezone;
      }
    } catch {
      /* Fall back explicitly when the location has no valid time zone. */
    }
    return '';
  }, [candidateTimezone]);
  const safeZone = zone || 'Etc/GMT';
  const initialStart = dayjs(initialFrom).tz(safeZone);
  const initialEnd = dayjs(initialUntil).tz(safeZone);
  const [selectedDate, setSelectedDate] = useState<Dayjs | null>(initialStart.startOf('day'));
  const [endDate, setEndDate] = useState<Dayjs | null>(initialEnd.startOf('day'));
  const [allDay, setAllDay] = useState(isMidnight(initialStart) && initialEnd.isSame(initialStart.add(1, 'day')));
  const [timeRange, setTimeRange] = useState<DateRange<Dayjs>>([initialStart, initialEnd]);
  const [reason, setReason] = useState('');
  const [resourceIds, setResourceIds] = useState<ReadonlyArray<string>>(currentResourceIds);
  const errorSummaryRef = useRef<HTMLDivElement>(null);
  const [validationError, setValidationError] = useState<string | null>(null);
  const [showValidation, setShowValidation] = useState(false);
  useEffect(() => {
    if (validationError) errorSummaryRef.current?.focus();
  }, [validationError]);
  const [dismissedError, setDismissedError] = useState<string | null>(null);
  useEffect(() => {
    if (!error) setDismissedError(null);
  }, [error]);
  const [confirmDiscard, setConfirmDiscard] = useState(false);
  const leavingRef = useRef(false);
  const [availabilityRetry, setAvailabilityRetry] = useState(0);
  useEffect(() => {
    if (!legacyDraftKey) return;
    try {
      sessionStorage.removeItem(legacyDraftKey);
    } catch {
      /* Storage may be unavailable. */
    }
  }, [legacyDraftKey]);
  const resourceOptions = useMemo(() => {
    const selected =
      locationId === currentLocationId
        ? currentResources
            .filter((current) => !resources.some((resource) => resource.id === current.id))
            .map((current) => ({
              ...current,
              available: false,
            }))
        : [];
    return [...resources, ...selected];
  }, [currentLocationId, currentResources, locationId, resources]);
  const filterLocation = createFilterOptions<MarketplaceBookingLocationOption>();
  const canSubmitResources = !canSelectResources || (resourceIds.length > 0 && resourceIds.length <= maximumResourceCount);
  const canSubmitReason = reason.trim().length > 0;
  const bookingChanged =
    locationId !== currentLocationId ||
    allDay !== (isMidnight(initialStart) && initialEnd.isSame(initialStart.add(1, 'day'))) ||
    !selectedDate?.isSame(initialStart, 'day') ||
    (!allDay && !endDate?.isSame(initialEnd, 'day')) ||
    (!allDay && (!timeRange[0]?.isSame(initialStart, 'minute') || !timeRange[1]?.isSame(initialEnd, 'minute'))) ||
    resourceIds.length !== currentResourceIds.length ||
    resourceIds.some((id) => !currentResourceIds.includes(id));
  const dirty = reason.length > 0 || bookingChanged;
  const proposedWindow = getWindowForPreview();
  function getWindowForPreview() {
    const [start, end] = timeRange;
    if (!selectedDate?.isValid() || (!allDay && (!endDate?.isValid() || !start?.isValid() || !end?.isValid()))) return null;
    const date = selectedDate.format('YYYY-MM-DD');
    const from = dayjs.tz(`${date} ${allDay ? '00:00' : start!.format('HH:mm')}`, safeZone);
    const until = allDay ? dayjs.tz(`${selectedDate.add(1, 'day').format('YYYY-MM-DD')} 00:00`, safeZone) : dayjs.tz(`${endDate!.format('YYYY-MM-DD')} ${end!.format('HH:mm')}`, safeZone);
    const requestedStart = allDay ? '00:00' : start!.format('HH:mm');
    const requestedEnd = allDay ? '00:00' : end!.format('HH:mm');
    if (from.format('HH:mm') !== requestedStart || until.format('HH:mm') !== requestedEnd) return null;
    return until.isAfter(from) ? { from, until } : null;
  }
  const initialZone = (() => {
    try {
      if (initialTimezone) {
        Intl.DateTimeFormat(undefined, { timeZone: initialTimezone });
        return initialTimezone;
      }
    } catch {
      /* Use the display fallback. */
    }
    return safeZone;
  })();
  const changedSchedule = !proposedWindow || proposedWindow.from.valueOf() !== dayjs(initialFrom).valueOf() || proposedWindow.until.valueOf() !== dayjs(initialUntil).valueOf();
  const changedResources = resourceIds.length !== currentResourceIds.length || resourceIds.some((id) => !currentResourceIds.includes(id));
  useEffect(() => {
    if (!dirty || isSubmitting) return;
    const originalUrl = window.location.href;
    const warn = (event: BeforeUnloadEvent) => {
      if (!leavingRef.current) {
        event.preventDefault();
        event.returnValue = '';
      }
    };
    const confirmNavigation = (event: MouseEvent) => {
      if (leavingRef.current || event.defaultPrevented || event.button !== 0 || event.metaKey || event.ctrlKey || event.shiftKey || event.altKey) return;
      const link = event.target instanceof Element ? (event.target.closest('a[href]') as HTMLAnchorElement | null) : null;
      if (!link || link.target === '_blank' || link.hasAttribute('download')) return;
      const target = new URL(link.href, window.location.href);
      if (target.origin === window.location.origin && target.pathname === window.location.pathname && target.search === window.location.search) return;
      if (!window.confirm('You have unsaved booking changes. Discard them and leave this page?')) {
        event.preventDefault();
        event.stopPropagation();
      } else leavingRef.current = true;
    };
    const confirmHistoryNavigation = (event: PopStateEvent) => {
      if (leavingRef.current) return;
      if (!window.confirm('You have unsaved booking changes. Discard them and leave this page?')) {
        event.stopImmediatePropagation();
        window.history.pushState(null, '', originalUrl);
      } else leavingRef.current = true;
    };
    window.addEventListener('beforeunload', warn);
    window.addEventListener('popstate', confirmHistoryNavigation, true);
    document.addEventListener('click', confirmNavigation, true);
    return () => {
      window.removeEventListener('beforeunload', warn);
      window.removeEventListener('popstate', confirmHistoryNavigation, true);
      document.removeEventListener('click', confirmNavigation, true);
    };
  }, [dirty, isSubmitting]);
  const getWindow = getWindowForPreview;
  useEffect(() => {
    const window = getWindow();
    if (window && (!requireLocationTimezone || timezoneValid)) onWindowChange?.({ from: window.from.toISOString(), until: window.until.toISOString(), locationId });
  }, [allDay, locationId, selectedDate, timeRange, endDate, zone, availabilityRetry, requireLocationTimezone, timezoneValid]); // The callback deliberately receives only complete windows.

  const submit = () => {
    if (isSubmitting) {
      setValidationError('The booking update is in progress.');
      return;
    }
    setDismissedError(error);
    setValidationError(null);
    setShowValidation(true);
    const window = getWindow();
    const validResourceIds = resourceIds.filter((id) => resourceOptions.some((resource) => resource.id === id));
    const errors: string[] = [];
    if (requireLocationTimezone && !timezoneValid) errors.push('Set the location time zone in location settings before updating.');
    if (!window) errors.push('Choose an end time after the start time.');
    if (!bookingChanged) errors.push('Change the date, time, location, or resource before updating.');
    if (!canSubmitReason) errors.push('Enter a message to the customer.');
    if (!canSubmitResources || (canSelectResources && validResourceIds.length !== resourceIds.length))
      errors.push(`Choose between 1 and ${maximumResourceCount} eligible resources.`);
    if (availabilityLoading) errors.push('Wait for the availability check to finish.');
    else if (availabilityFailed) errors.push('Retry the availability check before updating.');
    else if (canSelectResources && validResourceIds.some((id) => !resourceOptions.find((resource) => resource.id === id)?.available))
      errors.push('Choose an available resource for this time.');
    if (errors.length || !window) {
      setValidationError(errors.join(' '));
      return;
    }
    onSubmit({
      from: window.from.toISOString(),
      until: window.until.toISOString(),
      reason: reason.trim() || null,
      resourceIds: canSelectResources ? validResourceIds : resourceIds,
      locationId,
    });
  };

  return (
    <Box sx={{ width: '100%', maxWidth: 820, mx: 'auto', px: { xs: 1, sm: 2, md: 3 }, pt: { xs: 2, md: 3 }, pb: 4 }}>
      <SettingsSectionCard title="Modify booking" description={scopeLabel ?? 'Choose the new booking details.'}>
        <StackColumn spacing={2} sx={{ pt: 1 }}>
          <Box sx={{ p: 2, borderRadius: 2, bgcolor: 'action.hover' }}>
            <BodyIconTypography label="Current booking" />
            {contextLabel ? <BodyIconTypography label={contextLabel} /> : null}
            <BodyIconTypography
              label={`${dayjs(initialFrom).tz(initialZone).format('ddd, MMM D, YYYY · h:mm A')} – ${dayjs(initialUntil)
                .tz(initialZone)
                .format(dayjs(initialUntil).tz(initialZone).isSame(dayjs(initialFrom).tz(initialZone), 'day') ? 'h:mm A' : 'MMM D, h:mm A')}`}
            />
          </Box>
          {bookingChanged ? (
            <Alert severity="info">
              <BodyIconTypography label="Unsaved changes" />
              {changedSchedule ? (
                <BodyIconTypography
                  label={`Date and time: ${dayjs(initialFrom).tz(initialZone).format('MMM D, h:mm A')} – ${dayjs(initialUntil)
                    .tz(initialZone)
                    .format(
                      dayjs(initialUntil).tz(initialZone).isSame(dayjs(initialFrom).tz(initialZone), 'day') ? 'h:mm A' : 'MMM D, h:mm A',
                    )} → ${proposedWindow ? `${proposedWindow.from.format('MMM D, h:mm A')} – ${proposedWindow.until.format(proposedWindow.until.isSame(proposedWindow.from, 'day') ? 'h:mm A' : 'MMM D, h:mm A')}` : 'Choose a valid time'}`}
                />
              ) : null}
              {locationId !== currentLocationId ? (
                <BodyIconTypography
                  label={`Location: ${locations.find((item) => item.id === currentLocationId)?.name ?? 'Current location'} → ${locations.find((item) => item.id === locationId)?.name ?? 'Choose a location'}`}
                />
              ) : null}
              {changedResources ? (
                <BodyIconTypography
                  label={`Resource: ${currentResources.map((item) => item.name).join(', ') || 'None'} → ${
                    resourceOptions
                      .filter((item) => resourceIds.includes(item.id))
                      .map((item) => item.name)
                      .join(', ') || 'None'
                  }`}
                />
              ) : null}
            </Alert>
          ) : null}
          {dirty ? <BodyIconTypography label="These changes are not saved. Select Update booking to apply them." /> : null}
          <BodyIconTypography label="Date and time" />
          {validationError || (error && error !== dismissedError) ? (
            <Alert severity="error" tabIndex={-1} ref={errorSummaryRef}>
              {validationError ?? error}
            </Alert>
          ) : null}
          {requireLocationTimezone && !timezoneValid ? (
            <Alert severity="warning">
              Set the location time zone in location settings before updating.
              {locationId && locationSettingsHref?.(locationId) ? (
                <Button component="a" href={locationSettingsHref(locationId) ?? undefined} target="_blank" rel="noopener noreferrer">
                  Open location settings
                </Button>
              ) : null}
            </Alert>
          ) : null}
          <StackColumn spacing={1.5}>
            <StackRow spacing={2} sx={{ alignItems: 'center' }}>
              <DatePicker
                label="Start date"
                timezone={zone}
                format="MMM D, YYYY"
                value={selectedDate}
                onChange={(value) => {
                  setValidationError(null);
                  setDismissedError(error);
                  const nextDate = value ? dayjs.tz(value.format('YYYY-MM-DD'), zone) : null;
                  if (nextDate && selectedDate && endDate) setEndDate(endDate.add(nextDate.diff(selectedDate, 'day'), 'day'));
                  setSelectedDate(nextDate);
                }}
                disablePast
                slotProps={{ textField: { error: showValidation && !proposedWindow } }}
                sx={{ width: 245 }}
              />
              <FormControlLabel
                control={
                  <Switch
                    checked={allDay}
                    onChange={(event) => {
                      setValidationError(null);
                      setDismissedError(error);
                      setAllDay(event.target.checked);
                    }}
                  />
                }
                label="All day"
              />
            </StackRow>
            {!allDay ? (
              <DatePicker
                label="End date"
                timezone={zone}
                format="MMM D, YYYY"
                value={endDate}
                onChange={(value) => {
                  setValidationError(null);
                  setEndDate(value ? dayjs.tz(value.format('YYYY-MM-DD'), zone) : null);
                }}
                slotProps={{ textField: { error: showValidation && !proposedWindow } }}
                sx={{ width: 245 }}
              />
            ) : null}
            <StackRow spacing={2} sx={{ flexWrap: 'wrap', alignItems: 'center' }}>
              <TimePicker
                label="Start time"
                timezone={zone}
                value={timeRange[0]}
                onChange={(value) => {
                  setValidationError(null);
                  setTimeRange(([, end]) => [value, end]);
                }}
                disabled={allDay}
                slotProps={{ textField: { error: showValidation && !proposedWindow } }}
              />
              <TimePicker
                label="End time"
                timezone={zone}
                value={timeRange[1]}
                onChange={(value) => {
                  setValidationError(null);
                  setTimeRange(([start]) => [start, value]);
                }}
                disabled={allDay}
                slotProps={{ textField: { error: showValidation && !proposedWindow } }}
              />
            </StackRow>
            {!allDay && getWindow() ? <BodyIconTypography label={`Duration: ${getWindow()!.until.diff(getWindow()!.from, 'minute')} minutes`} /> : null}
          </StackColumn>
          {locations.length > 0 ? (
            <Autocomplete
              options={locations}
              value={locations.find((location) => location.id === locationId) ?? null}
              getOptionLabel={(location) => location.name}
              filterOptions={filterLocation}
              renderInput={(params) => <TextField {...params} label="Location" helperText="Choose a location with resources eligible for this product." />}
              onChange={(_, location) => {
                setValidationError(null);
                setDismissedError(error);
                const nextZone = location?.timezone || '';
                try {
                  Intl.DateTimeFormat(undefined, { timeZone: nextZone });
                  setSelectedDate((date) => date?.tz(nextZone, true) ?? null);
                  setEndDate((date) => date?.tz(nextZone, true) ?? null);
                  setTimeRange(([start, end]) => [start?.tz(nextZone, true) ?? null, end?.tz(nextZone, true) ?? null]);
                } catch {
                  /* The form will require valid location time data before saving. */
                }
                setLocationId(location?.id ?? null);
                setResourceIds(location?.id === currentLocationId ? currentResourceIds : []);
              }}
            />
          ) : null}
          {canSelectResources ? (
            <StackColumn spacing={0.5}>
              <BodyIconTypography label={maximumResourceCount === 1 ? 'Resource' : `Resources (${resourceIds.length}/${maximumResourceCount})`} />
              <BodyIconTypography
                label={
                  availabilityLoading
                    ? 'Checking availability…'
                    : availabilityFailed
                      ? 'Availability could not be checked. Change the date or time to retry.'
                      : 'Availability is checked for this date and time and again when you update.'
                }
                sx={{ opacity: 0.75 }}
              />
              {availabilityFailed ? (
                <Button onClick={() => setAvailabilityRetry((value) => value + 1)} sx={{ alignSelf: 'flex-start' }}>
                  Retry availability check
                </Button>
              ) : null}
              {resourceOptions.length > 0 ? (
                maximumResourceCount === 1 ? (
                  <Autocomplete
                    options={resourceOptions}
                    value={resourceOptions.find((resource) => resourceIds.includes(resource.id)) ?? null}
                    isOptionEqualToValue={(option, value) => option.id === value.id}
                    getOptionLabel={(resource) =>
                      availabilityLoading || availabilityFailed ? resource.name : resource.available ? `${resource.name} (available)` : `${resource.name} (unavailable)`
                    }
                    getOptionDisabled={(resource) => !resource.available && !resourceIds.includes(resource.id)}
                    onChange={(_, selected) => {
                      setValidationError(null);
                      setDismissedError(error);
                      setResourceIds(selected ? [selected.id] : []);
                    }}
                    renderInput={(params) => (
                      <TextField
                        {...params}
                        label="Resource"
                        error={
                          showValidation &&
                          (!canSubmitResources || availabilityFailed || resourceIds.some((id) => !resourceOptions.find((resource) => resource.id === id)?.available))
                        }
                        helperText="Select one available resource."
                      />
                    )}
                  />
                ) : (
                  <Autocomplete
                    multiple
                    options={resourceOptions}
                    value={resourceOptions.filter((resource) => resourceIds.includes(resource.id))}
                    isOptionEqualToValue={(option, value) => option.id === value.id}
                    getOptionLabel={(resource) =>
                      availabilityLoading || availabilityFailed ? resource.name : resource.available ? `${resource.name} (available)` : `${resource.name} (unavailable)`
                    }
                    getOptionDisabled={(resource) => !resource.available && !resourceIds.includes(resource.id)}
                    onChange={(_, selected) => {
                      setValidationError(null);
                      setDismissedError(error);
                      setResourceIds(selected.map((resource) => resource.id).slice(0, maximumResourceCount));
                    }}
                    renderInput={(params) => (
                      <TextField
                        {...params}
                        label="Resources"
                        error={
                          showValidation &&
                          (!canSubmitResources || availabilityFailed || resourceIds.some((id) => !resourceOptions.find((resource) => resource.id === id)?.available))
                        }
                        helperText={`Select up to ${maximumResourceCount} resources.`}
                      />
                    )}
                  />
                )
              ) : (
                <Alert severity="warning">No eligible resources are available for selection.</Alert>
              )}
            </StackColumn>
          ) : null}
          {reason.trim() && !bookingChanged && !validationError ? (
            <Alert severity="info">Change the date, time, location, or resource before updating. The reason explains that change.</Alert>
          ) : null}
          <TextField
            id="booking-change-reason"
            label="Message to the customer"
            required
            value={reason}
            onChange={(event) => {
              setReason(event.target.value);
              setValidationError(null);
              setDismissedError(error);
            }}
            error={showValidation && !canSubmitReason}
            helperText={
              showValidation && !canSubmitReason
                ? 'Enter a message to the customer. Tell the customer why you’re changing this booking.'
                : 'Tell the customer why you’re changing this booking. This message is recorded in the booking history.'
            }
            multiline
            minRows={2}
          />
          <BodyIconTypography label="Customer notification depends on available contact details." />
          {bookingChanged && reason.trim() ? (
            <Alert severity="info">
              <BodyIconTypography label="Customer message preview" />
              <BodyIconTypography label={reason.trim()} />
            </Alert>
          ) : null}
          <TwoButtonsDialogActions
            primaryLabel="Update booking"
            secondaryLabel="Cancel"
            onPrimaryClicked={submit}
            onSecondaryClicked={() => (dirty ? setConfirmDiscard(true) : onCancel())}
          />
        </StackColumn>
      </SettingsSectionCard>
      <Dialog open={confirmDiscard} onClose={() => setConfirmDiscard(false)} fullWidth maxWidth="xs">
        <DialogTitle>Discard your changes?</DialogTitle>
        <DialogContent>
          <BodyIconTypography label="Your booking changes have not been saved." />
          <TwoButtonsDialogActions
            primaryLabel="Discard changes"
            secondaryLabel="Keep editing"
            onPrimaryClicked={() => {
              leavingRef.current = true;
              onCancel();
            }}
            onSecondaryClicked={() => setConfirmDiscard(false)}
          />
        </DialogContent>
      </Dialog>
    </Box>
  );
};

export default MarketplaceBookingModificationForm;
