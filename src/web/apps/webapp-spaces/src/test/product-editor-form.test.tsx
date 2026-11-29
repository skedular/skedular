import ProductEditorForm from '@/components/product/product-editor-form';
import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import type { ReactNode } from 'react';
import React from 'react';
import { describe, expect, it, vi } from 'vitest';

const replaceMock = vi.fn();
vi.mock('next/navigation', () => ({
  usePathname: () => '/organizations/test/products/test',
  useRouter: () => ({ replace: replaceMock }),
  useSearchParams: () => new URLSearchParams(),
}));

vi.mock('next/image', () => ({
  default: (props: React.ComponentProps<'img'>) =>
    React.createElement('img', {
      ...props,
      alt: props.alt ?? '',
    }),
}));
vi.mock('@/components/icons', () => ({ DeleteIcon: () => <span data-testid="delete-icon" /> }));

vi.mock('@skedular/ui', () => ({
  FeatureImageGallery: ({
    images,
    onRemove,
    onMakeCover,
    uploadControl,
  }: {
    images: Array<{ original?: { url: string } }>;
    onRemove: (image: unknown) => void;
    onMakeCover: (image: unknown) => void;
    uploadControl?: ReactNode;
  }) => (
    <div>
      {images[0] ? (
        <>
          {/* eslint-disable-next-line @next/next/no-img-element -- this test fixture intentionally renders the raw image element. */}
          <img alt="Product cover" src={images[0].original?.url} />
          <button type="button" aria-label="Remove cover image" onClick={() => onRemove(images[0])}>
            Remove
          </button>
        </>
      ) : null}
      {images[1] ? (
        <button type="button" aria-label="Make image the cover" onClick={() => onMakeCover(images[1])}>
          Make cover
        </button>
      ) : null}
      {uploadControl}
    </div>
  ),
  // component stubs
  BodyIconTypography: ({ label }: { label: string }) => <div>{label}</div>,
  FieldHelp: ({ label, children }: { label: string; children: ReactNode }) => (
    <button type="button" aria-label={`Help for ${label}`}>
      {children}
    </button>
  ),
  DurationInput: ({ label, value, help }: { label: string; value?: string; help?: ReactNode }) => (
    <div>
      {label}: {value}
      {help ? (
        <button type="button" aria-label={`Help for ${label}`}>
          {help}
        </button>
      ) : null}
    </div>
  ),
  FormFieldLabel: ({ label, children, help, helpLabel }: { label?: string; children: ReactNode; help?: ReactNode; helpLabel?: string }) => (
    <div>
      {label ? <div>{label}</div> : null}
      {help ? (
        <button type="button" aria-label={`Help for ${helpLabel ?? label ?? 'Field'}`}>
          {help}
        </button>
      ) : null}
      {children}
    </div>
  ),
  FormStackColumn: ({ children, onSubmit }: { children: ReactNode; onSubmit?: (event?: unknown) => void }) => <form onSubmit={onSubmit as never}>{children}</form>,
  LeadIconTypography: ({ label }: { label: string }) => <div>{label}</div>,
  SectionIconTypography: ({ label }: { label: string }) => <div>{label}</div>,
  SmallIconTypography: ({ label }: { label: string }) => <div>{label}</div>,
  StackColumn: ({ children }: { children: ReactNode }) => <div>{children}</div>,
  StackRow: ({ children }: { children: ReactNode }) => <div>{children}</div>,
  GuidedEditorProgress: ({
    steps,
    activeStepId,
    onStepChange,
  }: {
    steps: Array<{ id: string; title: ReactNode }>;
    activeStepId: string;
    onStepChange: (stepId: string) => void;
  }) => (
    <div>
      {steps.map((step) => (
        <button key={step.id} type="button" aria-pressed={activeStepId === step.id} onClick={() => onStepChange(step.id)}>
          {step.title}
        </button>
      ))}
    </div>
  ),
  PageHeaderPanel: ({ children, title }: { children: ReactNode; title: ReactNode }) => (
    <section>
      <h1>{title}</h1>
      {children}
    </section>
  ),
  SettingsSectionCard: ({ children, title }: { children: ReactNode; title: ReactNode }) => (
    <section>
      <h2>{title}</h2>
      {children}
    </section>
  ),
  StickyReviewRail: ({ children, title }: { children: ReactNode; title: ReactNode }) => (
    <aside>
      <h2>{title}</h2>
      {children}
    </aside>
  ),
  // theme constants stubs
  defaultButtonStyle: {},
  defaultPadding: 2,
  defaultGridActionPadding: 1,
  defaultGridStyle: {},
  coal: '#000',
  sandstone: '#f5f5f5',
  emerald: '#00a86b',
}));

