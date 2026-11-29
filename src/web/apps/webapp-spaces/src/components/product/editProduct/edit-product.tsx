import { FileUploadResponse } from '@/clients/openapi/skedular/v1/core/core/fetch';
import { errorNotificationOptions, NotificationContent } from '@/components/notification';
import ProductEditorForm from '@/components/product/product-editor-form';
import { productSchema, toRequiredDaysPerWeekInput } from '@/components/product/product-editor-shared';
import type { editProduct_query$key } from '@/queries/__generated__/editProduct_query.graphql';
import type {
  Currency,
  editProduct_updateProductMutation,
  MembershipTerm,
  PaymentMethod,
  ProductPatchField,
  ProductType,
} from '@/queries/__generated__/editProduct_updateProductMutation.graphql';
import Box from '@mui/material/Box';
import { getRelayErrorMessage, keyboardTextFieldDebounceTimeout, PaletteModeContext } from '@skedular/shared';
import { makeRequired, makeValidateSync } from 'mui-rff';
import { memo, useContext, useMemo, useRef, useState } from 'react';
import { Form } from 'react-final-form';
import { graphql, useFragment, useMutation } from 'react-relay';
import { toast } from 'react-toastify';
import { useDebounceCallback } from 'usehooks-ts';
import { v7 as uuid } from 'uuid';

type Props = {
  rootDataRelay: editProduct_query$key;
  onReloadRequired?: () => void;
  organizationCustomDomain: string;
};

type ProductDetails = {
  title: string | null;
  subTitle: string | null;
  includedFeatures: string | null;
  type: string;
  currency: string;
  productTagIds: string[];
  amenityIds: string[];
  pricingOptions: PricingOptionForm[];
};

type PricingOptionForm = {
  id: string;
  title: string | null;
  subTitle: string | null;
  membershipTerm: string;
  price: string;
  numberOfResourcesToBook: string;
  minDurationMinutes: string;
  maxDurationMinutes: string;
  cancellationPolicyType: string;
  cancellationRefundRules: CancellationRefundRuleForm[];
  isTaxInclusive: boolean;
  supportsSubscriptionAutoRenewal: boolean;
  maxAllowedResourcesLockTimePaidViaCard: string;
  maxAllowedResourcesLockTimePaidViaBankTransfer: string;
  billingMode: string;
  acceptedPaymentMethods: string[];
  availableDays: string[];
  requiredDaysPerWeek: string;
  fulfillmentType: string;
  entitlementCreditQuantity: string;
  entitlementValidityDays: string;
  minDurationDisplayUnit?: string | null;
  maxDurationDisplayUnit?: string | null;
  maxAllowedResourcesLockTimePaidViaCardDisplayUnit?: string | null;
  maxAllowedResourcesLockTimePaidViaBankTransferDisplayUnit?: string | null;
};

type CancellationRefundRuleForm = {
  minutesBefore: string;
  refundPercentage: string;
  displayUnit?: string | null;
};
const productAutosaveDebounceTimeout = 1000;

const productFieldGroups: ReadonlyArray<[ProductPatchField, ReadonlyArray<keyof ProductDetails>]> = [
  ['LISTING_METADATA', ['title', 'subTitle', 'includedFeatures']],
  ['TYPE', ['type']],
  ['CURRENCY', ['currency']],
  ['TAGS', ['productTagIds', 'amenityIds']],
  ['PRICING_OPTIONS', ['pricingOptions']],
];

const getComparableProductFieldValue = (productDetails: ProductDetails, field: keyof ProductDetails) => {
  if (field === 'pricingOptions') {
    return productDetails.pricingOptions.map(({ id, ...pricingOption }) => {
      void id;

      return pricingOption;
    });
  }

  return productDetails[field];
};

const getChangedProductFields = (
  left: ProductDetails | null,
  right: ProductDetails,
  leftFeatureImages: FileUploadResponse[],
  rightFeatureImages: FileUploadResponse[],
): ProductPatchField[] => {
  if (!left) return [];
  const changed: ProductPatchField[] = [];
  for (const [patchField, formFields] of productFieldGroups) {
    if (formFields.some((f) => JSON.stringify(getComparableProductFieldValue(left, f)) !== JSON.stringify(getComparableProductFieldValue(right, f)))) {
      changed.push(patchField);
    }
  }
  if (JSON.stringify(leftFeatureImages) !== JSON.stringify(rightFeatureImages)) changed.push('FEATURE_IMAGES');
  return changed;
};

