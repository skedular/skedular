import { FileUploadResponse } from '@/clients/openapi/skedular/v1/core/core/fetch';
import { Loading } from '@/components/loading';
import { errorNotificationOptions, NotificationContent } from '@/components/notification';
import ProductEditorForm from '@/components/product/product-editor-form';
import { productSchema, toRequiredDaysPerWeekInput } from '@/components/product/product-editor-shared';
import { getRelayErrorMessage, PaletteModeContext, RelayError, toRootError, useKnownParams } from '@skedular/shared';

import type { addProduct_addProductMutation, Currency, MembershipTerm, PaymentMethod, ProductType } from '@/queries/__generated__/addProduct_addProductMutation.graphql';
import type { addProduct_rootQuery } from '@/queries/__generated__/addProduct_rootQuery.graphql';
import Box from '@mui/material/Box';

import { makeRequired, makeValidateSync } from 'mui-rff';
import { memo, useContext, useEffect, useState, useTransition } from 'react';
import { ErrorBoundary } from 'react-error-boundary';
import { Form } from 'react-final-form';
import { graphql, PreloadedQuery, useMutation, usePreloadedQuery, useQueryLoader } from 'react-relay';
import { toast } from 'react-toastify';
import { v7 as uuid } from 'uuid';

type Props = {
  queryReference: PreloadedQuery<addProduct_rootQuery, Record<string, unknown>>;
  onReloadRequired: () => void;
  organizationCustomDomain: string;
  onAdded: (productId: string) => void;
  onCancel: () => void;
};

const RootQuery = graphql`
  query addProduct_rootQuery($organizationCustomDomain: String!, $multipleChoicesProductTagsSortingValues: [OrganizationTagOrderInput!]) {
    bookingSlotSizeInMinutes
    defaultMaxAllowedResourcesLockTimePaidViaCard
    defaultMaxAllowedResourcesLockTimePaidViaBankTransfer
    durationDisplayUnits {
      type
      name
    }
    currencies {
      type
      name
    }
    paymentMethods {
      type
      name
    }
    ...singleChoiceProductPricingBillingMode_query
    ...multipleChoicesProductTags_query
    ...singleChoiceCurrency_query
    ...multipleChoicesPaymentMethodTypes_query
    ...singleChoiceMembershipTerm_query
    ...singleChoiceProductPricingCancellationType_query
    ...multipleChoicesAmenities_query
    ...singleChoiceProductType_query
  }
`;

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
  minDurationDisplayUnit?: 'MINUTES' | 'HOURS' | null;
  maxDurationDisplayUnit?: 'MINUTES' | 'HOURS' | null;
  maxAllowedResourcesLockTimePaidViaCardDisplayUnit?: 'MINUTES' | 'HOURS' | null;
  maxAllowedResourcesLockTimePaidViaBankTransferDisplayUnit?: 'MINUTES' | 'HOURS' | null;
};

