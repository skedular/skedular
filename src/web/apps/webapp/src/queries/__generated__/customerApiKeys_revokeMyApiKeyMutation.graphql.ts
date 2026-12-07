/**
 * @generated SignedSource<<868b080ed7b8a7f5d4c1fd5d6c8bb9f2>>
 * @lightSyntaxTransform
 */

/* tslint:disable */
/* eslint-disable */
// @ts-nocheck

import { ConcreteRequest } from 'relay-runtime';
export type RevokeMyApiKeyInput = {
  clientMutationId?: string | null | undefined;
  id: string;
};
export type customerApiKeys_revokeMyApiKeyMutation$variables = {
  input: RevokeMyApiKeyInput;
};
export type customerApiKeys_revokeMyApiKeyMutation$data = {
  readonly revokeMyApiKey: {
    readonly key: {
      readonly createdAt: any;
      readonly expiresAt: any | null | undefined;
      readonly id: string;
      readonly label: string;
      readonly revokedAt: any | null | undefined;
    };
  };
};
export type customerApiKeys_revokeMyApiKeyMutation = {
  response: customerApiKeys_revokeMyApiKeyMutation$data;
  variables: customerApiKeys_revokeMyApiKeyMutation$variables;
};

const node: ConcreteRequest = (function(){
var v0 = [
  {
    "defaultValue": null,
    "kind": "LocalArgument",
    "name": "input"
  }
],
v1 = [
  {
    "alias": null,
    "args": [
      {
        "kind": "Variable",
        "name": "input",
        "variableName": "input"
      }
    ],
    "concreteType": "RevokeMyApiKeyPayload",
    "kind": "LinkedField",
    "name": "revokeMyApiKey",
    "plural": false,
    "selections": [
      {
        "alias": null,
        "args": null,
        "concreteType": "CustomerApiKey",
        "kind": "LinkedField",
        "name": "key",
        "plural": false,
        "selections": [
          {
            "alias": null,
            "args": null,
            "kind": "ScalarField",
            "name": "id",
            "storageKey": null
          },
          {
            "alias": null,
            "args": null,
            "kind": "ScalarField",
            "name": "label",
            "storageKey": null
          },
          {
            "alias": null,
            "args": null,
            "kind": "ScalarField",
            "name": "createdAt",
            "storageKey": null
          },
          {
            "alias": null,
            "args": null,
            "kind": "ScalarField",
            "name": "expiresAt",
            "storageKey": null
          },
          {
            "alias": null,
            "args": null,
            "kind": "ScalarField",
            "name": "revokedAt",
            "storageKey": null
          }
        ],
        "storageKey": null
      }
    ],
    "storageKey": null
  }
];
return {
  "fragment": {
    "argumentDefinitions": (v0/*:: as any*/),
    "kind": "Fragment",
    "metadata": null,
    "name": "customerApiKeys_revokeMyApiKeyMutation",
    "selections": (v1/*:: as any*/),
    "type": "Mutation",
    "abstractKey": null
  },
  "kind": "Request",
  "operation": {
    "argumentDefinitions": (v0/*:: as any*/),
    "kind": "Operation",
    "name": "customerApiKeys_revokeMyApiKeyMutation",
    "selections": (v1/*:: as any*/)
  },
  "params": {
    "cacheID": "02a4eb0de3de2f7056d00e3f03ba9fdd",
    "id": null,
    "metadata": {},
    "name": "customerApiKeys_revokeMyApiKeyMutation",
    "operationKind": "mutation",
    "text": "mutation customerApiKeys_revokeMyApiKeyMutation(\n  $input: RevokeMyApiKeyInput!\n) {\n  revokeMyApiKey(input: $input) {\n    key {\n      id\n      label\n      createdAt\n      expiresAt\n      revokedAt\n    }\n  }\n}\n"
  }
};
})();

(node as any).hash = "28dd57eadbda586f566af477b349d0c3";

export default node;
