/**
 * @generated SignedSource<<d03e30d59338319f69766e26628cf699>>
 * @lightSyntaxTransform
 */

/* tslint:disable */
/* eslint-disable */
// @ts-nocheck

import { ConcreteRequest } from 'relay-runtime';
export type editMarketplaceBooking_locationTimezoneQuery$variables = {
  locationId: string;
};
export type editMarketplaceBooking_locationTimezoneQuery$data = {
  readonly location: {
    readonly id: string;
    readonly timezone: string | null | undefined;
  } | null | undefined;
};
export type editMarketplaceBooking_locationTimezoneQuery = {
  response: editMarketplaceBooking_locationTimezoneQuery$data;
  variables: editMarketplaceBooking_locationTimezoneQuery$variables;
};

const node: ConcreteRequest = (function(){
var v0 = [
  {
    "defaultValue": null,
    "kind": "LocalArgument",
    "name": "locationId"
  }
],
v1 = [
  {
    "alias": null,
    "args": [
      {
        "kind": "Variable",
        "name": "id",
        "variableName": "locationId"
      }
    ],
    "concreteType": "LocationDetails",
    "kind": "LinkedField",
    "name": "location",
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
        "name": "timezone",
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
    "name": "editMarketplaceBooking_locationTimezoneQuery",
    "selections": (v1/*:: as any*/),
    "type": "Query",
    "abstractKey": null
  },
  "kind": "Request",
  "operation": {
    "argumentDefinitions": (v0/*:: as any*/),
    "kind": "Operation",
    "name": "editMarketplaceBooking_locationTimezoneQuery",
    "selections": (v1/*:: as any*/)
  },
  "params": {
    "cacheID": "11b0e030e5370fbc9e7eb77b3db49e5a",
    "id": null,
    "metadata": {},
    "name": "editMarketplaceBooking_locationTimezoneQuery",
    "operationKind": "query",
    "text": "query editMarketplaceBooking_locationTimezoneQuery(\n  $locationId: String!\n) {\n  location(id: $locationId) {\n    id\n    timezone\n  }\n}\n"
  }
};
})();

(node as any).hash = "87466dd4f0e1d86f8588de4a68f48d36";

export default node;