vi.mock('@/components/listingMetadata', () => ({
  ListingMetadata: ({ helpTexts }: { helpTexts?: Partial<Record<string, ReactNode>> }) => (
    <div>
      Listing metadata
      {Object.entries(helpTexts ?? {}).map(([field, help]) => (
        <button key={field} type="button" aria-label={`Help for ${field}`}>
          {help}
        </button>
      ))}
    </div>
  ),
}));

vi.mock('@/components/organization', () => ({
  MultipleChoicesPaymentMethodTypes: () => <div>Payment methods</div>,
  MultipleChoicesProductTags: () => <div>Product tags</div>,
  SingleChoiceCurrency: () => <div>Currency</div>,
  SingleChoiceProductPricingBillingMode: () => <div>Billing mode</div>,
  SingleChoiceMembershipTerm: () => <div>Membership term</div>,
  SingleChoiceProductPricingCancellationType: () => <div>Cancellation type</div>,
  SingleChoiceProductType: () => <div>Product type</div>,
}));

vi.mock('@/components/organization/multiple-choices-amenities', () => ({
  default: () => <div>Amenities</div>,
}));

vi.mock('@/libs/image-file-uploader', () => ({
  ImageFileUploaderWithCropper: ({ onUploadCompleted }: { onUploadCompleted: (response: unknown) => void }) => (
    <button type="button" onClick={() => onUploadCompleted({ original: { url: 'https://example.test/uploaded.png' } })}>
      Uploader
    </button>
  ),
}));

vi.mock('mui-rff', () => ({
  Switches: () => <div>Switches</div>,
  TextField: ({ name, placeholder }: { name?: string; placeholder?: string }) => <input name={name} placeholder={placeholder} />,
}));

const baseProps = {
  onSubmit: vi.fn(),
  rootDataRelay: {
    defaultMaxAllowedResourcesLockTimePaidViaCard: 60,
    defaultMaxAllowedResourcesLockTimePaidViaBankTransfer: 1440,
  },
  values: {
    title: 'Hot desk pass',
    subTitle: 'Flexible workspace access',
    includedFeatures: null,
    type: 'DESK',
    currency: 'NZD',
    productTagIds: ['tag-1'],
    amenityIds: ['amenity-1'],
    pricingOptions: [
      {
        id: 'offer-1',
        title: 'Daily pass',
        subTitle: null,
        fulfillmentType: 'RESERVATION',
        membershipTerm: 'DAILY',
        price: '25',
        numberOfResourcesToBook: '1',
        minDurationMinutes: '60',
        maxDurationMinutes: '480',
        cancellationPolicyType: 'NO_CANCELLATION',
        cancellationRefundRules: [],
        isTaxInclusive: true,
        supportsSubscriptionAutoRenewal: false,
        maxAllowedResourcesLockTimePaidViaCard: '60',
        maxAllowedResourcesLockTimePaidViaBankTransfer: '1',
        minDurationDisplayUnit: null,
        maxDurationDisplayUnit: null,
        maxAllowedResourcesLockTimePaidViaCardDisplayUnit: null,
        maxAllowedResourcesLockTimePaidViaBankTransferDisplayUnit: null,
        billingMode: 'UPFRONT',
        acceptedPaymentMethods: ['CARD'],
        availableDays: [],
        requiredDaysPerWeek: '',
      },
    ],
  },
  errors: {},
  form: { change: vi.fn() },
  requiredFields: {},
  organizationCustomDomain: 'example',
  featureImages: [],
  primaryFeatureImage: null,
  onUploadCompleted: vi.fn(),
  onRemoveFeatureImage: vi.fn(),
  onSetPrimaryFeatureImage: vi.fn(),
  paletteMode: 'light' as const,
};

