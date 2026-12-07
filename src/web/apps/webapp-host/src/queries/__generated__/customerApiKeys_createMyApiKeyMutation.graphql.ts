/**
 * @generated SignedSource<<dd9e6391e66cf0178f2744f7bafafd6d>>
 * @lightSyntaxTransform
 */

/* tslint:disable */
/* eslint-disable */
// @ts-nocheck

import { ConcreteRequest } from 'relay-runtime';
export type CreateMyApiKeyInput = {
  clientMutationId?: string | null | undefined;
  expiresAt?: any | null | undefined;
  label: string;
};
export type customerApiKeys_createMyApiKeyMutation$variables = {
  input: CreateMyApiKeyInput;
};
export type customerApiKeys_createMyApiKeyMutation$data = {
  readonly createMyApiKey: {
    readonly key: {
      readonly createdAt: any;
      readonly expiresAt: any | null | undefined;
      readonly id: string;
      readonly label: string;
      readonly revokedAt: any | null | undefined;
    };
    readonly secret: string;
  };
};
export type customerApiKeys_createMyApiKeyMutation = {
  response: customerApiKeys_createMyApiKeyMutation$data;
  variables: customerApiKeys_createMyApiKeyMutation$variables;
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
    "concreteType": "CreateMyApiKeyPayload",
    "kind": "LinkedField",
    "name": "createMyApiKey",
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
      },
      {
        "alias": null,
        "args": null,
        "kind": "ScalarField",
        "name": "secret",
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
    "name": "customerApiKeys_createMyApiKeyMutation",
    "selections": (v1/*:: as any*/),
    "type": "Mutation",
    "abstractKey": null
  },
  "kind": "Request",
  "operation": {
    "argumentDefinitions": (v0/*:: as any*/),
    "kind": "Operation",
    "name": "customerApiKeys_createMyApiKeyMutation",
    "selections": (v1/*:: as any*/)
  },
  "params": {
    "cacheID": "c03a7774e17c3c98877ff5c7889fd43f",
    "id": null,
    "metadata": {},
    "name": "customerApiKeys_createMyApiKeyMutation",
    "operationKind": "mutation",
    "text": "mutation customerApiKeys_createMyApiKeyMutation(\n  $input: CreateMyApiKeyInput!\n) {\n  createMyApiKey(input: $input) {\n    key {\n      id\n      label\n      createdAt\n      expiresAt\n      revokedAt\n    }\n    secret\n  }\n}\n"
  }
};
})();

(node as any).hash = "73865cabd53febbfcac2e214a202c0f4";

export default node;
