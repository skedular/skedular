import { authkit } from '@workos-inc/authkit-nextjs';
import { NextRequest, NextResponse } from 'next/server';
import { applyAuthkitResponseHeaders, getForwardedAuthorizationHeader } from '../../../authkit-response-headers';

export const GET = async (request: NextRequest, context: { params: Promise<{ filename: string }> }) => {
  const { filename } = await context.params;
  if (!/^[a-zA-Z0-9_-]+\.pdf$/i.test(filename)) return new NextResponse(null, { status: 400 });

  const { headers: authkitHeaders, session } = await authkit(request);
  const headers: Record<string, string> = {
    'X-SSO-Cookies': Buffer.from(JSON.stringify(request.cookies.getAll().filter((item) => item.name.startsWith('organization-sso'))), 'binary').toString('base64'),
  };
  const authorization = getForwardedAuthorizationHeader(request.headers.get('Authorization'), session.accessToken);
  if (authorization) headers.Authorization = authorization;

  const response = await fetch(new URL(`/api/core/v1/private/${encodeURIComponent(filename)}`, process.env.GATEWAY_ENDPOINT), {
    headers,
    cache: 'no-store',
    signal: request.signal,
  });
  const responseHeaders = new Headers();
  for (const name of ['content-type', 'content-disposition']) {
    const value = response.headers.get(name);
    if (value) responseHeaders.set(name, value);
  }
  responseHeaders.set('Cache-Control', 'private, no-store');
  return applyAuthkitResponseHeaders(
    request,
    new NextResponse(response.body, {
      status: response.status,
      headers: responseHeaders,
    }),
    authkitHeaders,
  );
};
