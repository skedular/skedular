'use client';

import { type CustomerApiKeyItem, CustomerApiKeys, registerCustomerApiKeySecretHandler } from '@skedular/shared';
import type { customerApiKeys_createMyApiKeyMutation } from '@/queries/__generated__/customerApiKeys_createMyApiKeyMutation.graphql';
import type { customerApiKeys_revokeMyApiKeyMutation } from '@/queries/__generated__/customerApiKeys_revokeMyApiKeyMutation.graphql';
import { graphql, useRelayEnvironment } from 'react-relay';
import { commitMutation } from 'relay-runtime';

const CustomerApiKeysPanel = ({ keys }: { keys: CustomerApiKeyItem[] }) => {
  const environment = useRelayEnvironment();

  const create = (label: string, expiresAt: string | null) => {
    const clientMutationId = crypto.randomUUID();
    let oneTimeSecret: string | undefined;
    const unregisterSecretHandler = registerCustomerApiKeySecretHandler(clientMutationId, (secret) => {
      oneTimeSecret = secret;
    });

    return new Promise<{ key: CustomerApiKeyItem; secret: string }>((resolve, reject) => {
      commitMutation<customerApiKeys_createMyApiKeyMutation>(environment, {
        mutation: graphql`
          mutation customerApiKeys_createMyApiKeyMutation($input: CreateMyApiKeyInput!) {
            createMyApiKey(input: $input) {
              key {
                id
                label
                createdAt
                expiresAt
                revokedAt
              }
              secret
            }
          }
        `,
        variables: { input: { label, expiresAt, clientMutationId } },
        updater: (store) => {
          const keyRecord = store.getRootField('createMyApiKey')?.getLinkedRecord('key');
          if (!keyRecord) return;

          const root = store.getRoot();
          const existingKeys = root.getLinkedRecords('myApiKeys') ?? [];
          root.setLinkedRecords([keyRecord, ...existingKeys.filter((record) => record.getDataID() !== keyRecord.getDataID())], 'myApiKeys');
        },
        onCompleted: (response, errors) => {
          unregisterSecretHandler();
          const secret = oneTimeSecret;
          oneTimeSecret = undefined;
          if (errors?.length) {
            reject(new Error(errors[0]?.message ?? 'API key creation failed.'));
          } else if (!response.createMyApiKey) {
            reject(new Error('API key creation returned no result.'));
          } else if (!secret) {
            reject(new Error('API key creation returned no one-time secret.'));
          } else {
            resolve({ key: response.createMyApiKey.key, secret });
          }
        },
        onError: (error) => {
          unregisterSecretHandler();
          oneTimeSecret = undefined;
          reject(error);
        },
      });
    });
  };

  const revoke = (id: string) =>
    new Promise<CustomerApiKeyItem>((resolve, reject) => {
      commitMutation<customerApiKeys_revokeMyApiKeyMutation>(environment, {
        mutation: graphql`
          mutation customerApiKeys_revokeMyApiKeyMutation($input: RevokeMyApiKeyInput!) {
            revokeMyApiKey(input: $input) {
              key {
                id
                label
                createdAt
                expiresAt
                revokedAt
              }
            }
          }
        `,
        variables: { input: { id } },
        updater: (store) => {
          const keyRecord = store.getRootField('revokeMyApiKey')?.getLinkedRecord('key');
          if (!keyRecord) return;

          const root = store.getRoot();
          const existingKeys = root.getLinkedRecords('myApiKeys') ?? [];
          root.setLinkedRecords(
            existingKeys.map((record) => (record.getDataID() === keyRecord.getDataID() ? keyRecord : record)),
            'myApiKeys',
          );
        },
        onCompleted: (response, errors) => {
          if (errors?.length) {
            reject(new Error(errors[0]?.message ?? 'API key revocation failed.'));
          } else if (!response.revokeMyApiKey) {
            reject(new Error('API key revocation returned no result.'));
          } else {
            resolve(response.revokeMyApiKey.key);
          }
        },
        onError: reject,
      });
    });

  return <CustomerApiKeys keys={keys} onCreate={create} onRevoke={revoke} />;
};

export default CustomerApiKeysPanel;
