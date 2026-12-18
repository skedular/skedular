/* generated using openapi-typescript-codegen -- do not edit */
/* istanbul ignore file */
/* tslint:disable */
/* eslint-disable */
import type { ProblemDetails } from '../models/ProblemDetails';
import type { CancelablePromise } from '../core/CancelablePromise';
import type { BaseHttpRequest } from '../core/BaseHttpRequest';
export class PaymentMethodService {
    constructor(public readonly httpRequest: BaseHttpRequest) {}
    /**
     * add payment method
     * @param setupIntent
     * @param setupIntentClientSecret
     * @param redirectStatus
     * @param redirectTo
     * @returns any the readiness status
     * @returns ProblemDetails unexpected error
     * @throws ApiError
     */
    public addPaymentMethod(
        setupIntent: string,
        setupIntentClientSecret: string,
        redirectStatus: string,
        redirectTo?: string | null,
    ): CancelablePromise<any | ProblemDetails> {
        return this.httpRequest.request({
            method: 'GET',
            url: '/api/organization/v1/add-payment-method',
            query: {
                'setup_intent': setupIntent,
                'setup_intent_client_secret': setupIntentClientSecret,
                'redirect_status': redirectStatus,
                'redirect_to': redirectTo,
            },
        });
    }
}
