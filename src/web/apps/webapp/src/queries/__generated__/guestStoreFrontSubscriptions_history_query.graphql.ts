/**
 * @generated SignedSource<<6b2d89bec57c1b5446669fb5de6eb516>>
 * @lightSyntaxTransform
 */

/* tslint:disable */
/* eslint-disable */
// @ts-nocheck

import { ReaderFragment } from 'relay-runtime';
export type Currency = "NZD" | "USD" | "%future added value";
export type MarketplacePurchaseLifecycleState = "ACTIVE" | "CANCELLED" | "DELETED" | "EXPIRED" | "PAYMENT_FAILED" | "PENDING" | "%future added value";
export type MarketplacePurchaseSourceType = "BOOKING" | "ENTITLEMENT" | "SUBSCRIPTION" | "%future added value";
export type PaymentStatus = "CONFIRMED" | "EXPIRED" | "NOT_SET" | "NO_PAYMENT_REQUIRED" | "PENDING" | "RECORD_NEVER_CREATED" | "REJECTED" | "%future added value";
import { FragmentRefs } from "relay-runtime";
export type guestStoreFrontSubscriptions_history_query$data = {
  readonly marketplacePurchases: {
    readonly edges: ReadonlyArray<{
      readonly node: {
        readonly activityAt: any;
        readonly bookingFrom: any | null | undefined;
        readonly bookingId: string | null | undefined;
        readonly creditQuantity: number;
        readonly currency: Currency | null | undefined;
        readonly id: string;
        readonly lifecycleState: MarketplacePurchaseLifecycleState;
        readonly lifecycleStateName: string;
        readonly paymentStatus: PaymentStatus;
        readonly productTitle: string | null | undefined;
        readonly refund: {
          readonly currencyToDisplay: string;
          readonly refundAmount: any | null | undefined;
          readonly status: {
            readonly name: string;
          };
        } | null | undefined;
        readonly sourceId: string;
        readonly sourceType: MarketplacePurchaseSourceType;
        readonly sourceTypeName: string;
        readonly totalAmount: any | null | undefined;
      };
    }>;
    readonly pageInfo: {
      readonly endCursor: string | null | undefined;
      readonly hasNextPage: boolean;
    };
  };
  readonly " $fragmentType": "guestStoreFrontSubscriptions_history_query";
};
export type guestStoreFrontSubscriptions_history_query$key = {
  readonly " $data"?: guestStoreFrontSubscriptions_history_query$data;
  readonly " $fragmentSpreads": FragmentRefs<"guestStoreFrontSubscriptions_history_query">;
};

import guestStoreFrontSubscriptions_historyPaginationQuery_graphql from './guestStoreFrontSubscriptions_historyPaginationQuery.graphql';

