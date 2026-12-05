import { fireEvent, render, screen } from '@testing-library/react';
import { createTheme, ThemeProvider } from '@mui/material/styles';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import MarketplaceProductCard from './marketplace-product-card';

const push = vi.fn();
const product = {
  id: 'product-1',
  listingMetadata: { title: 'Workspace', subTitle: 'A room' },
  featureImages: [],
  currency: { name: 'USD' },
  pricingOptions: [
    { id: 'plan-1', index: 0, listingMetadata: { title: 'First plan' }, membershipTerm: 'HOURLY', price: 50, isTaxInclusive: true, availableDays: [] },
    { id: 'plan-2', index: 1, listingMetadata: { title: 'Second plan' }, membershipTerm: 'HOURLY', price: 100, isTaxInclusive: true, availableDays: [] },
  ],
};

vi.mock('react-relay', () => ({ graphql: (strings: TemplateStringsArray) => strings[0], useFragment: () => product }));
vi.mock('next/navigation', () => ({ useRouter: () => ({ push }) }));
vi.mock('@/hooks/use-known-params', () => ({ default: () => ({ isCustomDomain: false }) }));
vi.mock('@skedular/shared', () => ({ useIntegratedPlatform: () => ({}), formatPriceForDisplay: (_currency: string, price: number) => `$${price}` }));

describe('MarketplaceProductCard', () => {
  beforeEach(() => push.mockReset());

  it('books the plan selected by the customer', () => {
    render(
      <ThemeProvider theme={createTheme()}>
        <MarketplaceProductCard productRelay={{} as never} organizationCustomDomain="example" />
      </ThemeProvider>,
    );

    const first = screen.getByRole('radio', { name: /First plan/ });
    const second = screen.getByRole('radio', { name: /Second plan/ });
    expect(first).toBeChecked();
    fireEvent.click(second);
    expect(second).toBeChecked();
    expect(first).not.toBeChecked();
    fireEvent.click(screen.getByRole('button', { name: 'Book now' }));
    expect(push).toHaveBeenCalledWith(expect.stringContaining('plan-2'));
  });

  it('opens subscription checkout for a recurring plan', () => {
    product.pricingOptions[1].membershipTerm = 'MONTHLY';
    try {
      render(
        <ThemeProvider theme={createTheme()}>
          <MarketplaceProductCard productRelay={{} as never} organizationCustomDomain="example" />
        </ThemeProvider>,
      );
      fireEvent.click(screen.getByRole('radio', { name: /Second plan/ }));
      fireEvent.click(screen.getByRole('button', { name: 'Choose plan' }));
      expect(push).toHaveBeenCalledWith(expect.stringMatching(/\/subscribe\?pricingOptionId=plan-2/));
    } finally {
      product.pricingOptions[1].membershipTerm = 'HOURLY';
    }
  });
});
