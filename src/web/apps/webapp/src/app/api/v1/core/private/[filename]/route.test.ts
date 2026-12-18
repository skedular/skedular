import { beforeEach, describe, expect, it, vi } from 'vitest';
import { NextRequest } from 'next/server';
import { GET } from './route';

vi.mock('@workos-inc/authkit-nextjs', () => ({
  authkit: vi.fn(async () => ({
    headers: new Headers(),
    session: { accessToken: 'customer-token' },
  })),
}));
vi.mock('../../../authkit-response-headers', () => ({
  applyAuthkitResponseHeaders: (_request: unknown, response: Response) => response,
  getForwardedAuthorizationHeader: (_authorization: unknown, token: string) => `Bearer ${token}`,
}));

describe('private invoice proxy', () => {
  beforeEach(() => vi.stubEnv('GATEWAY_ENDPOINT', 'http://gateway.internal/'));

  it('forwards the customer identity to the fixed Core path and does not cache the response', async () => {
    const fetchMock = vi.spyOn(globalThis, 'fetch').mockResolvedValue(new Response('pdf', { headers: { 'Content-Type': 'application/pdf' } }));
    const request = new NextRequest('https://marketplace.example/api/v1/core/private/invoice-1.pdf');
    const response = await GET(request, { params: Promise.resolve({ filename: 'invoice-1.pdf' }) });
    expect(fetchMock).toHaveBeenCalledWith(
      new URL('http://gateway.internal/api/core/v1/private/invoice-1.pdf'),
      expect.objectContaining({
        headers: expect.objectContaining({ Authorization: 'Bearer customer-token' }),
        cache: 'no-store',
      }),
    );
    expect(response.headers.get('cache-control')).toBe('private, no-store');
    expect(response.headers.get('content-type')).toBe('application/pdf');
    fetchMock.mockRestore();
  });

  it('rejects paths that are not invoice PDF names', async () => {
    const response = await GET(new NextRequest('https://marketplace.example/api/v1/core/private/file'), { params: Promise.resolve({ filename: '../file' }) });
    expect(response.status).toBe(400);
  });
});
