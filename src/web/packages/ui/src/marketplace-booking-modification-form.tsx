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
import { TimeRangePicker } from '@mui/x-date-pickers-pro/TimeRangePicker';
import type { DateRange } from '@mui/x-date-pickers-pro/models';
import { DatePicker } from '@mui/x-date-pickers/DatePicker';
import dayjs, { type Dayjs } from 'dayjs';
import timezone from 'dayjs/plugin/timezone';
import utc from 'dayjs/plugin/utc';
import { useEffect, useMemo, useState } from 'react';
import TwoButtonsDialogActions from './commons/two-buttons-dialog-actions';
import SettingsSectionCard from './settings-section-card';
import StackColumn from './stack-column';
import StackRow from './stack-row';
import { BodyIconTypography } from './typography';

dayjs.extend(utc);
dayjs.extend(timezone);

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
  draftKey?: string;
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
  locations: ReadonlyArray<MarketplaceBookingLocationOption>;
  resources: ReadonlyArray<MarketplaceBookingResourceOption>;
  canSelectResources: boolean;
  maximumResourceCount: number;
  isSubmitting?: boolean;
  error?: string | null;
  onWindowChange?: (values: { from: string; until: string; locationId: string | null }) => void;
  availabilityLoading?: boolean;
  availabilityFailed?: boolean;
  onRetryAvailability?: (values: { from: string; until: string; locationId: string | null }) => void;
  onSubmit: (values: MarketplaceBookingModificationFormValues) => void;
  onCancel: () => void;
};

const isMidnight = (value: Dayjs) => value.hour() === 0 && value.minute() === 0 && value.second() === 0;

