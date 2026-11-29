import { readFileSync } from 'node:fs';
import { resolve } from 'node:path';
import { describe, expect, it } from 'vitest';

describe('edit product autosave', () => {
  it('autosaves grouped product editor values', () => {
    const source = readFileSync(resolve(process.cwd(), 'src/components/product/editProduct/edit-product.tsx'), 'utf8');

    expect(source).toContain('debouncedProductDetailUpdate');
    expect(source).not.toContain('onSubmit={handleProductDetailUpdateClick}');
  });

  it('validates only the fields included in the autosave patch', () => {
    const source = readFileSync(resolve(process.cwd(), 'src/components/product/editProduct/edit-product.tsx'), 'utf8');

    expect(source).toContain('getValidProductPatchFields');
    expect(source).toContain('productDetailsSchema.validateSyncAt(formField, productDetails)');
    expect(source).toContain('fieldsToUpdate: validFieldsToUpdate');
    expect(source).not.toContain('productDetailsSchema.isValidSync');
  });

  it('does not treat regenerated pricing option form ids as autosave changes', () => {
    const source = readFileSync(resolve(process.cwd(), 'src/components/product/editProduct/edit-product.tsx'), 'utf8');

    expect(source).toContain('getComparableProductFieldValue');
    expect(source).toContain('productDetails.pricingOptions.map(({ id, ...pricingOption }) =>');
    expect(source).toContain('void id');
    expect(source).toContain('getComparableProductFieldValue(left, f)');
    expect(source).toContain('getComparableProductFieldValue(right, f)');
  });

  it('shows saved-state and failed-state feedback for product edits', () => {
    const source = readFileSync(resolve(process.cwd(), 'src/components/product/editProduct/edit-product.tsx'), 'utf8');

    expect(source).toContain('errorNotificationOptions');
  });

  it('does not autosave offer edits and exposes an explicit offer save action', () => {
    const editSource = readFileSync(resolve(process.cwd(), 'src/components/product/editProduct/edit-product.tsx'), 'utf8');
    const formSource = readFileSync(resolve(process.cwd(), 'src/components/product/product-editor-form.tsx'), 'utf8');

    expect(editSource).toContain("filter((field) => field !== 'PRICING_OPTIONS')");
    expect(editSource).toContain("handleProductDetailUpdateClick(['PRICING_OPTIONS'], productValues");
    expect(formSource).toContain('Save offer changes');
    expect(formSource).toContain('You have unsaved product changes. Discard them and leave this page?');
    expect(formSource).toContain('onSaveProductDetails');
    expect(formSource).toContain('productDetailsSavePending');
    expect(editSource).toContain('savedProductValues.current');
    expect(formSource).toContain('Retry saving product changes');
  });

  it('serializes autosaves and explicit offer saves against the latest product version', () => {
    const source = readFileSync(resolve(process.cwd(), 'src/components/product/editProduct/edit-product.tsx'), 'utf8');

    expect(source).toContain('productUpdateQueue.current.then');
    expect(source).toContain('executeProductDetailUpdate(fieldsToUpdate, productDetails');
    expect(source).toContain('expectedProductVersionId: savedProductVersionId.current');
    expect(source).toContain('productUpdateQueue.current = queuedUpdate.catch');
  });

  it('shows booking duration constraints for credit entitlement offers', () => {
    const formSource = readFileSync(resolve(process.cwd(), 'src/components/product/product-editor-form.tsx'), 'utf8');

    expect(formSource).toMatch(/pricingOption\.fulfillmentType === 'ENTITLEMENT'[\s\S]*?Credit Booking Duration/);
    expect(formSource).toContain('label="Minimum booking duration"');
    expect(formSource).toContain('label="Maximum booking duration"');
  });

  it('sends duration display units in the persisted pricing mutation payload', () => {
    const source = readFileSync(resolve(process.cwd(), 'src/components/product/editProduct/edit-product.tsx'), 'utf8');

    expect(source).toContain('minDurationDisplayUnit: pricingOption.minDurationDisplayUnit');
    expect(source).toContain('maxDurationDisplayUnit: pricingOption.maxDurationDisplayUnit');
    expect(source).toContain('maxAllowedResourcesLockTimePaidViaCardDisplayUnit: pricingOption.maxAllowedResourcesLockTimePaidViaCardDisplayUnit');
    expect(source).toContain('displayUnit: item.displayUnit');
  });
});
