'use client';

import { CustomerAvatar } from '@/components/avatars';
import type { customerProfileAvatar_query } from '@/queries/__generated__/customerProfileAvatar_query.graphql';
import { graphql, useRelayEnvironment, fetchQuery } from 'react-relay';
import { useEffect, useState } from 'react';

const CustomerProfileAvatarQuery = graphql`
  query customerProfileAvatar_query($customerId: String!) {
    customer(id: $customerId) {
      photoUrl
    }
  }
`;

type Props = {
  customerId: string;
  name: string;
};

const CustomerProfileAvatarWithPhoto = ({ customerId, name }: Props) => {
  const environment = useRelayEnvironment();
  const [photoUrl, setPhotoUrl] = useState<string | undefined>();

  useEffect(() => {
    const subscription = fetchQuery<customerProfileAvatar_query>(environment, CustomerProfileAvatarQuery, { customerId }).subscribe({
      next: (data) => setPhotoUrl(data.customer?.photoUrl ?? undefined),
    });

    return () => subscription.unsubscribe();
  }, [customerId, environment]);

  return <CustomerAvatar name={{ name }} photo={{ url: photoUrl }} size="small" />;
};

export default CustomerProfileAvatarWithPhoto;
