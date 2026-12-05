import { getMarketplaceProductBookingLink, getMarketplaceProductLink, getMarketplaceProductSubscribeLink } from '@/components/links';
import { getAvailableDaysLabel } from '@/components/marketplaceProduct/available-days';
import { isSubscriptionCadence } from '@/components/marketplaceProductSubscription/subscription-utils';
import useKnownParams from '@/hooks/use-known-params';
import Button from '@mui/material/Button';
import Card from '@mui/material/Card';
import CardContent from '@mui/material/CardContent';
import Radio from '@mui/material/Radio';
import Box from '@mui/system/Box';
import { formatPriceForDisplay, useIntegratedPlatform } from '@skedular/shared';
import { BodyIconTypography, CaptionIconTypography, LeadIconTypography, StackRow, SubtitleIconTypography } from '@skedular/ui';
import { useRouter } from 'next/navigation';
import Link from 'next/link';
import { memo, useMemo, useState } from 'react';
import { graphql, useFragment } from 'react-relay';
import type { marketplaceProductCard_product$key } from '@/queries/__generated__/marketplaceProductCard_product.graphql';

type PricingRow = {
  amountLabel: string;
  availableDays: readonly string[];
  cadence: string;
  id: string;
  taxLabel: string;
  title: string;
};

type Props = {
  productRelay: marketplaceProductCard_product$key;
  organizationCustomDomain: string;
};

