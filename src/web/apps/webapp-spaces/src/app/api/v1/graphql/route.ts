import { authkit } from '@workos-inc/authkit-nextjs';
import { NextRequest, NextResponse } from 'next/server';
import { v7 as uuid } from 'uuid';
import { getTraceContextHeaders, logTraceContextIngress } from '@skedular/shared';
import { applyAuthkitResponseHeaders, getForwardedAuthorizationHeader } from '../authkit-response-headers';

const federatedGraphQLEndpoint = new URL('/api/v1/graphql', process.env.GATEWAY_ENDPOINT).href;

const handler = async (request: NextRequest) => {
  logTraceContextIngress('webapp-spaces', request);
  const { headers: authkitHeaders, session } = await authkit(request);
  const authorization = request.headers.get('Authorization');
  const correlationId = request.headers.get('X-Correlation-Id') ?? uuid();
  const forwardedAuthorization = getForwardedAuthorizationHeader(authorization, session.accessToken);

  const headers: Record<string, string> = {
    Accept: request.headers.get('Accept') ?? 'application/json',
    'Content-Type': request.headers.get('Content-Type') ?? 'application/json',
    'X-Correlation-Id': correlationId,
    'X-SSO-Cookies': Buffer.from(JSON.stringify(request.cookies.getAll().filter((item) => item.name.startsWith('organization-sso'))), 'binary').toString('base64'),
    ...getTraceContextHeaders(request.headers),
  };

  if (forwardedAuthorization) {
    headers.Authorization = forwardedAuthorization;
  }

  const target = new URL(federatedGraphQLEndpoint);
  target.search = request.nextUrl.search;
  const response = await fetch(target, {
    method: request.method,
    headers,
    body: request.method === 'GET' ? undefined : await request.text(),
    signal: request.signal,
  });

  // Stream the response through so subscriptions (SSE) keep flowing.
  return applyAuthkitResponseHeaders(
    request,
    new NextResponse(response.body, {
      status: response.status,
      headers: response.headers,
    }),
    authkitHeaders,
  );
};

export { handler as GET, handler as POST };