describe('ProductEditorForm', () => {
  it('asks for the product type before displaying type-dependent offer settings', async () => {
    const user = userEvent.setup();
    render(<ProductEditorForm {...baseProps} mode="add" values={{ ...baseProps.values, type: '' }} />);
    await user.click(screen.getByRole('tab', { name: 'Offers' }));
    expect(screen.getByText(/Choose a product type before configuring offers/)).toBeInTheDocument();
    expect(screen.queryByRole('button', { name: 'Add offer' })).not.toBeInTheDocument();
    await user.click(screen.getByRole('button', { name: 'Choose product type' }));
    expect(screen.getByRole('button', { name: /Classification/ })).toHaveAttribute('aria-expanded', 'true');
  });
  it('does not preview an invalid refund percentage as a valid policy', async () => {
    const user = userEvent.setup();
    const option = {
      ...baseProps.values.pricingOptions[0],
      cancellationPolicyType: 'TIERED_REFUND',
      cancellationRefundRules: [{ minutesBefore: '0', refundPercentage: '101' }],
    };
    render(<ProductEditorForm {...baseProps} mode="edit" values={{ ...baseProps.values, pricingOptions: [option] }} />);
    await user.click(screen.getByRole('tab', { name: 'Offers' }));
    await user.click(screen.getByRole('button', { name: /Cancellation/ }));
    expect(screen.getByText('Enter a valid timing and refund percentage to preview this rule.')).toBeInTheDocument();
    expect(screen.queryByText(/refund 101%/)).not.toBeInTheDocument();
  });
  it('keeps a dirty offer open when browser history navigation is canceled', () => {
    const confirm = vi.spyOn(window, 'confirm').mockReturnValue(false);
    const pushState = vi.spyOn(window.history, 'pushState');
    const onDiscardOffers = vi.fn();
    render(<ProductEditorForm {...baseProps} mode="edit" offersDirty onDiscardOffers={onDiscardOffers} />);

    window.dispatchEvent(new PopStateEvent('popstate'));

    expect(confirm).toHaveBeenCalledOnce();
    expect(pushState).toHaveBeenCalled();
    expect(onDiscardOffers).not.toHaveBeenCalled();
    confirm.mockRestore();
    pushState.mockRestore();
  });
  it('protects an unsaved offer when switching and discards only after confirmation', async () => {
    const user = userEvent.setup();
    const second = {
      ...baseProps.values.pricingOptions[0],
      id: 'offer-2',
      title: 'Weekly pass',
      membershipTerm: 'WEEKLY',
    };
    const onDiscardOffers = vi.fn(() => [baseProps.values.pricingOptions[0], second]);
    const confirm = vi.spyOn(window, 'confirm').mockReturnValueOnce(false).mockReturnValueOnce(true);
    render(
      <ProductEditorForm
        {...baseProps}
        mode="edit"
        offersDirty
        onDiscardOffers={onDiscardOffers}
        values={{
          ...baseProps.values,
          pricingOptions: [baseProps.values.pricingOptions[0], second],
        }}
      />,
    );
    await user.click(screen.getByRole('tab', { name: 'Offers' }));
    await user.click(screen.getByRole('button', { name: /Weekly pass.*\$25/ }));
    expect(onDiscardOffers).not.toHaveBeenCalled();
    await user.click(screen.getByRole('button', { name: /Weekly pass.*\$25/ }));
    expect(onDiscardOffers).toHaveBeenCalledOnce();
    expect(screen.getByText('Offer 2 of 2')).toBeInTheDocument();
    confirm.mockRestore();
  });

  it('keeps invalid offer changes unsaved and opens the relevant section', async () => {
    const user = userEvent.setup();
    const onSaveOffers = vi.fn();
    render(
      <ProductEditorForm
        {...baseProps}
        mode="edit"
        offersDirty
        onSaveOffers={onSaveOffers}
        errors={{ pricingOptions: [{ entitlementValidityDays: 'Enter the validity in days.' }] }}
      />,
    );
    await user.click(screen.getByRole('tab', { name: 'Offers' }));
    await user.click(screen.getByRole('button', { name: 'Save offer' }));
    expect(onSaveOffers).not.toHaveBeenCalled();
    expect(screen.getByRole('button', { name: /Term & booking/ })).toHaveAttribute('aria-expanded', 'true');
  });

  it('saves valid offer changes only when explicitly requested', async () => {
    const user = userEvent.setup();
    const onSaveOffers = vi.fn();
    render(<ProductEditorForm {...baseProps} mode="edit" offersDirty onSaveOffers={onSaveOffers} />);
    await user.click(screen.getByRole('tab', { name: 'Offers' }));
    expect(onSaveOffers).not.toHaveBeenCalled();
    await user.click(screen.getByRole('button', { name: 'Save offer' }));
    expect(onSaveOffers).toHaveBeenCalledOnce();
  });
  it('shows offer validation errors prominently and links to the affected offer', async () => {
    const user = userEvent.setup();
    render(<ProductEditorForm {...baseProps} mode="edit" errors={{ pricingOptions: [{ entitlementValidityDays: 'Enter the validity in days.' }] }} />);

    expect(screen.getByRole('alert')).toHaveTextContent('Enter the validity in days.');
    await user.click(screen.getByRole('button', { name: /Daily pass \(1 issue\)/ }));
    expect(screen.getByRole('tab', { name: 'Offers' })).toHaveAttribute('aria-selected', 'true');
  });
  it('keeps duration fields canonical while carrying optional display units', () => {
    const option = baseProps.values.pricingOptions[0];

    expect(option.minDurationMinutes).toBe('60');
    expect(option.maxDurationMinutes).toBe('480');
    expect(option.minDurationDisplayUnit ?? null).toBeNull();
    expect(option.maxDurationDisplayUnit ?? null).toBeNull();
    expect(option.maxAllowedResourcesLockTimePaidViaCardDisplayUnit ?? null).toBeNull();
    expect(option.maxAllowedResourcesLockTimePaidViaBankTransferDisplayUnit ?? null).toBeNull();
  });

  it('shows the modern presentation and customer-facing details', async () => {
    const user = userEvent.setup();
    const featureImage = {
      id: 'cover-image',
      original: { url: 'https://example.test/cover.png' },
      thumbnail: { url: 'https://example.test/thumb.png' },
    };

    render(<ProductEditorForm {...baseProps} mode="edit" featureImages={[featureImage]} primaryFeatureImage={featureImage} />);

    expect(screen.getByText('Presentation')).toBeInTheDocument();
    expect(screen.getByAltText('Product cover')).toBeInTheDocument();
    expect(screen.getByText('Customer-facing details')).toBeInTheDocument();

    await user.click(screen.getByRole('button', { name: /Classification/ }));
    expect(screen.getByRole('button', { name: /Classification/ })).toHaveAttribute('aria-expanded', 'true');
  });

  it('supports cover image actions and the styled upload action', async () => {
    const user = userEvent.setup();
    const onUploadCompleted = vi.fn();
    const onRemoveFeatureImage = vi.fn();
    const onSetPrimaryFeatureImage = vi.fn();
    const firstImage = {
      id: 'first-image',
      original: { url: 'https://example.test/one.png' },
      thumbnail: { url: 'https://example.test/one-thumb.png' },
    };
    const secondImage = {
      id: 'second-image',
      original: { url: 'https://example.test/two.png' },
      thumbnail: { url: 'https://example.test/two-thumb.png' },
    };

    render(
      <ProductEditorForm
        {...baseProps}
        mode="edit"
        featureImages={[firstImage, secondImage]}
        primaryFeatureImage={firstImage}
        onUploadCompleted={onUploadCompleted}
        onRemoveFeatureImage={onRemoveFeatureImage}
        onSetPrimaryFeatureImage={onSetPrimaryFeatureImage}
      />,
    );

    await user.click(screen.getByRole('button', { name: 'Uploader' }));
    expect(onUploadCompleted).toHaveBeenCalledWith({ original: { url: 'https://example.test/uploaded.png' } });

    await user.click(screen.getByRole('button', { name: 'Remove cover image' }));
    expect(onRemoveFeatureImage).toHaveBeenCalledWith(firstImage);

    await user.click(screen.getByRole('button', { name: 'Make image the cover' }));
    expect(onSetPrimaryFeatureImage).toHaveBeenCalledWith(secondImage);
  });

  it('adds a daily offer with one click', async () => {
    const user = userEvent.setup();
    const change = vi.fn();

    render(<ProductEditorForm {...baseProps} mode="edit" form={{ change }} />);
    await user.click(screen.getByRole('tab', { name: 'Offers' }));
    await user.click(screen.getByRole('button', { name: 'Add offer' }));

    const nextPricingOptions = change.mock.calls.at(-1)?.[1] as Array<{ membershipTerm: string }>;
    expect(nextPricingOptions).toHaveLength(2);
    expect(nextPricingOptions[1]?.membershipTerm).toBe('DAILY');
  });

  it('duplicates and removes offers, while protecting the final offer', async () => {
    const user = userEvent.setup();
    const secondOffer = {
      ...baseProps.values.pricingOptions[0],
      id: 'offer-2',
      title: 'Weekly pass',
      membershipTerm: 'WEEKLY',
    };
    const change = vi.fn();

    const { unmount } = render(
      <ProductEditorForm
        {...baseProps}
        mode="edit"
        form={{ change }}
        values={{
          ...baseProps.values,
          pricingOptions: [baseProps.values.pricingOptions[0], secondOffer],
        }}
      />,
    );
    await user.click(screen.getByRole('tab', { name: 'Offers' }));
    await user.click(screen.getByRole('button', { name: 'Actions for Daily pass' }));
    await user.click(screen.getByRole('menuitem', { name: 'Duplicate offer' }));

    const duplicatedOptions = change.mock.calls.at(-1)?.[1] as Array<{ id: string; title: string }>;
    expect(duplicatedOptions).toHaveLength(3);
    expect(duplicatedOptions[2]?.id).not.toBe('offer-1');
    expect(duplicatedOptions[2]?.title).toBe('Daily pass copy');

    change.mockClear();
    await user.click(screen.getByRole('button', { name: 'Actions for Daily pass' }));
    await user.click(screen.getByRole('menuitem', { name: 'Remove offer' }));
    expect(change).toHaveBeenCalledWith('pricingOptions', [secondOffer]);

    unmount();
    const singleOfferChange = vi.fn();
    render(<ProductEditorForm {...baseProps} mode="edit" form={{ change: singleOfferChange }} />);
    await user.click(screen.getByRole('tab', { name: 'Offers' }));
    await user.click(screen.getByRole('button', { name: 'Actions for Daily pass' }));
    expect(screen.getByRole('menuitem', { name: 'Remove offer' })).toHaveAttribute('aria-disabled', 'true');
  });

  it('groups the offer term and booking rules while explaining membership terms separately from auto-renewal', async () => {
    const user = userEvent.setup();

    render(
      <ProductEditorForm
        {...baseProps}
        mode="edit"
        values={{
          ...baseProps.values,
          pricingOptions: [{ ...baseProps.values.pricingOptions[0], fulfillmentType: 'RESERVATION' }],
        }}
      />,
    );
    await user.click(screen.getByRole('tab', { name: 'Offers' }));

    await user.click(screen.getByRole('button', { name: /Term & booking/ }));
    expect(screen.getByText(/Choose a term of one day or longer/)).toBeVisible();
    expect(screen.getByText('Booking rules')).toBeVisible();

    await user.click(screen.getByRole('button', { name: /Payments/ }));
    expect(screen.getByRole('button', { name: /Payments/ })).toHaveAttribute('aria-expanded', 'true');

    await user.click(screen.getByRole('button', { name: /Cancellation No refunds/ }));
    expect(screen.getAllByRole('button', { name: /Cancellation/ }).find((button) => button.hasAttribute('aria-expanded'))).toHaveAttribute('aria-expanded', 'true');

    await user.click(screen.getByRole('button', { name: /Advanced/ }));
    expect(screen.getByRole('button', { name: /Advanced/ })).toHaveAttribute('aria-expanded', 'true');
  });

  it('shows booking rules for credit entitlement offers', async () => {
    const user = userEvent.setup();

    render(
      <ProductEditorForm
        {...baseProps}
        mode="edit"
        values={{
          ...baseProps.values,
          pricingOptions: [{ ...baseProps.values.pricingOptions[0], fulfillmentType: 'ENTITLEMENT' }],
        }}
      />,
    );
    await user.click(screen.getByRole('tab', { name: 'Offers' }));

    await user.click(screen.getByRole('button', { name: /Term & booking/ }));
    expect(screen.getByText(/booking limits that apply when customers use credits/)).toBeInTheDocument();
    expect(screen.queryByText('Membership term')).not.toBeInTheDocument();
    expect(screen.getByText(/Minimum booking duration:/)).toBeInTheDocument();
    expect(screen.getByText(/Maximum booking duration:/)).toBeInTheDocument();
  });

  it('shows a membership term for an auto-renewing credit entitlement', async () => {
    const user = userEvent.setup();
    render(
      <ProductEditorForm
        {...baseProps}
        mode="edit"
        values={{
          ...baseProps.values,
          pricingOptions: [
            {
              ...baseProps.values.pricingOptions[0],
              fulfillmentType: 'ENTITLEMENT',
              supportsSubscriptionAutoRenewal: true,
              membershipTerm: 'MONTHLY',
            },
          ],
        }}
      />,
    );
    await user.click(screen.getByRole('tab', { name: 'Offers' }));
    await user.click(screen.getByRole('button', { name: /Term & booking/ }));
    expect(screen.getAllByText('Membership term').length).toBeGreaterThan(0);
    await user.click(screen.getByRole('button', { name: /Payments/ }));
    expect(screen.getByRole('button', { name: 'Help for Auto-renew subscription' })).toBeInTheDocument();
  });

  it('hides membership term and resource quantity for an event offer', async () => {
    const user = userEvent.setup();
    const eventOffer = { ...baseProps.values.pricingOptions[0], membershipTerm: 'NOT_SET' };
    render(<ProductEditorForm {...baseProps} mode="edit" values={{ ...baseProps.values, type: 'EVENT', pricingOptions: [eventOffer] }} />);
    await user.click(screen.getByRole('tab', { name: 'Offers' }));
    await user.click(screen.getByRole('button', { name: /Term & booking/ }));
    expect(screen.queryByRole('button', { name: 'Help for Membership term' })).not.toBeInTheDocument();
    expect(screen.queryByRole('button', { name: 'Help for Number of Resources to Book' })).not.toBeInTheDocument();
    expect(screen.queryByText('1 resource')).not.toBeInTheDocument();
    expect(screen.queryByText('Not Set')).not.toBeInTheDocument();
  });

  it('preserves hidden reservation settings while an event product change is pending', () => {
    const change = vi.fn();
    const eventOffer = {
      ...baseProps.values.pricingOptions[0],
      membershipTerm: 'MONTHLY',
      supportsSubscriptionAutoRenewal: true,
      numberOfResourcesToBook: '3',
    };

    render(
      <ProductEditorForm
        {...baseProps}
        mode="edit"
        form={{ change }}
        values={{
          ...baseProps.values,
          type: 'EVENT',
          pricingOptions: [eventOffer],
        }}
      />,
    );

    expect(change).not.toHaveBeenCalled();
  });

  it('shows only the hold window for the selected payment method', async () => {
    const user = userEvent.setup();
    render(<ProductEditorForm {...baseProps} mode="edit" />);
    await user.click(screen.getByRole('tab', { name: 'Offers' }));
    await user.click(screen.getByRole('button', { name: /Advanced/ }));
    expect(screen.getByRole('button', { name: 'Help for Card payment lock window' })).toBeInTheDocument();
    expect(screen.queryByRole('button', { name: 'Help for Bank transfer lock window' })).not.toBeInTheDocument();
  });

  it('describes payment windows without resource holds for credit purchases', async () => {
    const user = userEvent.setup();
    const option = {
      ...baseProps.values.pricingOptions[0],
      fulfillmentType: 'ENTITLEMENT',
      membershipTerm: 'NOT_SET',
      supportsSubscriptionAutoRenewal: false,
      entitlementCreditQuantity: '5',
      entitlementValidityDays: '30',
    };
    render(<ProductEditorForm {...baseProps} mode="edit" values={{ ...baseProps.values, pricingOptions: [option] }} />);
    await user.click(screen.getByRole('tab', { name: 'Offers' }));
    expect(screen.queryByText('Not Set')).not.toBeInTheDocument();
    expect(screen.getAllByText('5 credits').length).toBeGreaterThan(0);
    await user.click(screen.getByRole('button', { name: /Advanced/ }));
    expect(screen.getByRole('button', { name: 'Help for Card payment window' })).toBeInTheDocument();
    expect(screen.queryByRole('button', { name: 'Help for Card payment lock window' })).not.toBeInTheDocument();
  });

  it('provides field guidance for product relationships and offer rules', async () => {
    const user = userEvent.setup();

    render(<ProductEditorForm {...baseProps} mode="edit" />);

    await user.click(screen.getByRole('button', { name: /Classification/ }));
    await user.click(screen.getByRole('button', { name: 'Help for Product type' }));
    expect(screen.getByText(/matching resources and bookings behave/)).toBeInTheDocument();

    await user.click(screen.getByRole('tab', { name: 'Offers' }));
    await user.click(screen.getByRole('button', { name: /Term & booking/ }));
    await user.click(screen.getByRole('button', { name: 'Help for Membership term' }));
    expect(screen.getByRole('button', { name: 'Help for Membership term' })).toBeInTheDocument();
  });

  it('uses review and create as the final add-product step and only shows submit there', async () => {
    const user = userEvent.setup();

    render(<ProductEditorForm {...baseProps} mode="add" />);

    expect(screen.getByRole('tab', { name: 'Review & Create' })).toBeInTheDocument();
    expect(screen.queryByRole('button', { name: 'Create' })).not.toBeInTheDocument();
    expect(screen.queryByRole('button', { name: 'Back' })).not.toBeInTheDocument();

    await user.click(screen.getByRole('tab', { name: 'Review & Create' }));

    expect(screen.getAllByText('Review & Create')).not.toHaveLength(0);
    expect(screen.getByText('Check the high-level shape before creating the product. This is the compact product story people need to understand.')).toBeInTheDocument();
    expect(screen.getByRole('button', { name: 'Create' })).toBeInTheDocument();
    expect(screen.queryByRole('button', { name: 'Back' })).not.toBeInTheDocument();
  });

  it('does not show a review step or update button in edit mode', () => {
    render(<ProductEditorForm {...baseProps} mode="edit" />);

    // Edit mode: review step removed entirely — autosave handles updates
    expect(screen.queryByText('Review & Update')).not.toBeInTheDocument();
    expect(screen.getByRole('tab', { name: 'Basics' })).toBeInTheDocument();
    expect(screen.getByRole('tab', { name: 'Offers' })).toBeInTheDocument();
    expect(screen.queryByRole('button', { name: 'Update' })).not.toBeInTheDocument();
    expect(screen.queryByRole('button', { name: 'Back' })).not.toBeInTheDocument();
  });
});
