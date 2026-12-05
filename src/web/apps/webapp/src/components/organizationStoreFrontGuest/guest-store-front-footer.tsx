import { BodyIconTypography, LeadIconTypography } from '@skedular/ui';
import type { guestStoreFrontFooter_query$key } from '@/queries/__generated__/guestStoreFrontFooter_query.graphql';
import Container from '@mui/material/Container';
import Box from '@mui/system/Box';
import { memo } from 'react';
import { graphql, useFragment } from 'react-relay';

type Props = {
  rootDataRelay: guestStoreFrontFooter_query$key;
};

const GuestStoreFrontFooter = ({ rootDataRelay }: Props) => {
  const rootData = useFragment<guestStoreFrontFooter_query$key>(
    graphql`
      fragment guestStoreFrontFooter_query on Query {
        organizationPublic(customDomain: $organizationCustomDomain) {
          name
          contactPhone
          contactEmail
          physicalAddress {
            addressLine1
            addressLine2
            suburb
            city
            province
            zipcode
            country
          }
        }
      }
    `,
    rootDataRelay,
  );

  if (!rootData.organizationPublic) {
    return null;
  }

  const { physicalAddress, contactEmail, contactPhone, name } = rootData.organizationPublic;
  const address = [
    physicalAddress?.addressLine1,
    physicalAddress?.addressLine2,
    physicalAddress?.suburb,
    physicalAddress?.city,
    physicalAddress?.province,
    physicalAddress?.zipcode,
    physicalAddress?.country,
  ]
    .filter(Boolean)
    .join(', ');

  return (
    <Box
      component="footer"
      sx={{
        mt: 6,
        borderTop: 1,
        borderColor: (theme) => theme.palette.divider,
        backgroundColor: (theme) => theme.palette.background.paper,
        py: 5,
      }}
    >
      <Container maxWidth="xl">
        <Box sx={{ maxWidth: 640 }}>
          <LeadIconTypography label={name} sx={{ mb: 1 }} />
          {address && <BodyIconTypography label={address} sx={{ color: 'text.secondary' }} />}
          {contactEmail && (
            <Box component="a" href={`mailto:${contactEmail}`} sx={{ color: 'text.secondary', display: 'block', mt: 0.5 }}>
              {contactEmail}
            </Box>
          )}
          {contactPhone && (
            <Box component="a" href={`tel:${contactPhone}`} sx={{ color: 'text.secondary', display: 'block', mt: 0.5 }}>
              {contactPhone}
            </Box>
          )}
        </Box>

        <Box sx={{ mt: 4, pt: 3, borderTop: 1, borderColor: (theme) => theme.palette.divider }}>
          <Box component="a" href="https://getskedular.com" target="_blank" rel="noopener noreferrer" sx={{ display: 'block', textDecoration: 'none' }}>
            <BodyIconTypography label="Powered by Skedular" sx={{ textAlign: 'center', opacity: 0.7 }} />
          </Box>
        </Box>
      </Container>
    </Box>
  );
};

export default memo(GuestStoreFrontFooter);