const MarketplaceProductCard = ({ organizationCustomDomain, productRelay }: Props) => {
  const product = useFragment(
    graphql`
      fragment marketplaceProductCard_product on ProductDetails {
        id
        listingMetadata {
          title
          subTitle
        }
        featureImages {
          original {
            url
          }
        }
        currency {
          name
        }
        pricingOptions {
          id
          index
          listingMetadata {
            title
            subTitle
          }
          membershipTerm
          price
          isTaxInclusive
          availableDays
        }
      }
    `,
    productRelay,
  );
  const title = product.listingMetadata.title ?? 'Untitled product';
  const subTitle = product.listingMetadata.subTitle ?? '';
  const imageUrl = product.featureImages[0]?.original?.url ?? '';
  const pricingRows = useMemo<PricingRow[]>(
    () =>
      [...product.pricingOptions]
        .sort((left, right) => left.index - right.index)
        .map((option) => ({
          id: option.id,
          title: option.listingMetadata.title ?? '',
          cadence: option.membershipTerm,
          amountLabel: formatPriceForDisplay(product.currency.name, option.price, option.membershipTerm),
          taxLabel: option.isTaxInclusive ? 'incl. tax' : 'excl. tax',
          availableDays: option.availableDays ?? [],
        })),
    [product.currency.name, product.pricingOptions],
  );
  const { integratedPlatform } = useIntegratedPlatform();
  const { isCustomDomain } = useKnownParams();
  const router = useRouter();
  const [selectedPricingId, setSelectedPricingId] = useState(pricingRows[0]?.id ?? '');
  const effectiveSelectedPricingId = pricingRows.some((row) => row.id === selectedPricingId) ? selectedPricingId : (pricingRows[0]?.id ?? '');
  const selectedPricing = useMemo(() => pricingRows.find((row) => row.id === effectiveSelectedPricingId), [effectiveSelectedPricingId, pricingRows]);
  const productLink = getMarketplaceProductLink(integratedPlatform, isCustomDomain, organizationCustomDomain, product.id);

  return (
    <Card
      sx={{
        border: 1,
        borderColor: (theme) => theme.palette.divider,
        backgroundColor: (theme) => theme.palette.background.paper,
        borderRadius: 3,
        boxShadow: '0 4px 18px rgba(0, 0, 0, 0.05)',
        overflow: 'hidden',
        display: 'flex',
        flexDirection: 'column',
        height: '100%',
      }}
    >
      <Box
        component={Link}
        href={productLink}
        aria-label={`View ${title}`}
        sx={{ display: 'block', height: 190, bgcolor: 'action.hover', '&:focus-visible': { outline: '3px solid', outlineColor: 'primary.main', outlineOffset: -3 } }}
      >
        {imageUrl ? (
          <Box component="img" src={imageUrl} alt="" sx={{ display: 'block', width: '100%', height: '100%', objectFit: 'cover' }} />
        ) : (
          <Box sx={{ height: '100%', display: 'grid', placeItems: 'center', color: 'text.secondary', p: 2 }}>
            <CaptionIconTypography label="No image available" />
          </Box>
        )}
      </Box>
      <CardContent sx={{ display: 'flex', flex: 1, minHeight: 0, flexDirection: 'column', gap: 1.25 }}>
        <StackRow sx={{ justifyContent: 'space-between', alignItems: 'center' }}>
          <Box
            component={Link}
            href={productLink}
            sx={{
              color: 'text.primary',
              textDecoration: 'none',
              overflowWrap: 'anywhere',
              '&:hover': { textDecoration: 'underline' },
              '&:focus-visible': { outline: '2px solid', outlineColor: 'primary.main', outlineOffset: 3 },
            }}
          >
            <LeadIconTypography label={title} />
          </Box>
        </StackRow>

        <BodyIconTypography
          label={subTitle}
          sx={{
            color: 'text.secondary',
            overflow: 'hidden',
            display: '-webkit-box',
            WebkitLineClamp: 3,
            WebkitBoxOrient: 'vertical',
          }}
        />

        <Box sx={{ mt: 0.5, borderTop: 1, borderColor: (theme) => theme.palette.divider, pt: 1.5, flex: 1 }}>
          <CaptionIconTypography label="Choose your plan" sx={{ opacity: 0.7, mb: 1, textTransform: 'uppercase', letterSpacing: '0.04em' }} />
          {pricingRows.length > 0 ? (
            <Box sx={{ display: 'flex', flexDirection: 'column', gap: 0.75 }}>
              {pricingRows.map((row) => (
                <Box
                  key={row.id}
                  component="label"
                  sx={{
                    display: 'block',
                    border: 1,
                    borderColor: (theme) => (row.id === effectiveSelectedPricingId ? theme.palette.primary.main : theme.palette.divider),
                    borderRadius: 2,
                    px: 1.25,
                    py: 1,
                    cursor: 'pointer',
                    bgcolor: (theme) => (row.id === effectiveSelectedPricingId ? theme.palette.action.selected : theme.palette.background.paper),
                    '&:focus-within': { outline: '2px solid', outlineColor: 'primary.main', outlineOffset: 2 },
                    transition: 'border-color 120ms ease, background-color 120ms ease',
                  }}
                >
                  <StackRow sx={{ justifyContent: 'space-between', alignItems: 'flex-start', flexWrap: 'nowrap', height: '100%' }}>
                    <StackRow spacing={0.75} sx={{ flex: '1 1 0', flexWrap: 'nowrap', alignItems: 'flex-start', minWidth: 0 }}>
                      <Radio
                        checked={row.id === effectiveSelectedPricingId}
                        onChange={() => setSelectedPricingId(row.id)}
                        name={`pricing-${product.id}`}
                        value={row.id}
                        size="small"
                        sx={{
                          p: 0,
                          mt: 0,
                          transform: 'translateY(4px)',
                          '& .MuiSvgIcon-root': {
                            fontSize: 18,
                          },
                        }}
                      />
                      <Box sx={{ minWidth: 0 }}>
                        <CaptionIconTypography label={row.title} sx={{ display: 'block', fontWeight: 700, overflowWrap: 'anywhere' }} />
                        <CaptionIconTypography label={getAvailableDaysLabel(row.availableDays)} sx={{ opacity: 0.65, display: 'block' }} />
                      </Box>
                    </StackRow>
                    <Box sx={{ textAlign: 'right', flex: '0 0 auto', maxWidth: '48%', ml: 1 }}>
                      <SubtitleIconTypography label={row.amountLabel} fontWeight={700} sx={{ overflowWrap: 'break-word', display: 'block', lineHeight: 1.2 }} />
                      <CaptionIconTypography label={row.taxLabel} sx={{ opacity: 0.65, display: 'block' }} />
                    </Box>
                  </StackRow>
                </Box>
              ))}
            </Box>
          ) : (
            <CaptionIconTypography label="Contact for pricing" sx={{ opacity: 0.85 }} />
          )}
        </Box>

        <StackRow sx={{ mt: 'auto', flexWrap: 'nowrap', gap: 1 }}>
          <Button
            fullWidth
            variant="contained"
            onClick={() => {
              if (!selectedPricing) {
                return;
              }

              router.push(
                isSubscriptionCadence(selectedPricing.cadence)
                  ? getMarketplaceProductSubscribeLink(integratedPlatform, isCustomDomain, organizationCustomDomain, product.id, selectedPricing.id)
                  : getMarketplaceProductBookingLink(integratedPlatform, isCustomDomain, organizationCustomDomain, product.id, selectedPricing.id),
              );
            }}
            disabled={!selectedPricing}
            sx={{ textTransform: 'none', fontWeight: 600, boxShadow: 'none' }}
          >
            {selectedPricing && isSubscriptionCadence(selectedPricing.cadence) ? 'Choose plan' : 'Book now'}
          </Button>
          <Button
            variant="outlined"
            onClick={() => router.push(productLink)}
            sx={{ textTransform: 'none', color: 'text.primary', borderColor: 'divider', fontWeight: 600, flexShrink: 0 }}
          >
            Details
          </Button>
        </StackRow>
      </CardContent>
    </Card>
  );
};

export default memo(MarketplaceProductCard);
