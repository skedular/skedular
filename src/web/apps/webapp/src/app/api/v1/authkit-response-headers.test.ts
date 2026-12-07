import { describe, expect, it, vi } from 'vitest';
import { getForwardedAuthorizationHeader } from './authkit-response-headers';

vi.mock('@workos-inc/authkit-nextjs', () => ({
  applyResponseHeaders: vi.fn(),
  partitionAuthkitHeaders: vi.fn(),
}));

describe('getForwardedAuthorizationHeader', () => {
  it('forwards the API key authorization unchanged when no bearer session is present', () => {
    expect(getForwardedAuthorizationHeader('ApiKey sk_id.secret', undefined)).toBe('ApiKey sk_id.secret');
  });

  it('uses the existing bearer session when one is available', () => {
    expect(getForwardedAuthorizationHeader('ApiKey sk_id.secret', 'session-token')).toBe('Bearer session-token');
  });
});
