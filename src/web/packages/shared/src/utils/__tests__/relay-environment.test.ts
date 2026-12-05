import { afterEach, describe, expect, it, vi } from 'vitest';
import { createNetwork } from '../relay-environment';

const query = {
  id: null,
  cacheID: 'test',
  name: 'UnauthorizedQuery',
  operationKind: 'query' as const,
  text: 'query { protectedField }',
  metadata: {},
};

const executeQuery = (network: ReturnType<typeof createNetwork>) =>
  new Promise<unknown>((resolve, reject) => {
    network.execute(query, {}, {}).subscribe({ next: resolve, error: reject });
  });

describe('createNetwork GraphQL query retries', () => {
  it('returns the unauthorized-operation response without retrying', async () => {
    const payload = {
      errors: [
        { message: 'Attempted to perform an unauthorized operation.', path: ['marketplaceBookingSubscription'] },
        { message: 'Attempted to perform an unauthorized operation.', path: ['marketplaceBookingSubscriptionCancellationModes'] },
        { message: 'Attempted to perform an unauthorized operation.', path: ['marketplaceBookingSubscriptionRefundPreview'] },
      ],
      data: null,
    };
    const fetchMock = vi.fn().mockResolvedValue(new Response(JSON.stringify(payload), { status: 200 }));
    vi.stubGlobal('fetch', fetchMock);

    const result = await executeQuery(createNetwork('/graphql'));

    expect(result).toEqual(payload);
    expect(fetchMock).toHaveBeenCalledTimes(1);
  });

  it('does not retry a GraphQL UNAUTHENTICATED error', async () => {
    const payload = {
      errors: [{ message: 'Request failed', extensions: { code: 'UNAUTHENTICATED' } }],
      data: null,
    };
    const fetchMock = vi.fn().mockResolvedValue(new Response(JSON.stringify(payload), { status: 200 }));
    vi.stubGlobal('fetch', fetchMock);

    await executeQuery(createNetwork('/graphql'));

    expect(fetchMock).toHaveBeenCalledTimes(1);
  });

  it('continues retrying non-authorization GraphQL query errors', async () => {
    const payload = { errors: [{ message: 'Temporary resolver failure' }], data: null };
    const fetchMock = vi
      .fn()
      .mockResolvedValueOnce(new Response(JSON.stringify(payload), { status: 200 }))
      .mockResolvedValueOnce(new Response(JSON.stringify({ data: { protectedField: 'available' } }), { status: 200 }));
    vi.stubGlobal('fetch', fetchMock);

    await expect(executeQuery(createNetwork('/graphql'))).resolves.toEqual({ data: { protectedField: 'available' } });
    expect(fetchMock).toHaveBeenCalledTimes(2);
  });
});

afterEach(() => {
  vi.unstubAllGlobals();
  vi.restoreAllMocks();
});
