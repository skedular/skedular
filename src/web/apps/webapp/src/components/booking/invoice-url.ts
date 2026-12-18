// Legacy local file URLs refer to the server's loopback interface, not the customer's.
// Proxy only known local Core PDF paths; external accounting URLs remain unchanged.
export const customerInvoiceUrl = (value: string): string => {
  try {
    const url = new URL(value);
    if (['localhost', '127.0.0.1', '[::1]'].includes(url.hostname) && /^\/api\/core\/v1\/private\/[a-z0-9_-]+\.pdf$/i.test(url.pathname)) {
      return `/api/v1/core/private/${url.pathname.split('/').pop()}`;
    }
  } catch {
    // Relative and malformed URLs are passed through to preserve existing behavior.
  }
  return value;
};
