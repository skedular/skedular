/**
 * @generated SignedSource<<6360a760ff1e14233fc4751352330811>>
 * @lightSyntaxTransform
 */

/* tslint:disable */
/* eslint-disable */
// @ts-nocheck

import { ConcreteRequest } from 'relay-runtime';
export type DuplicateProductInput = {
  clientMutationId?: string | null | undefined;
  id: string;
};
export type productCard_duplicateProductMutation$variables = {
  input: DuplicateProductInput;
};
export type productCard_duplicateProductMutation$data = {
  readonly duplicateProduct: {
    readonly product: {
      readonly id: string;
    };
  };
};
export type productCard_duplicateProductMutation = {
  response: productCard_duplicateProductMutation$data;
  variables: productCard_duplicateProductMutation$variables;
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
    "concreteType": "ProductPayload",
    "kind": "LinkedField",
    "name": "duplicateProduct",
    "plural": false,
    "selections": [
      {
        "alias": null,
        "args": null,
        "concreteType": "ProductDetails",
        "kind": "LinkedField",
        "name": "product",
        "plural": false,
        "selections": [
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
    ],
    "storageKey": null
  }
];
return {
  "fragment": {
    "argumentDefinitions": (v0/*:: as any*/),
    "kind": "Fragment",
    "metadata": null,
    "name": "productCard_duplicateProductMutation",
    "selections": (v1/*:: as any*/),
    "type": "Mutation",
    "abstractKey": null
  },
  "kind": "Request",
  "operation": {
    "argumentDefinitions": (v0/*:: as any*/),
    "kind": "Operation",
    "name": "productCard_duplicateProductMutation",
    "selections": (v1/*:: as any*/)
  },
  "params": {
    "cacheID": "f0a98224e8c8fa48f1c9f26ed9ddcfd2",
    "id": null,
    "metadata": {},
    "name": "productCard_duplicateProductMutation",
    "operationKind": "mutation",
    "text": "mutation productCard_duplicateProductMutation(\n  $input: DuplicateProductInput!\n) {\n  duplicateProduct(input: $input) {\n    product {\n      id\n    }\n  }\n}\n"
  }
};
})();

(node as any).hash = "7a700579d9bce112285847cc69395144";

export default node;