const getValidProductPatchFields = (
  productDetailsSchema: ReturnType<typeof productSchema>,
  fieldsToUpdate: ProductPatchField[],
  productDetails: ProductDetails,
): ProductPatchField[] =>
  fieldsToUpdate.filter((patchField) => {
    if (patchField === 'FEATURE_IMAGES') {
      return true;
    }

    const formFields = productFieldGroups.find(([field]) => field === patchField)?.[1] ?? [];

    try {
      for (const formField of formFields) {
        productDetailsSchema.validateSyncAt(formField, productDetails);
      }

      return true;
    } catch {
      return false;
    }
  });

const createCancellationRefundRule = (refundPercentage = '100'): CancellationRefundRuleForm => ({
  minutesBefore: '',
  refundPercentage,
  displayUnit: null,
});

const normalizeCancellationRefundRules = (
  cancellationPolicyType: string,
  cancellationRefundRules:
    | readonly {
        readonly minutesBefore: string | number;
        readonly refundPercentage: string | number;
        readonly displayUnit?: string | null;
      }[]
    | CancellationRefundRuleForm[]
    | null
    | undefined,
): CancellationRefundRuleForm[] => {
  const rules = (cancellationRefundRules ?? []).map((rule) => ({
    minutesBefore: rule.minutesBefore.toString(),
    refundPercentage: rule.refundPercentage.toString(),
    displayUnit: rule.displayUnit ?? null,
  }));

  if (cancellationPolicyType === 'NO_CANCELLATION') {
    return [];
  }

  if (cancellationPolicyType === 'FULL_REFUND_BEFORE_CUTOFF') {
    return [
      {
        minutesBefore: rules[0]?.minutesBefore?.toString() ?? '',
        refundPercentage: '100',
        displayUnit: rules[0]?.displayUnit ?? null,
      },
    ];
  }

  if (cancellationPolicyType === 'TIERED_REFUND') {
    return rules.length > 0 ? rules : [createCancellationRefundRule('100')];
  }

  return rules;
};

const createPricingOption = (defaultMaxAllowedResourcesLockTimePaidViaCard: number, defaultMaxAllowedResourcesLockTimePaidViaBankTransfer: number): PricingOptionForm => ({
  id: uuid(),
  title: null,
  subTitle: null,
  membershipTerm: 'DAILY',
  price: '',
  numberOfResourcesToBook: '1',
  minDurationMinutes: '',
  maxDurationMinutes: '',
  cancellationPolicyType: 'NO_CANCELLATION',
  cancellationRefundRules: [],
  isTaxInclusive: true,
  supportsSubscriptionAutoRenewal: false,
  maxAllowedResourcesLockTimePaidViaCard: defaultMaxAllowedResourcesLockTimePaidViaCard.toString(),
  maxAllowedResourcesLockTimePaidViaBankTransfer: defaultMaxAllowedResourcesLockTimePaidViaBankTransfer.toString(),
  billingMode: 'NOT_SET',
  acceptedPaymentMethods: [],
  availableDays: [],
  requiredDaysPerWeek: '',
  fulfillmentType: 'RESERVATION',
  entitlementCreditQuantity: '',
  entitlementValidityDays: '',
});

const isEventType = (type?: string | null) => type === 'EVENT';

