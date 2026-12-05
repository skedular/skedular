type PaymentStatus = { readonly type: string; readonly name: string };
type Cycle = {
  readonly startDate: string;
  readonly endDate: string | null;
  readonly marketplaceBooking?: { readonly paymentStatus: PaymentStatus } | null;
};

export const getCurrentCyclePayment = (cycles: ReadonlyArray<Cycle>, fallback: PaymentStatus, now = Date.now()): PaymentStatus => {
  const billedCycles = cycles.filter((cycle) => cycle.marketplaceBooking != null);
  const started = billedCycles.filter((cycle) => new Date(cycle.startDate).getTime() <= now);
  const active = started.filter((cycle) => !cycle.endDate || new Date(cycle.endDate).getTime() >= now);
  const candidates = active.length ? active : started.length ? started : billedCycles;
  const latest = [...candidates].sort((a, b) => new Date(b.startDate).getTime() - new Date(a.startDate).getTime())[0];
  return latest?.marketplaceBooking?.paymentStatus ?? fallback;
};

export const isCurrentSubscriptionHistory = (item: { readonly sourceType: string; readonly lifecycleState: string }) =>
  item.sourceType === 'SUBSCRIPTION' && item.lifecycleState === 'PAYMENT_FAILED';
