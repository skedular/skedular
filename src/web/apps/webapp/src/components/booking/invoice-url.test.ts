import { describe, expect, it } from 'vitest';
import { customerInvoiceUrl } from './invoice-url';

describe('customerInvoiceUrl', () => {
  it('routes a locally generated invoice through the application gateway', () => {
    expect(customerInvoiceUrl('http://localhost:9000/api/core/v1/private/abc-123.pdf')).toBe('/api/v1/core/private/abc-123.pdf');
  });
  it('leaves external invoice URLs and unrelated paths alone', () => {
    expect(customerInvoiceUrl('https://example.com/invoice/123')).toBe('https://example.com/invoice/123');
    expect(customerInvoiceUrl('http://localhost:9000/other/file.pdf')).toBe('http://localhost:9000/other/file.pdf');
  });
});
