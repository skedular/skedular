type Input = {
  isCancelled: boolean;
  hasRecurringBookings: boolean;
  upcomingCount?: number | null;
  unresolvedCount?: number | null;
};

export const shouldHideUpcomingBookings = ({ isCancelled, hasRecurringBookings, upcomingCount, unresolvedCount }: Input) =>
  isCancelled && (!hasRecurringBookings || (upcomingCount === 0 && unresolvedCount === 0));
