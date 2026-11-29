import { useCallback, useMemo, useState } from 'react';

export type HostListingCoordinatorState = {
  locationId: string | null;
  productId: string | null;
  productReady: boolean;
  pendingProductDraft: {
    locationId: string;
    title?: string;
    about?: string;
    price?: number;
    currency?: 'USD' | 'NZD';
    cadence?: string;
    membershipTerm?: string;
    cancellationPolicyType?: string;
    imageUrls?: string[];
    minDurationMinutes?: number;
    maxDurationMinutes?: number;
    isTaxInclusive?: boolean;
    supportsSubscriptionAutoRenewal?: boolean;
  } | null;
};

let sharedState: HostListingCoordinatorState = {
  locationId: null,
  productId: null,
  productReady: false,
  pendingProductDraft: null,
};

export const useHostListingCoordinator = () => {
  const [state, setState] = useState<HostListingCoordinatorState>({
    ...sharedState,
  });

  const syncState = useCallback((next: HostListingCoordinatorState) => {
    sharedState = next;
    setState(next);
  }, []);

  const setLocationCreated = (locationId: string) => {
    syncState({ ...sharedState, locationId });
  };

  const setProductReady = (productId: string) => {
    syncState({ ...sharedState, productId, productReady: true });
  };

  const setPendingProductDraft = (draft: NonNullable<HostListingCoordinatorState['pendingProductDraft']>) => {
    syncState({ ...sharedState, pendingProductDraft: draft });
  };

  const clearPendingProductDraft = useCallback(
    (expectedDraft?: NonNullable<HostListingCoordinatorState['pendingProductDraft']>) => {
      if (expectedDraft && sharedState.pendingProductDraft !== expectedDraft) return;
      syncState({ ...sharedState, pendingProductDraft: null });
    },
    [syncState],
  );

  const canEditProduct = useMemo(() => state.productReady && Boolean(state.productId), [state.productId, state.productReady]);

  return {
    state,
    canEditProduct,
    setLocationCreated,
    setProductReady,
    setPendingProductDraft,
    clearPendingProductDraft,
  };
};
