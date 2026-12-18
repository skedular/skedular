/* generated using openapi-typescript-codegen -- do not edit */
/* istanbul ignore file */
/* tslint:disable */
/* eslint-disable */
import type { ProblemDetails } from '../models/ProblemDetails';
import type { CancelablePromise } from '../core/CancelablePromise';
import type { BaseHttpRequest } from '../core/BaseHttpRequest';
export class AnalyticsService {
    constructor(public readonly httpRequest: BaseHttpRequest) {}
    /**
     * regenerate all organizations daily analytics
     * @returns any the status of regenerating all organizations daily analytics
     * @returns ProblemDetails unexpected error
     * @throws ApiError
     */
    public regenerateAllDailyAnalytics(): CancelablePromise<any | ProblemDetails> {
        return this.httpRequest.request({
            method: 'PUT',
            url: '/api/organization/v1/analytics/regenerate-all-daily-analytics',
        });
    }
    /**
     * regenerate organization daily analytics
     * @param customDomain
     * @returns any the status of regenerating organization daily analytics
     * @returns ProblemDetails unexpected error
     * @throws ApiError
     */
    public regenerateDailyAnalytics(
        customDomain: string,
    ): CancelablePromise<any | ProblemDetails> {
        return this.httpRequest.request({
            method: 'PUT',
            url: '/api/organization/v1/analytics/{customDomain}/regenerate-daily-analytics',
            path: {
                'customDomain': customDomain,
            },
        });
    }
}
