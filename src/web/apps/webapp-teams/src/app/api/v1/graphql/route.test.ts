import { NextRequest } from 'next/server';
import { afterEach, describe, expect, it, vi } from 'vitest';

vi.mock('@workos-inc/authkit-nextjs', () => ({
  authkit: vi.fn(async () => ({ headers: new Headers(), session: {} })),
  partitionAuthkitHeaders: vi.fn(() => ({ responseHeaders: new Headers() })),
  applyResponseHeaders: vi.fn((response) => response),
}));
vi.mock('@skedular/shared', () => ({
  getTraceContextHeaders: () => ({}),
  logTraceContextIngress: vi.fn(),
}));

describe('GraphQL proxy', () => {
  afterEach(() => vi.unstubAllGlobals());

  it('forwards SSE negotiation and cancellation while streaming the response', async () => {
    vi.stubEnv('GATEWAY_ENDPOINT', 'http://localhost:9000/');
    const upstream = new Response('event: next\ndata: {}\n\n', {
      status: 200,
      headers: { 'content-type': 'text/event-stream' },
    });
    const fetchMock = vi.fn().mockResolvedValue(upstream);
    vi.stubGlobal('fetch', fetchMock);
    const { POST } = await import('./route');
    const request = new NextRequest('http://localhost/api/v1/graphql', {
      method: 'POST',
      headers: { accept: 'text/event-stream', 'content-type': 'application/json' },
      body: JSON.stringify({ query: 'subscription { example }' }),
    });

    const response = await POST(request);
    const [url, options] = fetchMock.mock.calls[0];
    expect(url.toString()).toBe('http://localhost:9000/api/v1/graphql');
    expect(options.headers.Accept).toBe('text/event-stream');
    expect(options.signal).toBe(request.signal);
    expect(response.headers.get('content-type')).toBe('text/event-stream');
    expect(await response.text()).toBe('event: next\ndata: {}\n\n');
  });

  it('preserves GET query parameters without sending a request body', async () => {
    vi.stubEnv('GATEWAY_ENDPOINT', 'http://localhost:9000/');
    const fetchMock = vi.fn().mockResolvedValue(new Response('{}'));
    vi.stubGlobal('fetch', fetchMock);
    const { GET } = await import('./route');
    const request = new NextRequest('http://localhost/api/v1/graphql?query=%7Bviewer%7D');

    await GET(request);
    const [url, options] = fetchMock.mock.calls[0];
    expect(url.search).toBe('?query=%7Bviewer%7D');
    expect(options.body).toBeUndefined();
  });
});