const node: ReaderFragment = (function(){
var v0 = [
  "marketplacePurchases"
];
return {
  "argumentDefinitions": [
    {
      "defaultValue": 48,
      "kind": "LocalArgument",
      "name": "count"
    },
    {
      "defaultValue": null,
      "kind": "LocalArgument",
      "name": "cursor"
    },
    {
      "defaultValue": null,
      "kind": "LocalArgument",
      "name": "organizationCustomDomain"
    }
  ],
  "kind": "Fragment",
  "metadata": {
    "connection": [
      {
        "count": "count",
        "cursor": "cursor",
        "direction": "forward",
        "path": (v0/*:: as any*/)
      }
    ],
    "refetch": {
      "connection": {
        "forward": {
          "count": "count",
          "cursor": "cursor"
        },
        "backward": null,
        "path": (v0/*:: as any*/)
      },
      "fragmentPathInResult": [],
      "operation": guestStoreFrontSubscriptions_historyPaginationQuery_graphql
    }
  },
  "name": "guestStoreFrontSubscriptions_history_query",
  "selections": [
    {
      "alias": "marketplacePurchases",
      "args": [
        {
          "kind": "Literal",
          "name": "orderBy",
          "value": [
            {
              "direction": "DESCENDING",
              "field": "ACTIVITY_AT"
            }
          ]
        },
        {
          "fields": [
            {
              "kind": "Literal",
              "name": "includeMineOnly",
              "value": true
            },
            {
              "kind": "Literal",
              "name": "lifecycleStates",
              "value": [
                "CANCELLED",
                "DELETED",
                "EXPIRED",
                "PAYMENT_FAILED"
              ]
            },
            {
              "kind": "Variable",
              "name": "organizationCustomDomain",
              "variableName": "organizationCustomDomain"
            }
          ],
          "kind": "ObjectValue",
          "name": "where"
        }
      ],
      "concreteType": "ConnectionOfMarketplacePurchaseHistoryEdge",
      "kind": "LinkedField",
      "name": "__guestStoreFrontSubscriptions_history_marketplacePurchases_connection",
      "plural": false,
      "selections": [
        {
          "alias": null,
          "args": null,
          "concreteType": "PageInfo",
          "kind": "LinkedField",
          "name": "pageInfo",
          "plural": false,
          "selections": [
            {
              "alias": null,
              "args": null,
              "kind": "ScalarField",
              "name": "hasNextPage",
              "storageKey": null
            },
            {
              "alias": null,
              "args": null,
              "kind": "ScalarField",
              "name": "endCursor",
              "storageKey": null
            }
          ],
          "storageKey": null
        },
        {
          "alias": null,
          "args": null,
          "concreteType": "MarketplacePurchaseHistoryEdge",
          "kind": "LinkedField",
          "name": "edges",
          "plural": true,
          "selections": [
            {
              "alias": null,
              "args": null,
              "concreteType": "MarketplacePurchaseHistoryDetails",
              "kind": "LinkedField",
              "name": "node",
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
                  "name": "sourceId",
                  "storageKey": null
                },
                {
                  "alias": null,
                  "args": null,
                  "kind": "ScalarField",
                  "name": "sourceType",
                  "storageKey": null
                },
                {
                  "alias": null,
                  "args": null,
                  "kind": "ScalarField",
                  "name": "sourceTypeName",
                  "storageKey": null
                },
                {
                  "alias": null,
                  "args": null,
                  "kind": "ScalarField",
                  "name": "lifecycleState",
                  "storageKey": null
                },
                {
                  "alias": null,
                  "args": null,
                  "kind": "ScalarField",
                  "name": "lifecycleStateName",
                  "storageKey": null
                },
                {
                  "alias": null,
                  "args": null,
                  "kind": "ScalarField",
                  "name": "activityAt",
                  "storageKey": null
                },
                {
                  "alias": null,
                  "args": null,
                  "kind": "ScalarField",
                  "name": "bookingFrom",
                  "storageKey": null
                },
                {
                  "alias": null,
                  "args": null,
                  "kind": "ScalarField",
                  "name": "productTitle",
                  "storageKey": null
                },
                {
                  "alias": null,
                  "args": null,
                  "kind": "ScalarField",
                  "name": "totalAmount",
                  "storageKey": null
                },
                {
                  "alias": null,
                  "args": null,
                  "kind": "ScalarField",
                  "name": "currency",
                  "storageKey": null
                },
                {
                  "alias": null,
                  "args": null,
                  "kind": "ScalarField",
                  "name": "bookingId",
                  "storageKey": null
                },
                {
                  "alias": null,
                  "args": null,
                  "kind": "ScalarField",
                  "name": "creditQuantity",
                  "storageKey": null
                },
                {
                  "alias": null,
                  "args": null,
                  "kind": "ScalarField",
                  "name": "paymentStatus",
                  "storageKey": null
                },
                {
                  "alias": null,
                  "args": null,
                  "concreteType": "MarketplaceRefundDetails",
                  "kind": "LinkedField",
                  "name": "refund",
                  "plural": false,
                  "selections": [
                    {
                      "alias": null,
                      "args": null,
                      "concreteType": "MarketplaceRefundStatusDetails",
                      "kind": "LinkedField",
                      "name": "status",
                      "plural": false,
                      "selections": [
                        {
                          "alias": null,
                          "args": null,
                          "kind": "ScalarField",
                          "name": "name",
                          "storageKey": null
                        }
                      ],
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
                      "name": "currencyToDisplay",
                      "storageKey": null
                    }
                  ],
                  "storageKey": null
                },
                {
                  "alias": null,
                  "args": null,
                  "kind": "ScalarField",
                  "name": "__typename",
                  "storageKey": null
                }
              ],
              "storageKey": null
            },
            {
              "alias": null,
              "args": null,
              "kind": "ScalarField",
              "name": "cursor",
              "storageKey": null
            }
          ],
          "storageKey": null
        }
      ],
      "storageKey": null
    }
  ],
  "type": "Query",
  "abstractKey": null
};
})();

(node as any).hash = "e4056da52faf66df5a2602ea7607c52c";

export default node;
