import { afterEach, expect, it, vi } from 'vitest';
import { createNetwork } from '../../../../../../../packages/shared/src/utils/relay-environment';

it('sends a single JSON content type for a GraphQL SSE subscription', async () => {
  const fetchMock = vi.fn().mockResolvedValue(
    new Response('event: complete\ndata: {}\n\n', {
      headers: { 'content-type': 'text/event-stream' },
    }),
  );
  vi.stubGlobal('fetch', fetchMock);

  const network = createNetwork('/api/v1/graphql');
  const completed = new Promise<void>((resolve, reject) => {
    network
      .execute(
        {
          id: null,
          cacheID: 'test',
          name: 'TestSubscription',
          operationKind: 'subscription',
          text: 'subscription { example }',
          metadata: {},
        },
        {},
        {},
      )
      .subscribe({
        complete: resolve,
        error: reject,
      });
  });
  await completed;

  const headers = new Headers(fetchMock.mock.calls[0][1].headers);
  expect(headers.get('content-type')).toBe('application/json; charset=utf-8');
  expect(headers.get('accept')).toBe('text/event-stream');
});

afterEach(() => vi.unstubAllGlobals());
