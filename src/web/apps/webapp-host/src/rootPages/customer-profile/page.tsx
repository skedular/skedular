'use client';

import { MySettings } from '@/components/mySettings';
import NoOrganizationRootShell from '@/components/rootShell/no-organization-root-shell';

const CustomerProfilePage = () => (
  <NoOrganizationRootShell hideSideNav hideOrganizationSelector>
    <MySettings onReloadRequired={() => {}} />
  </NoOrganizationRootShell>
);

export default CustomerProfilePage;
