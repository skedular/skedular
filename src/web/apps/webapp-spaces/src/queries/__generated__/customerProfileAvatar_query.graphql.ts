/**
 * @generated SignedSource<<47a6f1533d732c4fdbc788325f333b73>>
 * @lightSyntaxTransform
 */

/* tslint:disable */
/* eslint-disable */
// @ts-nocheck

import { ConcreteRequest } from 'relay-runtime';
export type customerProfileAvatar_query$variables = {
  customerId: string;
};
export type customerProfileAvatar_query$data = {
  readonly customer: {
    readonly photoUrl: string | null | undefined;
  } | null | undefined;
};
export type customerProfileAvatar_query = {
  response: customerProfileAvatar_query$data;
  variables: customerProfileAvatar_query$variables;
};

const node: ConcreteRequest = (function(){
var v0 = [
  {
    "defaultValue": null,
    "kind": "LocalArgument",
    "name": "customerId"
  }
],
v1 = [
  {
    "kind": "Variable",
    "name": "id",
    "variableName": "customerId"
  }
],
v2 = {
  "alias": null,
  "args": null,
  "kind": "ScalarField",
  "name": "photoUrl",
  "storageKey": null
};
return {
  "fragment": {
    "argumentDefinitions": (v0/*:: as any*/),
    "kind": "Fragment",
    "metadata": null,
    "name": "customerProfileAvatar_query",
    "selections": [
      {
        "alias": null,
        "args": (v1/*:: as any*/),
        "concreteType": "CustomerDetails",
        "kind": "LinkedField",
        "name": "customer",
        "plural": false,
        "selections": [
          (v2/*:: as any*/)
        ],
        "storageKey": null
      }
    ],
    "type": "Query",
    "abstractKey": null
  },
  "kind": "Request",
  "operation": {
    "argumentDefinitions": (v0/*:: as any*/),
    "kind": "Operation",
    "name": "customerProfileAvatar_query",
    "selections": [
      {
        "alias": null,
        "args": (v1/*:: as any*/),
        "concreteType": "CustomerDetails",
        "kind": "LinkedField",
        "name": "customer",
        "plural": false,
        "selections": [
          (v2/*:: as any*/),
          {
            "alias": null,
            "args": null,
            "kind": "ScalarField",
            "name": "id",
            "storageKey": null
          }
        ],
        "storageKey": null
      }
    ]
  },
  "params": {
    "cacheID": "75a381dabf8712cd2ad1412e7ad88587",
    "id": null,
    "metadata": {},
    "name": "customerProfileAvatar_query",
    "operationKind": "query",
    "text": "query customerProfileAvatar_query(\n  $customerId: String!\n) {\n  customer(id: $customerId) {\n    photoUrl\n    id\n  }\n}\n"
  }
};
})();

(node as any).hash = "14e40559dcc571578969cc245f8f2d24";

export default node;
