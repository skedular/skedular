import { RelayError, toRootError, useKnownParams } from '@skedular/shared';
import { Loading } from '@/components/loading';
import { EditProduct } from '@/components/product/editProduct';

import { RootShell } from '@/components/rootShell';

import type { pageOrganizationProduct_rootQuery } from '@/queries/__generated__/pageOrganizationProduct_rootQuery.graphql';
import { memo, useEffect, useRef, useState, useTransition } from 'react';
import { ErrorBoundary } from 'react-error-boundary';
import { graphql, PreloadedQuery, usePreloadedQuery, useQueryLoader } from 'react-relay';
import { v7 as uuid } from 'uuid';

const RootQuery = graphql`
  query pageOrganizationProduct_rootQuery($organizationCustomDomain: String!, $productId: String!, $multipleChoicesProductTagsSortingValues: [OrganizationTagOrderInput!]) {
    product(id: $productId) {
      listingMetadata {
        title
      }
    }
    ...editProduct_query
  }
`;

type Props = {
  queryReference: PreloadedQuery<pageOrganizationProduct_rootQuery, Record<string, unknown>>;
  onReloadRequired: () => void;
  organizationCustomDomain: string;
};

const RootPage = ({ queryReference, onReloadRequired, organizationCustomDomain }: Props) => {
  const rootData = usePreloadedQuery<pageOrganizationProduct_rootQuery>(RootQuery, queryReference);

  if (!rootData.product) {
    return null;
  }

  return (
    <RootShell>
      <EditProduct rootDataRelay={rootData} onReloadRequired={onReloadRequired} organizationCustomDomain={organizationCustomDomain} />
    </RootShell>
  );
};

const MemoRootPage = memo(RootPage);

const RootPageWithRelay = () => {
  const [queryReference, loadQuery] = useQueryLoader<pageOrganizationProduct_rootQuery>(RootQuery);
  const [triggerReloadId, setTriggerReloadId] = useState(uuid());
  const [editorQueryKey, setEditorQueryKey] = useState(0);
  const lastQueryReference = useRef(queryReference);
  const forceNetworkReload = useRef(false);
  const [, startTransition] = useTransition();
  const { organizationCustomDomain, productId } = useKnownParams();

  if (!organizationCustomDomain) {
    throw new Error('organizationCustomDomain is required');
  }

  if (!productId) {
    throw new Error('productId is required');
  }

  useEffect(() => {
    const fetchPolicy = forceNetworkReload.current ? 'network-only' : 'store-and-network';
    forceNetworkReload.current = false;
    loadQuery(
      {
        organizationCustomDomain,
        productId,
        multipleChoicesProductTagsSortingValues: [
          {
            direction: 'ASCENDING',
            field: 'NAME',
          },
        ],
      },
      {
        fetchPolicy,
      },
    );
  }, [loadQuery, triggerReloadId, organizationCustomDomain, productId]);

  useEffect(() => {
    if (queryReference && queryReference !== lastQueryReference.current) {
      lastQueryReference.current = queryReference;
      setEditorQueryKey((key) => key + 1);
    }
  }, [queryReference]);

  const handleReloadRequired = () => {
    forceNetworkReload.current = true;
    startTransition(() => {
      setTriggerReloadId(uuid());
    });
  };

  if (!queryReference) {
    return <Loading />;
  }

  return (
    <ErrorBoundary fallbackRender={({ error }) => <RelayError error={toRootError(error)} />}>
      <MemoRootPage key={editorQueryKey} queryReference={queryReference} onReloadRequired={handleReloadRequired} organizationCustomDomain={organizationCustomDomain} />
    </ErrorBoundary>
  );
};

export default memo(RootPageWithRelay);
