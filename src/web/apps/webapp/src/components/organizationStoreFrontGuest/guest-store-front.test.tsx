import { createTheme, ThemeProvider } from '@mui/material/styles';
import { fireEvent, render, screen } from '@testing-library/react';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { GuestStoreFront } from './guest-store-front';

const state = vi.hoisted(() => ({ selected: null as null | { variables: { locationId: string } }, load: vi.fn(), dispose: vi.fn() }));
const organization = {
  name: 'Workspace',
  marketplaceListingMetadata: { title: 'Welcome', subTitle: '', about: '', includedFeatures: [] },
  featureImages: [] as { original: { url: string } }[],
};

vi.mock('react-relay', () => ({
  graphql: (strings: TemplateStringsArray) => strings[0],
  usePreloadedQuery: (_query: unknown, reference: { variables?: { locationId?: string } }) =>
    reference.variables?.locationId ? { location: { products: [] } } : { organizationPublic: organization },
  useFragment: () => ({ products: { edges: [{ node: { id: 'default-product', pricingOptions: [] } }] } }),
  useQueryLoader: () => [state.selected, state.load, state.dispose],
}));
vi.mock('./guest-store-front-locations-strip', () => ({
  default: ({ onLocationChange }: { onLocationChange: (id: string) => void }) => <button onClick={() => onLocationChange('location-1')}>Select location</button>,
}));
vi.mock('./guest-store-front-product-card', () => ({ default: () => <div>Default product</div> }));
vi.mock('./guest-store-front-footer', () => ({ default: () => null }));

describe('GuestStoreFront', () => {
  beforeEach(() => {
    state.selected = null;
    organization.featureImages = [];
    state.load.mockReset();
    state.dispose.mockReset();
  });

  it('omits the empty hero image area when the organization has no images', () => {
    render(
      <ThemeProvider theme={createTheme()}>
        <GuestStoreFront queryReference={{} as never} organizationCustomDomain="example" />
      </ThemeProvider>,
    );
    expect(screen.getByRole('heading', { name: 'Welcome' })).toBeInTheDocument();
    expect(screen.queryByRole('img', { name: 'Workspace' })).not.toBeInTheDocument();
    expect(screen.getByTestId('storefront-hero').children).toHaveLength(1);
  });

  it('includes the hero media area when an organization image is available', () => {
    organization.featureImages = [{ original: { url: 'https://example.com/workspace.jpg' } }];
    render(
      <ThemeProvider theme={createTheme()}>
        <GuestStoreFront queryReference={{} as never} organizationCustomDomain="example" />
      </ThemeProvider>,
    );
    expect(screen.getByRole('img', { name: 'Workspace' })).toBeInTheDocument();
    expect(screen.getByTestId('storefront-hero').children).toHaveLength(2);
  });

  it('shows loading instead of stale products while filtering, then shows an empty result', () => {
    state.selected = { variables: { locationId: 'previous-location' } };
    const view = render(
      <ThemeProvider theme={createTheme()}>
        <GuestStoreFront queryReference={{} as never} organizationCustomDomain="example" />
      </ThemeProvider>,
    );
    expect(screen.getByText('Default product')).toBeInTheDocument();
    fireEvent.click(screen.getByRole('button', { name: 'Select location' }));
    expect(screen.getByRole('status')).toHaveTextContent('Loading products');
    expect(screen.queryByText('Default product')).not.toBeInTheDocument();
    expect(state.load).toHaveBeenCalledWith({ locationId: 'location-1' }, expect.any(Object));

    state.selected = { variables: { locationId: 'location-1' } };
    view.rerender(
      <ThemeProvider theme={createTheme()}>
        <GuestStoreFront queryReference={{} as never} organizationCustomDomain="example" />
      </ThemeProvider>,
    );
    expect(screen.getByRole('status')).toHaveTextContent('No products available here');
  });
});
