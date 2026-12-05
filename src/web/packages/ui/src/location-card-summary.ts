/** Format the full address without dropping lines needed to identify a location. */
export const formatLocationAddress = (address: string | null | undefined): string =>
  address
    ?.split('\n')
    .map((line) => line.trim())
    .filter(Boolean)
    .join(', ') || '';

/** The availability query asks for resources available across the full day. */
export const locationAvailabilityLabel = (available: number | null, total: number, filtered: boolean): string => {
  if (available === null) return 'Availability unavailable';
  if (total === 0) return 'No resources configured';
  if (filtered) return `${available} matching resource${available === 1 ? '' : 's'} available all day`;
  return `${available} of ${total} resources available all day`;
};
