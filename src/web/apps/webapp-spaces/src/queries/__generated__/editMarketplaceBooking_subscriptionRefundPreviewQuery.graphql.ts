/**
 * @generated SignedSource<<c1d5415fa10f36cdf8fa385d045a177a>>
 * @lightSyntaxTransform
 */

/* tslint:disable */
/* eslint-disable */
// @ts-nocheck

import { ConcreteRequest } from 'relay-runtime';
export type editMarketplaceBooking_subscriptionRefundPreviewQuery$variables = {
  subscriptionId: string;
};
export type editMarketplaceBooking_subscriptionRefundPreviewQuery$data = {
  readonly marketplaceBookingSubscriptionRefundPreview: {
    readonly currencyToDisplay: string;
    readonly isRefundable: boolean;
    readonly refundAmount: any | null | undefined;
    readonly refundPercentage: number;
  };
};
export type editMarketplaceBooking_subscriptionRefundPreviewQuery = {
  response: editMarketplaceBooking_subscriptionRefundPreviewQuery$data;
  variables: editMarketplaceBooking_subscriptionRefundPreviewQuery$variables;
};

const node: ConcreteRequest = (function(){
var v0 = [
  {
    "defaultValue": null,
    "kind": "LocalArgument",
    "name": "subscriptionId"
  }
],
v1 = [
  {
    "alias": null,
    "args": [
      {
        "kind": "Variable",
        "name": "subscriptionId",
        "variableName": "subscriptionId"
      }
    ],
    "concreteType": "MarketplaceRefundPreviewDetails",
    "kind": "LinkedField",
    "name": "marketplaceBookingSubscriptionRefundPreview",
    "plural": false,
    "selections": [
      {
        "alias": null,
        "args": null,
        "kind": "ScalarField",
        "name": "isRefundable",
        "storageKey": null
      },
      {
        "alias": null,
        "args": null,
        "kind": "ScalarField",
        "name": "refundAmount",
        "storageKey": null
      },
      {
        "alias": null,
        "args": null,
        "kind": "ScalarField",
        "name": "refundPercentage",
        "storageKey": null
      },
      {
        "alias": null,
        "args": null,
        "kind": "ScalarField",
        "name": "currencyToDisplay",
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
    "name": "editMarketplaceBooking_subscriptionRefundPreviewQuery",
    "selections": (v1/*:: as any*/),
    "type": "Query",
    "abstractKey": null
  },
  "kind": "Request",
  "operation": {
    "argumentDefinitions": (v0/*:: as any*/),
    "kind": "Operation",
    "name": "editMarketplaceBooking_subscriptionRefundPreviewQuery",
    "selections": (v1/*:: as any*/)
  },
  "params": {
    "cacheID": "ba29b0d3ec1cffa74719e0fc6a2c994e",
    "id": null,
    "metadata": {},
    "name": "editMarketplaceBooking_subscriptionRefundPreviewQuery",
    "operationKind": "query",
    "text": "query editMarketplaceBooking_subscriptionRefundPreviewQuery(\n  $subscriptionId: String!\n) {\n  marketplaceBookingSubscriptionRefundPreview(subscriptionId: $subscriptionId) {\n    isRefundable\n    refundAmount\n    refundPercentage\n    currencyToDisplay\n  }\n}\n"
  }
};
})();

(node as any).hash = "023f3de0bafea81b5684030043b6d613";

export default node;