const MarketplaceBookingModificationForm = ({
  draftKey,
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
  locations,
  resources,
  canSelectResources,
  maximumResourceCount,
  isSubmitting = false,
  error = null,
  onWindowChange,
  availabilityLoading = false,
  availabilityFailed = false,
  onRetryAvailability,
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
  const zone = timezoneValid ? candidateTimezone! : 'Etc/GMT';
  const initialStart = dayjs(initialFrom).tz(zone);
  const initialEnd = dayjs(initialUntil).tz(zone);
  const [selectedDate, setSelectedDate] = useState<Dayjs | null>(initialStart.startOf('day'));
  const [endDate, setEndDate] = useState<Dayjs | null>(initialEnd.startOf('day'));
  const [allDay, setAllDay] = useState(isMidnight(initialStart) && initialEnd.isSame(initialStart.add(1, 'day')));
  const [timeRange, setTimeRange] = useState<DateRange<Dayjs>>([initialStart, initialEnd]);
  useEffect(() => {
    setSelectedDate((date) => date?.tz(zone, true) ?? null);
    setEndDate((date) => date?.tz(zone, true) ?? null);
    setTimeRange(([start, end]) => [start?.tz(zone, true) ?? null, end?.tz(zone, true) ?? null]);
  }, [zone]);
  const [reason, setReason] = useState('');
  const [resourceIds, setResourceIds] = useState<ReadonlyArray<string>>(currentResourceIds);
  const [validationError, setValidationError] = useState<string | null>(null);
  const [showValidation, setShowValidation] = useState(false);
  const [dismissedError, setDismissedError] = useState<string | null>(null);
  useEffect(() => {
    if (!error) setDismissedError(null);
  }, [error]);
  const [confirmDiscard, setConfirmDiscard] = useState(false);
  const [draftReady, setDraftReady] = useState(false);
  const [draftRestored, setDraftRestored] = useState(false);
  useEffect(() => {
    if (draftKey) {
      try {
        const saved = sessionStorage.getItem(draftKey);
        if (saved) {
          const draft = JSON.parse(saved);
          if (typeof draft.reason === 'string' && typeof draft.allDay === 'boolean' && Array.isArray(draft.resourceIds)) {
            setSelectedDate(draft.date ? dayjs(draft.date).tz(zone) : null);
            setEndDate(draft.end ? dayjs(draft.end).tz(zone).startOf('day') : null);
            setTimeRange([draft.start ? dayjs(draft.start).tz(zone) : null, draft.end ? dayjs(draft.end).tz(zone) : null]);
            setAllDay(draft.allDay);
            setReason(draft.reason);
            setLocationId(draft.locationId ?? null);
            setResourceIds(draft.resourceIds);
            setDraftRestored(true);
          }
        }
      } catch {
        /* Storage may be unavailable or contain an invalid draft. */
      }
    }
    setDraftReady(true);
  }, [draftKey]);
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
  const dirty =
    reason.length > 0 ||
    locationId !== currentLocationId ||
    allDay !== (isMidnight(initialStart) && initialEnd.isSame(initialStart.add(1, 'day'))) ||
    !selectedDate?.isSame(initialStart, 'day') ||
    !endDate?.isSame(initialEnd, 'day') ||
    (!allDay && (!timeRange[0]?.isSame(initialStart, 'minute') || !timeRange[1]?.isSame(initialEnd, 'minute'))) ||
    resourceIds.length !== currentResourceIds.length ||
    resourceIds.some((id) => !currentResourceIds.includes(id));
  useEffect(() => {
    const warn = (event: BeforeUnloadEvent) => {
      if (dirty && !isSubmitting) event.preventDefault();
    };
    window.addEventListener('beforeunload', warn);
    return () => window.removeEventListener('beforeunload', warn);
  }, [dirty, isSubmitting]);
  useEffect(() => {
    if (!draftReady || !draftKey) return;
    try {
      if (!dirty) sessionStorage.removeItem(draftKey);
      else
        sessionStorage.setItem(
          draftKey,
          JSON.stringify({
            date: selectedDate?.toISOString() ?? null,
            endDate: endDate?.toISOString() ?? null,
            start: timeRange[0]?.toISOString() ?? null,
            end: timeRange[1]?.toISOString() ?? null,
            allDay,
            reason,
            locationId,
            resourceIds,
          }),
        );
    } catch {
      /* The editor remains usable when session storage is unavailable. */
    }
  }, [draftReady, draftKey, dirty, selectedDate, endDate, timeRange, allDay, reason, locationId, resourceIds]);
  const discard = () => {
    if (draftKey) {
      try {
        sessionStorage.removeItem(draftKey);
      } catch {
        /* Storage can be unavailable. */
      }
    }
    onCancel();
  };
  const getWindow = () => {
    const [startTime, endTime] = timeRange;
    if (!selectedDate || (!allDay && (!endDate || !startTime || !endTime)) || (requireLocationTimezone && !timezoneValid)) return null;
    const date = selectedDate.format('YYYY-MM-DD');
    const from = allDay ? dayjs.tz(`${date} 00:00`, zone) : dayjs.tz(`${date} ${startTime!.format('HH:mm')}`, zone);
    const until = allDay
      ? dayjs.tz(`${selectedDate.add(1, 'day').format('YYYY-MM-DD')} 00:00`, zone)
      : dayjs.tz(`${endDate!.format('YYYY-MM-DD')} ${endTime!.format('HH:mm')}`, zone);
    return until.isAfter(from) ? { from, until } : null;
  };
  useEffect(() => {
    const window = getWindow();
    if (window) onWindowChange?.({ from: window.from.toISOString(), until: window.until.toISOString(), locationId });
  }, [allDay, locationId, selectedDate, timeRange, zone, requireLocationTimezone, timezoneValid]); // The callback deliberately receives only complete windows.

  const submit = () => {
    setDismissedError(error);
    setValidationError(null);
    setShowValidation(true);
    const window = getWindow();
    if (!window) {
      setValidationError('Choose an end time after the new start time.');
      return;
    }
    if (!canSubmitReason) {
      setValidationError('Provide a reason for this booking change.');
      return;
    }
    if (availabilityLoading) {
      setValidationError('Wait for the availability check to finish.');
      return;
    }
    if (availabilityFailed) {
      setValidationError('Retry the availability check before updating.');
      return;
    }
    const validResourceIds = resourceIds.filter((id) => resourceOptions.some((resource) => resource.id === id));
    if (!canSubmitResources || validResourceIds.length !== resourceIds.length) {
      setValidationError(`Choose between 1 and ${maximumResourceCount} eligible resources.`);
      return;
    }
    onSubmit({
      from: window.from.toISOString(),
      until: window.until.toISOString(),
      reason: reason.trim() || null,
      resourceIds: validResourceIds,
      locationId,
    });
  };

  return (
    <Box sx={{ width: '100%', maxWidth: 1200, mx: 'auto', px: { xs: 1, sm: 2, md: 3 }, pt: { xs: 2, md: 3 }, pb: 4 }}>
      <SettingsSectionCard title="Modify booking" description={scopeLabel ?? 'Choose the new booking details.'}>
        <StackColumn spacing={2} sx={{ pt: 1 }}>
          {contextLabel ? <BodyIconTypography label={contextLabel} /> : null}
          {draftRestored ? <Alert severity="info">Your unsaved changes were restored from this browser session.</Alert> : null}
          <BodyIconTypography label="Times are shown in the location's time zone. Availability is checked for the selected date and time and checked again when you update." />
          {requireLocationTimezone && !timezoneValid ? (
            <Alert severity="error">
              <StackColumn spacing={1}>
                <BodyIconTypography label="Set a valid time zone for this location before modifying its booking times." />
                {locationSettingsHref && locationId ? <Button href={locationSettingsHref(locationId) ?? undefined}>Open location settings</Button> : null}
              </StackColumn>
            </Alert>
          ) : null}
          {validationError || (error && error !== dismissedError) ? <Alert severity="error">{validationError ?? error}</Alert> : null}
          {availabilityFailed && getWindow() && onRetryAvailability ? (
            <Button
              onClick={() => {
                const window = getWindow();
                if (window)
                  onRetryAvailability({
                    from: window.from.toISOString(),
                    until: window.until.toISOString(),
                    locationId,
                  });
              }}
            >
              Retry availability check
            </Button>
          ) : null}
          <StackColumn spacing={1.5}>
            <StackRow spacing={2} sx={{ alignItems: 'center' }}>
              <DatePicker
                label="Date"
                format="MMM D, YYYY"
                timezone={zone}
                value={selectedDate}
                onChange={(value) => {
                  setValidationError(null);
                  setDismissedError(error);
                  const nextDate = value ? dayjs.tz(value.format('YYYY-MM-DD'), zone).startOf('day') : null;
                  const dayDelta = nextDate && selectedDate ? nextDate.startOf('day').diff(selectedDate.startOf('day'), 'day') : 0;
                  setSelectedDate(nextDate);
                  setEndDate((date) => (date && nextDate ? date.add(dayDelta, 'day') : nextDate));
                }}
                disablePast
                sx={{ width: 245 }}
              />
              {!allDay ? (
                <DatePicker
                  label="End date"
                  format="MMM D, YYYY"
                  timezone={zone}
                  value={endDate}
                  onChange={(value) => {
                    setValidationError(null);
                    setDismissedError(error);
                    setEndDate(value ? dayjs.tz(value.format('YYYY-MM-DD'), zone).startOf('day') : null);
                  }}
                  disablePast
                  sx={{ width: 245 }}
                />
              ) : null}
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
                label="All Day"
              />
            </StackRow>
            <TimeRangePicker
              timezone={zone}
              value={timeRange}
              onChange={(value) => {
                setValidationError(null);
                setDismissedError(error);
                setTimeRange(value);
              }}
              disabled={allDay}
              sx={{ width: 245 }}
            />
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
                setLocationId(location?.id ?? null);
                setResourceIds(location?.id === currentLocationId ? currentResourceIds : []);
              }}
            />
          ) : null}
          {canSelectResources ? (
            <StackColumn spacing={0.5}>
              <BodyIconTypography label={`Resources (${resourceIds.length}/${maximumResourceCount})`} />
              <BodyIconTypography
                label={`Select up to ${maximumResourceCount} eligible resource${maximumResourceCount === 1 ? '' : 's'}. Availability is checked again when you confirm.`}
                sx={{ opacity: 0.75 }}
              />
              {resourceOptions.length > 0 ? (
                maximumResourceCount === 1 ? (
                  <Autocomplete
                    options={resourceOptions}
                    value={resourceOptions.find((resource) => resourceIds.includes(resource.id)) ?? null}
                    isOptionEqualToValue={(option, value) => option.id === value.id}
                    getOptionLabel={(resource) => (resource.available ? resource.name : `${resource.name} (unavailable)`)}
                    getOptionDisabled={(resource) => !resource.available && !resourceIds.includes(resource.id)}
                    onChange={(_, selected) => {
                      setValidationError(null);
                      setDismissedError(error);
                      setResourceIds(selected ? [selected.id] : []);
                    }}
                    renderInput={(params) => <TextField {...params} label="Resources" helperText="Select one resource." />}
                  />
                ) : (
                  <Autocomplete
                    multiple
                    options={resourceOptions}
                    value={resourceOptions.filter((resource) => resourceIds.includes(resource.id))}
                    isOptionEqualToValue={(option, value) => option.id === value.id}
                    getOptionLabel={(resource) => (resource.available ? resource.name : `${resource.name} (unavailable)`)}
                    getOptionDisabled={(resource) => !resource.available && !resourceIds.includes(resource.id)}
                    onChange={(_, selected) => {
                      setValidationError(null);
                      setDismissedError(error);
                      setResourceIds(selected.map((resource) => resource.id).slice(0, maximumResourceCount));
                    }}
                    renderInput={(params) => <TextField {...params} label="Resources" helperText={`Select up to ${maximumResourceCount} resources.`} />}
                  />
                )
              ) : (
                <Alert severity="warning">No eligible resources are available for selection.</Alert>
              )}
            </StackColumn>
          ) : null}
          <TextField
            label="Reason"
            required
            value={reason}
            onChange={(event) => {
              setReason(event.target.value);
              setValidationError(null);
              setDismissedError(error);
            }}
            error={showValidation && !canSubmitReason}
            helperText={showValidation && !canSubmitReason ? 'Enter a reason for the change.' : 'Required. The reason is recorded and sent to the customer.'}
            multiline
            minRows={2}
          />
          <TwoButtonsDialogActions
            primaryLabel="Update booking"
            secondaryLabel="Cancel"
            primaryDisabled={isSubmitting}
            onPrimaryClicked={submit}
            onSecondaryClicked={() => (dirty ? setConfirmDiscard(true) : onCancel())}
          />
        </StackColumn>
      </SettingsSectionCard>
      <Dialog open={confirmDiscard} onClose={() => setConfirmDiscard(false)} fullWidth maxWidth="xs">
        <DialogTitle>Discard your changes?</DialogTitle>
        <DialogContent>
          <BodyIconTypography label="Your booking changes have not been saved." />
          <TwoButtonsDialogActions primaryLabel="Discard changes" secondaryLabel="Keep editing" onPrimaryClicked={discard} onSecondaryClicked={() => setConfirmDiscard(false)} />
        </DialogContent>
      </Dialog>
    </Box>
  );
};

export default MarketplaceBookingModificationForm;
