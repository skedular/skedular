/**
 * @generated SignedSource<<085bb9976efa93cc63eee0c1114b08ec>>
 * @lightSyntaxTransform
 */

/* tslint:disable */
/* eslint-disable */
// @ts-nocheck

import { ConcreteRequest } from 'relay-runtime';
export type editMarketplaceBooking_bookingRefundPreviewQuery$variables = {
  bookingId: string;
};
export type editMarketplaceBooking_bookingRefundPreviewQuery$data = {
  readonly marketplaceBookingRefundPreview: {
    readonly currencyToDisplay: string;
    readonly isRefundable: boolean;
    readonly refundAmount: any | null | undefined;
    readonly refundPercentage: number;
  };
};
export type editMarketplaceBooking_bookingRefundPreviewQuery = {
  response: editMarketplaceBooking_bookingRefundPreviewQuery$data;
  variables: editMarketplaceBooking_bookingRefundPreviewQuery$variables;
};

const node: ConcreteRequest = (function(){
var v0 = [
  {
    "defaultValue": null,
    "kind": "LocalArgument",
    "name": "bookingId"
  }
],
v1 = [
  {
    "alias": null,
    "args": [
      {
        "kind": "Variable",
        "name": "bookingId",
        "variableName": "bookingId"
      }
    ],
    "concreteType": "MarketplaceRefundPreviewDetails",
    "kind": "LinkedField",
    "name": "marketplaceBookingRefundPreview",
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
    "name": "editMarketplaceBooking_bookingRefundPreviewQuery",
    "selections": (v1/*:: as any*/),
    "type": "Query",
    "abstractKey": null
  },
  "kind": "Request",
  "operation": {
    "argumentDefinitions": (v0/*:: as any*/),
    "kind": "Operation",
    "name": "editMarketplaceBooking_bookingRefundPreviewQuery",
    "selections": (v1/*:: as any*/)
  },
  "params": {
    "cacheID": "acdc219407f70eba05da3ee8249d8bdc",
    "id": null,
    "metadata": {},
    "name": "editMarketplaceBooking_bookingRefundPreviewQuery",
    "operationKind": "query",
    "text": "query editMarketplaceBooking_bookingRefundPreviewQuery(\n  $bookingId: String!\n) {\n  marketplaceBookingRefundPreview(bookingId: $bookingId) {\n    isRefundable\n    refundAmount\n    refundPercentage\n    currencyToDisplay\n  }\n}\n"
  }
};
})();

(node as any).hash = "b291e7d3bd52ddc446bb4c5003abc9de";

export default node;