type CancellationRefundRuleForm = {
  minutesBefore: string;
  refundPercentage: string;
  displayUnit?: 'MINUTES' | 'HOURS' | null;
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

const AddProduct = (props: Props) => {
  const { queryReference, onReloadRequired, organizationCustomDomain, onAdded } = props;
  const rootData = usePreloadedQuery<addProduct_rootQuery>(RootQuery, queryReference);
  const [commitAddProduct] = useMutation<addProduct_addProductMutation>(graphql`
    mutation addProduct_addProductMutation($input: AddProductInput!) @raw_response_type {
      addProduct(input: $input) {
        product {
          id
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
            index
            listingMetadata {
              title
              subTitle
            }
            supportsSubscriptionAutoRenewal
            membershipTerm
            price
            numberOfResourcesToBook
            minDurationMinutes
            minDurationDisplayUnit
            maxDurationMinutes
            maxDurationDisplayUnit
            cancellationPolicyType
            cancellationRefundRules {
              minutesBefore
              refundPercentage
              displayUnit
            }
            isTaxInclusive
            maxAllowedResourcesLockTimePaidViaCard
            maxAllowedResourcesLockTimePaidViaCardDisplayUnit
            maxAllowedResourcesLockTimePaidViaBankTransfer
            maxAllowedResourcesLockTimePaidViaBankTransferDisplayUnit
            billingMode
            acceptedPaymentMethods
          }
        }
      }
    }
  `);

  const paletteMode = useContext(PaletteModeContext);
  const themedToast = paletteMode === 'dark' ? toast.dark : toast;
  const validateProductDetails = (values: ProductDetails) => makeValidateSync(productSchema(values.type === 'EVENT'))(values);
  const requiredFields = makeRequired(productSchema());

  const [initialProductValues] = useState(() => ({
    title: null as string | null,
    subTitle: null as string | null,
    includedFeatures: null as string | null,
    type: '',
    currency: '',
    productTagIds: [] as string[],
    amenityIds: [] as string[],
    pricingOptions: [createPricingOption(rootData.defaultMaxAllowedResourcesLockTimePaidViaCard, rootData.defaultMaxAllowedResourcesLockTimePaidViaBankTransfer)],
  }));

  const [featureImages, setFeatureImages] = useState<FileUploadResponse[]>([]);
  const [primaryFeatureImage, setPrimaryFeatureImage] = useState<FileUploadResponse | null>(null);

  const handleProductAddClick = ({ title, subTitle, includedFeatures, type, currency, productTagIds, amenityIds, pricingOptions }: ProductDetails) => {
    const id = uuid();
    const productTitle = title?.trim() || 'product';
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

    commitAddProduct({
      variables: {
        input: {
          clientMutationId: uuid(),
          id,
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
          organizationCustomDomain,
          featureImages: finalFeatureImages,
          pricingOptions: pricingOptions.map((pricingOption, index) => ({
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
      onCompleted: (_, errors) => {
        if (errors && errors.length > 0) {
          themedToast(<NotificationContent content={`We couldn't add ${productTitle}. ${getRelayErrorMessage(errors)}`} />, errorNotificationOptions);

          return;
        }

        onAdded(id);
        onReloadRequired();
      },
      onError: (error) => {
        themedToast(<NotificationContent content={`We couldn't add ${productTitle}. ${error.message}`} />, errorNotificationOptions);
      },
      optimisticResponse: {
        addProduct: {
          product: {
            id,
            inactive: false,
            listingMetadata: {
              title: title ?? '',
              subTitle: subTitle ?? '',
              includedFeatures: (includedFeatures ?? '')
                .split('\n')
                .map((feature) => feature.trim())
                .filter((feature) => feature !== ''),
            },
            type: {
              type: type as ProductType,
              name: '',
            },
            currency: {
              type: currency as Currency,
              name: '',
            },
            productTags: [],
            amenities: [],
            featureImages: finalFeatureImages,
            pricingOptions: pricingOptions.map((pricingOption, index) => ({
              index,
              listingMetadata: {
                title: pricingOption.title ?? '',
                subTitle: pricingOption.subTitle ?? '',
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
              acceptedPaymentMethods: pricingOption.acceptedPaymentMethods.map((type) => type as PaymentMethod),
            })),
          },
        },
      } as never,
    });
  };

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

  return (
    <Box sx={{ display: 'flex' }}>
      <Box sx={{ flexGrow: 1 }}>
        <Form
          onSubmit={handleProductAddClick}
          initialValues={initialProductValues}
          validate={validateProductDetails}
          render={({ handleSubmit, values, form, errors }) => {
            return (
              <ProductEditorForm
                mode="add"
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

const MemoAddProduct = memo(AddProduct);

type RelayProps = {
  onReloadRequired: () => void;
  onAdded: (id: string) => void;
  onCancel: () => void;
};

const AddProductWithRelay = ({ onReloadRequired, onAdded, onCancel }: RelayProps) => {
  const [queryReference, loadQuery] = useQueryLoader<addProduct_rootQuery>(RootQuery);
  const [triggerReloadId, setTriggerReloadId] = useState(uuid());
  const [, startTransition] = useTransition();
  const { organizationCustomDomain } = useKnownParams();

  if (!organizationCustomDomain) {
    throw new Error('organizationCustomDomain is required');
  }

  useEffect(() => {
    loadQuery(
      {
        organizationCustomDomain,
        multipleChoicesProductTagsSortingValues: [
          {
            direction: 'ASCENDING',
            field: 'NAME',
          },
        ],
      },
      {
        fetchPolicy: 'store-and-network',
      },
    );
  }, [loadQuery, triggerReloadId, organizationCustomDomain]);

  const handleReloadRequired = () => {
    startTransition(() => {
      setTriggerReloadId(uuid());

      onReloadRequired();
    });
  };

  if (!queryReference) {
    return <Loading />;
  }

  return (
    <ErrorBoundary fallbackRender={({ error }) => <RelayError error={toRootError(error)} />}>
      <MemoAddProduct
        queryReference={queryReference}
        onReloadRequired={handleReloadRequired}
        organizationCustomDomain={organizationCustomDomain}
        onAdded={onAdded}
        onCancel={onCancel}
      />
    </ErrorBoundary>
  );
};

export default memo(AddProductWithRelay);
