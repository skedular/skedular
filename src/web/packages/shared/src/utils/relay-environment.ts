import { createClient } from 'graphql-sse';
import type { FetchFunction, GraphQLResponse, SubscribeFunction } from 'relay-runtime';
import { Environment, Network, Observable, RecordSource, Store } from 'relay-runtime';
import { v7 as uuid } from 'uuid';
import { isServer } from './constants';

const HTTP_RETRY_ATTEMPTS = 10;
const HTTP_RETRY_DELAY_MS = 1000;
const GRAPHQL_ERROR_RETRY_ATTEMPTS = 10;

const customerApiKeySecretHandlers = new Map<string, (secret: string) => void>();

export function registerCustomerApiKeySecretHandler(clientMutationId: string, handler: (secret: string) => void) {
  customerApiKeySecretHandlers.set(clientMutationId, handler);

  return () => {
    if (customerApiKeySecretHandlers.get(clientMutationId) === handler) {
      customerApiKeySecretHandlers.delete(clientMutationId);
    }
  };
}

const isRecord = (value: unknown): value is Record<string, unknown> => typeof value === 'object' && value !== null && !Array.isArray(value);

const captureCustomerApiKeySecret = (payload: GraphQLResponse, variables: unknown) => {
  if (!('data' in payload) || !isRecord(payload.data) || !isRecord(payload.data.createMyApiKey)) return;

  const createPayload = payload.data.createMyApiKey;
  const secret = createPayload.secret;
  if (typeof secret !== 'string') return;

  if (isRecord(variables) && isRecord(variables.input) && typeof variables.input.clientMutationId === 'string') {
    const clientMutationId = variables.input.clientMutationId;
    const handler = customerApiKeySecretHandlers.get(clientMutationId);
    customerApiKeySecretHandlers.delete(clientMutationId);
    handler?.(secret);
  }

  // Relay must never receive this one-time value, even when there is no waiting consumer.
  delete createPayload.secret;
};

/**
 * HTTP status codes that represent transient infrastructure or rate-limiting
 * conditions where retrying is useful. The one-time API-key create mutation opts out because
 * the server may have committed before its response was lost.
 *
 * 408 – Request Timeout (server timed out waiting for the client/upstream)
 * 429 – Too Many Requests (rate-limited; back off and retry)
 * 500 – Internal Server Error (may be a transient server-side fault)
 * 502 – Bad Gateway (proxy/gateway received an invalid upstream response)
 * 503 – Service Unavailable (server temporarily overloaded or in maintenance)
 * 504 – Gateway Timeout (proxy/gateway did not receive a timely upstream response)
 */
const RETRYABLE_HTTP_STATUSES = new Set([408, 429, 500, 502, 503, 504]);

const sleep = async (milliseconds: number) => {
  await new Promise((resolve) => setTimeout(resolve, milliseconds));
};

const getGraphqlErrors = (payload: GraphQLResponse) => ('errors' in payload && Array.isArray(payload.errors) ? payload.errors : undefined);

const isAuthorizationError = (errors: NonNullable<ReturnType<typeof getGraphqlErrors>>) =>
  errors.some((error) => {
    const extensions = 'extensions' in error && typeof error.extensions === 'object' && error.extensions !== null ? error.extensions : undefined;
    const code = extensions && 'code' in extensions ? extensions.code : undefined;
    const message = typeof error.message === 'string' ? error.message : '';

    return code === 'UNAUTHENTICATED' || code === 'FORBIDDEN' || /unauthori[sz]ed|unauthenticated|forbidden/i.test(message);
  });

export function createNetwork(endpoint: string, token?: string | null | undefined) {
  const buildHeaders = () => {
    const headers: { [key: string]: string } = {
      'X-Correlation-Id': uuid(),
    };

    if (token) {
      headers['Authorization'] = `Bearer ${token}`;
    }

    return headers;
  };

  const fetchFn: FetchFunction = async (params, variables, _cacheConfig, _uploadables) => {
    void _cacheConfig;
    void _uploadables;

    const isQueryOperation = params.operationKind === 'query';
    const isOneTimeApiKeyCreate = params.name === 'customerApiKeys_createMyApiKeyMutation';
    let graphqlErrorAttempts = 0;

    for (let attempt = 1; attempt <= HTTP_RETRY_ATTEMPTS; attempt += 1) {
      let response: Response;
      try {
        response = await fetch(endpoint, {
          method: 'POST',
          headers: { ...buildHeaders(), 'Content-Type': 'application/json' },
          body: JSON.stringify({
            query: params.text,
            variables,
          }),
        });
      } catch (error) {
        if (isOneTimeApiKeyCreate) throw error;

        // Network-level failure (connection reset, DNS error, etc.) — retry.
        await sleep(HTTP_RETRY_DELAY_MS);
        continue;
      }

      if (!isOneTimeApiKeyCreate && RETRYABLE_HTTP_STATUSES.has(response.status)) {
        await sleep(HTTP_RETRY_DELAY_MS);
        continue;
      }

      const payload = (await response.json()) as GraphQLResponse;
      captureCustomerApiKeySecret(payload, variables);
      const errors = getGraphqlErrors(payload);
      const hasGraphqlErrors = response.status === 200 && errors != null && errors.length > 0;
      // Purchase history remains usable if only the optional federated customer
      // details failed; preserve all other GraphQL error handling.
      if (
        params.name === 'pageOrganizationSubscriptions_rootQuery' &&
        'data' in payload &&
        payload.data != null &&
        errors?.length &&
        errors.every((error) => Array.isArray(error.path) && error.path[0] === 'marketplacePurchases' && error.path.includes('customer'))
      ) {
        return payload;
      }
      if (isQueryOperation && hasGraphqlErrors && !isAuthorizationError(errors) && graphqlErrorAttempts < GRAPHQL_ERROR_RETRY_ATTEMPTS) {
        graphqlErrorAttempts += 1;
        await sleep(HTTP_RETRY_DELAY_MS);
        continue;
      }

      return payload;
    }

    throw new Error('GraphQL request retries exhausted.');
  };

  const sseClient = createClient({
    url: endpoint,
    headers: buildHeaders,
  });

  const subscribeFn: SubscribeFunction = (params, variables, _cacheConfig) =>
    Observable.create<GraphQLResponse>((sink) => {
      void _cacheConfig;

      const dispose = sseClient.subscribe(
        {
          query: params.text ?? '',
          variables,
        },
        {
          next: (value) => sink.next(value as GraphQLResponse),
          error: (err) => sink.error(err instanceof Error ? err : new Error(String(err))),
          complete: () => sink.complete(),
        },
      );

      return () => {
        dispose();
      };
    });

  return Network.create(fetchFn, subscribeFn);
}

let clientEnvironment: Environment | undefined;
let clientEnvironmentKey: string | undefined;

export function getEnvironment(endpoint: string, token?: string | null | undefined): Environment {
  if (isServer) {
    return new Environment({
      network: createNetwork(endpoint, token),
      store: new Store(new RecordSource()),
      isServer: true,
    });
  } else {
    const environmentKey = `${endpoint}:${token ?? ''}`;

    if (clientEnvironment == null || clientEnvironmentKey !== environmentKey) {
      clientEnvironment = new Environment({
        network: createNetwork(endpoint, token),
        store: new Store(new RecordSource()),
      });
      clientEnvironmentKey = environmentKey;
    }

    return clientEnvironment;
  }
}