const EditProduct = ({ rootDataRelay, onReloadRequired, organizationCustomDomain }: Props) => {
  const rootData = useFragment<editProduct_query$key>(
    graphql`
      fragment editProduct_query on Query {
        product(id: $productId) {
          id
          latestProductVersionId
          inactive
          listingMetadata {
            title
            subTitle
            includedFeatures
          }
          type {
            type
            name
          }
          currency {
            type
            name
          }
          productTags {
            id
            name
            color
          }
          amenities {
            id
            name
            color
          }
          featureImages {
            original {
              url
              height
              width
            }
            thumbnail {
              url
              height
              width
            }
          }
          pricingOptions {
            id
            index
            listingMetadata {
              title
              subTitle
            }
            supportsSubscriptionAutoRenewal
            membershipTerm
            price
            availableDays
            requiredDaysPerWeek
            numberOfResourcesToBook
            minDurationMinutes
            minDurationDisplayUnit
            maxDurationMinutes
            maxDurationDisplayUnit
            cancellationPolicyType
            cancellationRefundRules {
              minutesBefore
              displayUnit
              refundPercentage
            }
            isTaxInclusive
            maxAllowedResourcesLockTimePaidViaCard
            maxAllowedResourcesLockTimePaidViaCardDisplayUnit
            maxAllowedResourcesLockTimePaidViaBankTransfer
            maxAllowedResourcesLockTimePaidViaBankTransferDisplayUnit
            billingMode
            acceptedPaymentMethods
            fulfillmentType
            entitlementCreditQuantity
            entitlementValidityDays
          }
        }
        membershipTerms {
          type
          name
        }
        ...singleChoiceProductPricingBillingMode_query
        currencies {
          type
          name
        }
        bookingSlotSizeInMinutes
        defaultMaxAllowedResourcesLockTimePaidViaCard
        defaultMaxAllowedResourcesLockTimePaidViaBankTransfer
        durationDisplayUnits {
          type
          name
        }
        ...multipleChoicesProductTags_query
        ...singleChoiceCurrency_query
        ...multipleChoicesPaymentMethodTypes_query
        ...singleChoiceMembershipTerm_query
        ...singleChoiceProductPricingCancellationType_query
        ...multipleChoicesAmenities_query
        ...singleChoiceProductType_query
      }
    `,
    rootDataRelay,
  );

  const [commitUpdateProduct] = useMutation<editProduct_updateProductMutation>(graphql`
    mutation editProduct_updateProductMutation($input: UpdateProductInput!) @raw_response_type {
      updateProduct(input: $input) {
        product {
          id
          latestProductVersionId
          inactive
          listingMetadata {
            title
            subTitle
            includedFeatures
          }
          type {
            type
            name
          }
          currency {
            type
            name
          }
          productTags {
            id
            name
            color
          }
          amenities {
            id
            name
            color
          }
          featureImages {
            original {
              url
              height
              width
            }
            thumbnail {
              url
              height
              width
            }
          }
          pricingOptions {
            id
            index
            listingMetadata {
              title
              subTitle
            }
            supportsSubscriptionAutoRenewal
            membershipTerm
            price
            availableDays
            requiredDaysPerWeek
            numberOfResourcesToBook
            minDurationMinutes
            minDurationDisplayUnit
            maxDurationMinutes
            maxDurationDisplayUnit
            cancellationPolicyType
            cancellationRefundRules {
              minutesBefore
              displayUnit
              refundPercentage
            }
            isTaxInclusive
            maxAllowedResourcesLockTimePaidViaCard
            maxAllowedResourcesLockTimePaidViaCardDisplayUnit
            maxAllowedResourcesLockTimePaidViaBankTransfer
            maxAllowedResourcesLockTimePaidViaBankTransferDisplayUnit
            acceptedPaymentMethods
          }
        }
      }
    }
  `);

  const paletteMode = useContext(PaletteModeContext);
  const themedToast = paletteMode === 'dark' ? toast.dark : toast;
  const productDetailsSchema = productSchema();
  const validateProductDetails = (values: ProductDetails) => makeValidateSync(productSchema(isEventType(values.type)))(values);
  const requiredFields = makeRequired(productDetailsSchema);

  const [title, setTitle] = useState<string | null>(rootData.product?.listingMetadata.title ?? null);
  const debounceSetTitle = useDebounceCallback(setTitle, keyboardTextFieldDebounceTimeout);
  const [subTitle, setSubTitle] = useState<string | null>(rootData.product?.listingMetadata.subTitle ?? null);
  const debounceSetSubTitle = useDebounceCallback(setSubTitle, keyboardTextFieldDebounceTimeout);
  const [includedFeatures, setIncludedFeatures] = useState<string | null>(rootData.product?.listingMetadata.includedFeatures?.join('\n') ?? null);
  const debounceSetIncludedFeatures = useDebounceCallback(setIncludedFeatures, keyboardTextFieldDebounceTimeout);

  const [type, setType] = useState(rootData.product ? rootData.product.type.type : '');
  const debounceSetType = useDebounceCallback(setType, keyboardTextFieldDebounceTimeout);
  const [currency, setCurrency] = useState(rootData.product ? rootData.product.currency.type : '');
  const debounceSetCurrency = useDebounceCallback(setCurrency, keyboardTextFieldDebounceTimeout);

  const [productTagIds, setProductTagIds] = useState<string[]>(rootData.product ? rootData.product.productTags.map(({ id }) => id) : []);
  const debounceSetProductTagIds = useDebounceCallback(setProductTagIds, keyboardTextFieldDebounceTimeout);

  const [amenityIds, setAmenityIds] = useState<string[]>(rootData.product?.amenities.map((item) => item.id) ?? []);
  const debounceSetAmenityIds = useDebounceCallback(setAmenityIds, keyboardTextFieldDebounceTimeout);

  const [featureImages, setFeatureImages] = useState<FileUploadResponse[]>(
    rootData.product
      ? rootData.product.featureImages
          .filter((item) => !!item.original)
          .map((item) => ({
            id: '',
            original: {
              url: item.original!.url,
              height: item.original!.height,
              width: item.original!.width,
            },
            thumbnail: item.thumbnail
              ? {
                  url: item.thumbnail.url,
                  height: item.thumbnail.height,
                  width: item.thumbnail.width,
                }
              : null,
          }))
      : [],
  );
  const [primaryFeatureImage, setPrimaryFeatureImage] = useState<FileUploadResponse | null>(featureImages[0] ?? null);
  const initialProductValues = useMemo<ProductDetails | null>(
    () =>
      rootData.product
        ? {
            title,
            subTitle,
            includedFeatures,
            type,
            currency,
            productTagIds,
            amenityIds,
            pricingOptions:
              rootData.product.pricingOptions.length > 0
                ? rootData.product.pricingOptions.map((pricingOption) => ({
                    id: pricingOption.id,
                    title: pricingOption.listingMetadata.title ?? null,
                    subTitle: pricingOption.listingMetadata.subTitle ?? null,
                    membershipTerm: pricingOption.membershipTerm,
                    price: pricingOption.price.toString(),
                    fulfillmentType:
                      (
                        pricingOption as unknown as {
                          fulfillmentType?: string;
                        }
                      ).fulfillmentType ?? 'RESERVATION',
                    entitlementCreditQuantity:
                      (
                        pricingOption as unknown as {
                          entitlementCreditQuantity?: number;
                        }
                      ).entitlementCreditQuantity?.toString() ?? '',
                    entitlementValidityDays:
                      (
                        pricingOption as unknown as {
                          entitlementValidityDays?: number;
                        }
                      ).entitlementValidityDays?.toString() ?? '',
                    supportsSubscriptionAutoRenewal: pricingOption.supportsSubscriptionAutoRenewal,
                    numberOfResourcesToBook: pricingOption.numberOfResourcesToBook.toString(),
                    minDurationMinutes: pricingOption.minDurationMinutes ? pricingOption.minDurationMinutes.toString() : '',
                    minDurationDisplayUnit: pricingOption.minDurationDisplayUnit ?? null,
                    maxDurationMinutes: pricingOption.maxDurationMinutes ? pricingOption.maxDurationMinutes.toString() : '',
                    maxDurationDisplayUnit: pricingOption.maxDurationDisplayUnit ?? null,
                    cancellationPolicyType: pricingOption.cancellationPolicyType,
                    cancellationRefundRules: normalizeCancellationRefundRules(pricingOption.cancellationPolicyType, pricingOption.cancellationRefundRules).map((item) => ({
                      minutesBefore: item.minutesBefore.toString(),
                      displayUnit: item.displayUnit ?? null,
                      refundPercentage: item.refundPercentage.toString(),
                    })),
                    isTaxInclusive: pricingOption.isTaxInclusive,
                    maxAllowedResourcesLockTimePaidViaCard: pricingOption.maxAllowedResourcesLockTimePaidViaCard.toString(),
                    maxAllowedResourcesLockTimePaidViaCardDisplayUnit: pricingOption.maxAllowedResourcesLockTimePaidViaCardDisplayUnit ?? null,
                    maxAllowedResourcesLockTimePaidViaBankTransfer: pricingOption.maxAllowedResourcesLockTimePaidViaBankTransfer.toString(),
                    maxAllowedResourcesLockTimePaidViaBankTransferDisplayUnit: pricingOption.maxAllowedResourcesLockTimePaidViaBankTransferDisplayUnit ?? null,
                    billingMode: (pricingOption as unknown as { billingMode?: string }).billingMode ?? 'NOT_SET',
                    acceptedPaymentMethods: pricingOption.acceptedPaymentMethods.map((item) => item),
                    availableDays:
                      (
                        pricingOption as unknown as {
                          availableDays?: readonly string[];
                        }
                      ).availableDays?.slice() ?? [],
                    requiredDaysPerWeek: pricingOption.requiredDaysPerWeek?.toString() ?? '',
                  }))
                : [createPricingOption(rootData.defaultMaxAllowedResourcesLockTimePaidViaCard, rootData.defaultMaxAllowedResourcesLockTimePaidViaBankTransfer)],
          }
        : null,
    [
      amenityIds,
      currency,
      includedFeatures,
      productTagIds,
      rootData.defaultMaxAllowedResourcesLockTimePaidViaBankTransfer,
      rootData.defaultMaxAllowedResourcesLockTimePaidViaCard,
      rootData.product,
      subTitle,
      title,
      type,
    ],
  );
  const previousProductValues = useRef<ProductDetails | null>(initialProductValues);
  const previousFeatureImages = useRef<FileUploadResponse[]>(featureImages);
  const savedProductValues = useRef<ProductDetails | null>(initialProductValues ? structuredClone(initialProductValues) : null);
  const savedFeatureImages = useRef(structuredClone(featureImages));
  const savedPrimaryFeatureImage = useRef(primaryFeatureImage);
  const savedOffers = useRef(structuredClone(initialProductValues?.pricingOptions ?? []));
  const savedProductVersionId = useRef(rootData.product?.latestProductVersionId);
  const productUpdateQueue = useRef<Promise<void>>(Promise.resolve());
  const productSaveScheduled = useRef(false);
  const savedProductType = useRef(initialProductValues?.type ?? '');
  const [offerSavePending, setOfferSavePending] = useState(false);
  const [offerSaveError, setOfferSaveError] = useState(false);
  const [, setOfferSaveVersion] = useState(0);
  const [productSavePendingCount, setProductSavePendingCount] = useState(0);
  const [productSaveError, setProductSaveError] = useState(false);
  const [, setSavedProductVersion] = useState(0);

  const executeProductDetailUpdate = (fieldsToUpdate: ProductPatchField[], productDetails: ProductDetails, onResult?: (success: boolean) => void) => {
    const { title, subTitle, includedFeatures, type, currency, productTagIds, amenityIds, pricingOptions } = productDetails;
    const product = rootData.product;
    const detailsForValidation = isEventType(type)
      ? {
          ...productDetails,
          pricingOptions: pricingOptions.map((option) => ({
            ...option,
            membershipTerm: 'NOT_SET',
            supportsSubscriptionAutoRenewal: false,
            numberOfResourcesToBook: '1',
            requiredDaysPerWeek: option.fulfillmentType === 'ENTITLEMENT' ? option.requiredDaysPerWeek : '',
          })),
        }
      : productDetails;
    const validFieldsToUpdate = getValidProductPatchFields(productSchema(isEventType(type)), fieldsToUpdate, detailsForValidation);
    if (fieldsToUpdate.includes('TYPE') && fieldsToUpdate.includes('PRICING_OPTIONS') && !validFieldsToUpdate.includes('PRICING_OPTIONS')) {
      onResult?.(false);
      return;
    }
    if (!product || validFieldsToUpdate.length === 0) {
      onResult?.(false);
      return;
    }

    const productTitle = product.listingMetadata.title || 'product';
    const finalFeatureImages = featureImages.map((image) => ({
      original: image.original
        ? {
            url: image.original.url,
            height: image.original.height,
            width: image.original.width,
          }
        : null,
      thumbnail: image.thumbnail
        ? {
            url: image.thumbnail.url,
            height: image.thumbnail.height,
            width: image.thumbnail.width,
          }
        : null,
    }));

    const normalizedPricingOptions = pricingOptions.map((pricingOption) => ({
      ...pricingOption,
      cancellationRefundRules: normalizeCancellationRefundRules(pricingOption.cancellationPolicyType, pricingOption.cancellationRefundRules),
    }));

    commitUpdateProduct({
      variables: {
        input: {
          clientMutationId: uuid(),
          id: product.id,
          expectedProductVersionId: savedProductVersionId.current,
          fieldsToUpdate: validFieldsToUpdate,
          listingMetadata: {
            about: '',
            title: title ?? '',
            subTitle: subTitle ?? '',
            includedFeatures: (includedFeatures ?? '')
              .split('\n')
              .map((feature) => feature.trim())
              .filter((feature) => feature !== ''),
          },
          type: type as ProductType,
          currency: currency as Currency,
          tagIds: productTagIds.concat(amenityIds),
          featureImages: finalFeatureImages,
          pricingOptions: normalizedPricingOptions.map((pricingOption, index) => ({
            id: pricingOption.id,
            index,
            listingMetadata: {
              about: '',
              title: pricingOption.title ?? '',
              subTitle: pricingOption.subTitle ?? '',
              includedFeatures: [],
            },
            membershipTerm: isEventType(type) ? ('NOT_SET' as MembershipTerm) : (pricingOption.membershipTerm as MembershipTerm),
            price: Number(pricingOption.price),
            fulfillmentType: pricingOption.fulfillmentType as never,
            entitlementCreditQuantity:
              pricingOption.fulfillmentType === 'ENTITLEMENT' && pricingOption.entitlementCreditQuantity ? Number(pricingOption.entitlementCreditQuantity) : null,
            entitlementValidityDays:
              pricingOption.fulfillmentType === 'ENTITLEMENT' && pricingOption.entitlementValidityDays ? Number(pricingOption.entitlementValidityDays) : null,
            availableDays: pricingOption.availableDays,
            requiredDaysPerWeek: toRequiredDaysPerWeekInput(pricingOption.membershipTerm, pricingOption.requiredDaysPerWeek, pricingOption.fulfillmentType),
            supportsSubscriptionAutoRenewal: isEventType(type) ? false : pricingOption.supportsSubscriptionAutoRenewal,
            numberOfResourcesToBook: isEventType(type) ? 1 : Number(pricingOption.numberOfResourcesToBook),
            minDurationMinutes: pricingOption.minDurationMinutes ? Number(pricingOption.minDurationMinutes) : null,
            minDurationDisplayUnit: pricingOption.minDurationDisplayUnit,
            maxDurationMinutes: pricingOption.maxDurationMinutes ? Number(pricingOption.maxDurationMinutes) : null,
            maxDurationDisplayUnit: pricingOption.maxDurationDisplayUnit,
            cancellationPolicyType: pricingOption.cancellationPolicyType as never,
            cancellationRefundRules: pricingOption.cancellationRefundRules.map((item) => ({
              minutesBefore: Number(item.minutesBefore),
              displayUnit: item.displayUnit,
              refundPercentage: Number(item.refundPercentage),
            })),
            isTaxInclusive: pricingOption.isTaxInclusive,
            maxAllowedResourcesLockTimePaidViaCard: Number(pricingOption.maxAllowedResourcesLockTimePaidViaCard),
            maxAllowedResourcesLockTimePaidViaCardDisplayUnit: pricingOption.maxAllowedResourcesLockTimePaidViaCardDisplayUnit,
            maxAllowedResourcesLockTimePaidViaBankTransfer: Number(pricingOption.maxAllowedResourcesLockTimePaidViaBankTransfer),
            maxAllowedResourcesLockTimePaidViaBankTransferDisplayUnit: pricingOption.maxAllowedResourcesLockTimePaidViaBankTransferDisplayUnit,
            billingMode: pricingOption.billingMode as never,
            acceptedPaymentMethods: pricingOption.acceptedPaymentMethods.map((type) => type as PaymentMethod),
          })),
        },
      } as never,
      onCompleted: (response, errors) => {
        if ((errors && errors.length > 0) || !response.updateProduct?.product) {
          themedToast(
            <NotificationContent content={`We couldn't update ${productTitle}. ${errors?.length ? getRelayErrorMessage(errors) : 'The server did not confirm the update.'}`} />,
            errorNotificationOptions,
          );
          onResult?.(false);
          return;
        }
        savedProductVersionId.current = response.updateProduct.product.latestProductVersionId;
        if (validFieldsToUpdate.includes('TYPE')) savedProductType.current = type;
        if (savedProductValues.current) {
          const nextSavedValues = structuredClone(savedProductValues.current);
          for (const [patchField, fields] of productFieldGroups) {
            if (validFieldsToUpdate.includes(patchField)) {
              for (const field of fields) {
                (nextSavedValues as unknown as Record<string, unknown>)[field] = productDetails[field];
              }
            }
          }
          savedProductValues.current = nextSavedValues;
        }
        if (validFieldsToUpdate.includes('FEATURE_IMAGES')) {
          savedFeatureImages.current = structuredClone(featureImages);
          savedPrimaryFeatureImage.current = primaryFeatureImage;
        }
        setSavedProductVersion((version) => version + 1);
        onResult?.(true);
      },
      onError: (error) => {
        themedToast(<NotificationContent content={`We couldn't update ${productTitle}. ${error.message}`} />, errorNotificationOptions);
        onResult?.(false);
      },
    });
  };
  const handleProductDetailUpdateClick = (fieldsToUpdate: ProductPatchField[], productDetails: ProductDetails, onResult?: (success: boolean) => void) => {
    if (onResult) setProductSavePendingCount((count) => count + 1);
    let settled = false;
    const settle = (success: boolean) => {
      if (settled) return;
      settled = true;
      if (onResult) setProductSavePendingCount((count) => Math.max(0, count - 1));
      onResult?.(success);
    };
    const queuedUpdate = productUpdateQueue.current.then(
      () =>
        new Promise<void>((resolve) => {
          try {
            executeProductDetailUpdate(fieldsToUpdate, productDetails, (success) => {
              settle(success);
              resolve();
            });
          } catch (error) {
            themedToast(
              <NotificationContent content={`We couldn't update the product. ${error instanceof Error ? error.message : 'The update failed.'}`} />,
              errorNotificationOptions,
            );
            settle(false);
            resolve();
          }
        }),
    );
    productUpdateQueue.current = queuedUpdate.catch(() => undefined);
  };
  const debouncedProductDetailUpdate = useDebounceCallback((fields: ProductPatchField[], details: ProductDetails, onResult?: (success: boolean) => void) => {
    productSaveScheduled.current = false;
    handleProductDetailUpdateClick(fields, details, onResult);
  }, productAutosaveDebounceTimeout);

  const handleFeatureImageUploadCompleted = (response: FileUploadResponse) => {
    setFeatureImages((prev) => [response, ...prev]);
    setPrimaryFeatureImage((prevPrimary) => prevPrimary ?? response);
  };

  const handleRemoveFeatureImage = (image: FileUploadResponse) => {
    setFeatureImages((prev) => {
      const next = prev.filter((item) => item.original?.url !== image.original?.url);

      if (primaryFeatureImage?.original?.url === image.original?.url) {
        setPrimaryFeatureImage(next[0] ?? null);
      }

      return next;
    });
  };

  const handleSetPrimaryFeatureImage = (image: FileUploadResponse) => {
    setPrimaryFeatureImage(image);
    setFeatureImages((prev) => [image, ...prev.filter((item) => item.original?.url !== image.original?.url)]);
  };

  if (!rootData.product) {
    return null;
  }

  return (
    <Box sx={{ display: 'flex' }}>
      <Box sx={{ flexGrow: 1 }}>
        <Form
          onSubmit={() => undefined}
          initialValues={initialProductValues ?? undefined}
          initialValuesEqual={() => true}
          validate={validateProductDetails}
          render={({ handleSubmit, values, form, errors }) => {
            debounceSetTitle(values?.title ?? null);
            debounceSetSubTitle(values?.subTitle ?? null);
            debounceSetIncludedFeatures(values?.includedFeatures ?? null);
            debounceSetType(values?.type ?? null);
            debounceSetCurrency(values?.currency ?? null);
            debounceSetProductTagIds(values?.productTagIds ?? []);
            debounceSetAmenityIds(values?.amenityIds ?? []);
            const productValues = values as ProductDetails;
            const changedFields = getChangedProductFields(previousProductValues.current, productValues, previousFeatureImages.current, featureImages);
            const productDetailsDirty = getChangedProductFields(savedProductValues.current, productValues, savedFeatureImages.current, featureImages).some(
              (field) => field !== 'PRICING_OPTIONS',
            );
            const productTypeChanged = productValues.type !== savedProductType.current;
            const handleProductSaveResult = (success: boolean) => {
              setProductSaveError(!success);
              if (!success || !productTypeChanged) return;
              const savedOfferValues = isEventType(productValues.type)
                ? productValues.pricingOptions.map((option) => ({
                    ...option,
                    membershipTerm: 'NOT_SET',
                    supportsSubscriptionAutoRenewal: false,
                    numberOfResourcesToBook: '1',
                    requiredDaysPerWeek: option.fulfillmentType === 'ENTITLEMENT' ? option.requiredDaysPerWeek : '',
                  }))
                : structuredClone(productValues.pricingOptions);
              savedOffers.current = savedOfferValues;
              if (isEventType(productValues.type)) {
                const formApi = form as unknown as {
                  change: (name: string, value: unknown) => void;
                  getState: () => { values: ProductDetails };
                };
                if (JSON.stringify(formApi.getState().values.pricingOptions) === JSON.stringify(productValues.pricingOptions)) {
                  formApi.change('pricingOptions', savedOfferValues);
                }
              }
            };
            const unsavedFields = getChangedProductFields(savedProductValues.current, productValues, savedFeatureImages.current, featureImages);
            const autosaveFields =
              productTypeChanged || changedFields.includes('TYPE')
                ? [...new Set([...changedFields, ...unsavedFields, 'TYPE' as ProductPatchField, 'PRICING_OPTIONS' as ProductPatchField])]
                : [...new Set([...changedFields, ...unsavedFields])].filter((field) => field !== 'PRICING_OPTIONS');
            if (changedFields.some((field) => field !== 'PRICING_OPTIONS') && autosaveFields.length > 0) {
              previousProductValues.current = productValues;
              previousFeatureImages.current = featureImages;
              productSaveScheduled.current = true;
              debouncedProductDetailUpdate(autosaveFields, productValues, handleProductSaveResult);
            }

            return (
              <ProductEditorForm
                mode="edit"
                offersDirty={JSON.stringify(productValues.pricingOptions) !== JSON.stringify(savedOffers.current)}
                offerSavePending={offerSavePending}
                offerSaveError={offerSaveError}
                productDetailsDirty={productDetailsDirty}
                productDetailsSavePending={productSavePendingCount > 0 || productSaveScheduled.current}
                productDetailsSaveError={productSaveError}
                onSaveProductDetails={() => {
                  debouncedProductDetailUpdate.cancel();
                  productSaveScheduled.current = false;
                  const changedProductFields = getChangedProductFields(savedProductValues.current, productValues, savedFeatureImages.current, featureImages);
                  const fieldsToSave: ProductPatchField[] = changedProductFields.filter((field) => field !== 'PRICING_OPTIONS');
                  if (productValues.type !== savedProductType.current) {
                    fieldsToSave.push('PRICING_OPTIONS' as ProductPatchField);
                  }
                  if (fieldsToSave.length === 0) return;
                  setProductSaveError(false);
                  handleProductDetailUpdateClick(fieldsToSave, productValues, handleProductSaveResult);
                }}
                onDiscardProductDetails={() => {
                  debouncedProductDetailUpdate.cancel();
                  productSaveScheduled.current = false;
                  const saved = savedProductValues.current;
                  if (!saved) return;
                  const change = (
                    form as unknown as {
                      change: (name: string, value: unknown) => void;
                    }
                  ).change;
                  change('title', saved.title);
                  change('subTitle', saved.subTitle);
                  change('includedFeatures', saved.includedFeatures);
                  change('type', saved.type);
                  change('currency', saved.currency);
                  change('productTagIds', saved.productTagIds);
                  change('amenityIds', saved.amenityIds);
                  previousProductValues.current = saved;
                  previousFeatureImages.current = savedFeatureImages.current;
                  setFeatureImages(savedFeatureImages.current);
                  setPrimaryFeatureImage(savedPrimaryFeatureImage.current);
                  setProductSaveError(false);
                }}
                onReloadProduct={onReloadRequired}
                onSaveOffers={() => {
                  setOfferSaveError(false);
                  setOfferSavePending(true);
                  handleProductDetailUpdateClick(['PRICING_OPTIONS'], productValues, (success) => {
                    if (success) {
                      savedOffers.current = structuredClone(productValues.pricingOptions);
                      setOfferSaveVersion((version) => version + 1);
                    }
                    setOfferSaveError(!success);
                    setOfferSavePending(false);
                  });
                }}
                onDiscardOffers={() => {
                  const restored = structuredClone(savedOffers.current);
                  (
                    form as unknown as {
                      change: (name: string, value: unknown) => void;
                    }
                  ).change('pricingOptions', restored);
                  return restored;
                }}
                onSubmit={handleSubmit}
                rootDataRelay={rootData}
                values={values as ProductDetails}
                errors={errors}
                form={form as unknown as { change: (name: string, nextValue: unknown) => void }}
                requiredFields={requiredFields}
                organizationCustomDomain={organizationCustomDomain}
                featureImages={featureImages}
                primaryFeatureImage={primaryFeatureImage}
                onUploadCompleted={handleFeatureImageUploadCompleted}
                onRemoveFeatureImage={handleRemoveFeatureImage}
                onSetPrimaryFeatureImage={handleSetPrimaryFeatureImage}
                paletteMode={paletteMode}
              />
            );
          }}
        />
      </Box>
    </Box>
  );
};

export default memo(EditProduct);
