/* generated using openapi-typescript-codegen -- do not edit */
/* istanbul ignore file */
/* tslint:disable */
/* eslint-disable */
import type { OfferingCode } from '../models/OfferingCode';
import type { ProblemDetails } from '../models/ProblemDetails';
import type { Version } from '../models/Version';
import type { CancelablePromise } from '../core/CancelablePromise';
import type { BaseHttpRequest } from '../core/BaseHttpRequest';
export class OrganizationService {
    constructor(public readonly httpRequest: BaseHttpRequest) {}
    /**
     * return API version
     * @returns Version the version of the API
     * @returns ProblemDetails unexpected error
     * @throws ApiError
     */
    public getVersion(): CancelablePromise<Version | ProblemDetails> {
        return this.httpRequest.request({
            method: 'GET',
            url: '/api/organization/v1/version',
        });
    }
    /**
     * change organization offering by Id
     * @param organizationId
     * @param offeringCode
     * @param xApiKey API Key
     * @returns any the status of changing organization offering
     * @returns ProblemDetails unexpected error
     * @throws ApiError
     */
    public changeOrganizationOfferingById(
        organizationId: string,
        offeringCode: OfferingCode,
        xApiKey: string,
    ): CancelablePromise<any | ProblemDetails> {
        return this.httpRequest.request({
            method: 'PUT',
            url: '/api/organization/v1/{organizationId}/changeOrganizationOfferingById/{offeringCode}',
            path: {
                'organizationId': organizationId,
                'offeringCode': offeringCode,
            },
            headers: {
                'X-API-Key': xApiKey,
            },
        });
    }
    /**
     * change organization offering by custom domain
     * @param customDomain
     * @param offeringCode
     * @param xApiKey API Key
     * @returns any the status of changing organization offering
     * @returns ProblemDetails unexpected error
     * @throws ApiError
     */
    public changeOrganizationOfferingByCustomDomain(
        customDomain: string,
        offeringCode: OfferingCode,
        xApiKey: string,
    ): CancelablePromise<any | ProblemDetails> {
        return this.httpRequest.request({
            method: 'PUT',
            url: '/api/organization/v1/{customDomain}/changeOrganizationOfferingByCustomDomain/{offeringCode}',
            path: {
                'customDomain': customDomain,
                'offeringCode': offeringCode,
            },
            headers: {
                'X-API-Key': xApiKey,
            },
        });
    }
    /**
     * verify organization ownership by id
     * @param organizationId
     * @param xApiKey API Key
     * @returns any the status of verifying organization ownership
     * @returns ProblemDetails unexpected error
     * @throws ApiError
     */
    public verifyOrganizationOwnershipById(
        organizationId: string,
        xApiKey: string,
    ): CancelablePromise<any | ProblemDetails> {
        return this.httpRequest.request({
            method: 'PUT',
            url: '/api/organization/v1/ownership/verifyById/{organizationId}',
            path: {
                'organizationId': organizationId,
            },
            headers: {
                'X-API-Key': xApiKey,
            },
        });
    }
    /**
     * verify organization ownership by custom domain
     * @param customDomain
     * @param xApiKey API Key
     * @returns any the status of verifying organization ownership
     * @returns ProblemDetails unexpected error
     * @throws ApiError
     */
    public verifyOrganizationOwnershipByCustomDomain(
        customDomain: string,
        xApiKey: string,
    ): CancelablePromise<any | ProblemDetails> {
        return this.httpRequest.request({
            method: 'PUT',
            url: '/api/organization/v1/ownership/verifyByCustomDomain/{customDomain}',
            path: {
                'customDomain': customDomain,
            },
            headers: {
                'X-API-Key': xApiKey,
            },
        });
    }
    /**
     * generate an admin consent Url for the given tenant
     * @returns void
     * @throws ApiError
     */
    public azureTenantAdminConsentUrl(): CancelablePromise<void> {
        return this.httpRequest.request({
            method: 'GET',
            url: '/api/organization/v1/azure-tenant-admin-consent-url',
            errors: {
                302: `redirect status response code`,
            },
        });
    }
    /**
     * OnBoard a tenant
     * @param tenant
     * @param adminConsent
     * @param state
     * @param error
     * @param errorDescription
     * @returns any onboarding response
     * @throws ApiError
     */
    public onboardAzureTenant(
        tenant: string,
        adminConsent: boolean,
        state: string,
        error?: string,
        errorDescription?: string,
    ): CancelablePromise<any> {
        return this.httpRequest.request({
            method: 'GET',
            url: '/api/organization/v1/onboard-azure-tenant',
            query: {
                'tenant': tenant,
                'admin_consent': adminConsent,
                'state': state,
                'error': error,
                'error_description': errorDescription,
            },
        });
    }
    /**
     * sso acs
     * @returns any Sso Saml Acs
     * @returns ProblemDetails unexpected error
     * @throws ApiError
     */
    public ssoSamlAcs(): CancelablePromise<any | ProblemDetails> {
        return this.httpRequest.request({
            method: 'POST',
            url: '/api/organization/v1/sso/saml/acs',
        });
    }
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
    /**
     * return OrganizationStripeConnectAccount onboarding refresh URL
     * @param code
     * @returns any should never be returned
     * @returns ProblemDetails unexpected error
     * @throws ApiError
     */
    public refreshOrganizationStripeConnectAccountOnboarding(
        code: string,
    ): CancelablePromise<any | ProblemDetails> {
        return this.httpRequest.request({
            method: 'GET',
            url: '/api/organization/v1/organization-stripe-connect-account/refresh-onboarding-url',
            query: {
                'code': code,
            },
            errors: {
                302: `redirect to OrganizationStripeConnectAccounts new onboarding URL`,
            },
        });
    }
    /**
     * Stripe Platform Account Webhook
     * @param stripeSignature Stripe webhook signature
     * @returns any the status of processing the Stripe Platform Account event
     * @returns ProblemDetails unexpected error
     * @throws ApiError
     */
    public processStripePlatformAccountEvent(
        stripeSignature?: string,
    ): CancelablePromise<any | ProblemDetails> {
        return this.httpRequest.request({
            method: 'POST',
            url: '/api/organization/v1/stripe/platform/account/webhook',
            headers: {
                'Stripe-Signature': stripeSignature,
            },
        });
    }
    /**
     * Stripe Connect Account Webhook
     * @param stripeSignature Stripe webhook signature
     * @returns any the status of processing the Stripe Connect Account event
     * @returns ProblemDetails unexpected error
     * @throws ApiError
     */
    public processStripeConnectAccountEvent(
        stripeSignature?: string,
    ): CancelablePromise<any | ProblemDetails> {
        return this.httpRequest.request({
            method: 'POST',
            url: '/api/organization/v1/stripe/connect/account/webhook',
            headers: {
                'Stripe-Signature': stripeSignature,
            },
        });
    }
    /**
     * Stripe Connect Account OAuth Callback
     * @param code An authorization code you can use in the next call to get an access token for your user. This can only be used once and expires in 5 minutes.
     * @param scope read_write or read_only, depending what you passed on the initial GET request.
     * @param state The value of the state parameter you provided on the initial GET request.
     * @returns any the status of processing the Stripe Connect Account event
     * @returns ProblemDetails unexpected error
     * @throws ApiError
     */
    public stripeConnectAccountOAuthCallback(
        code: string,
        scope: string,
        state: string,
    ): CancelablePromise<any | ProblemDetails> {
        return this.httpRequest.request({
            method: 'GET',
            url: '/api/organization/v1/stripe/connect/account/oauth/callback',
            query: {
                'code': code,
                'scope': scope,
                'state': state,
            },
        });
    }
    /**
     * Xero OAuth start
     * @param organizationId
     * @param organizationCustomDomain
     * @returns void
     * @throws ApiError
     */
    public startXeroOAuth(
        organizationId?: string,
        organizationCustomDomain?: string,
    ): CancelablePromise<void> {
        return this.httpRequest.request({
            method: 'GET',
            url: '/api/organization/v1/xero/oauth/start',
            query: {
                'organizationId': organizationId,
                'organizationCustomDomain': organizationCustomDomain,
            },
            errors: {
                302: `redirect to Xero consent page`,
            },
        });
    }
    /**
     * Xero OAuth callback
     * @param code
     * @param state
     * @returns void
     * @throws ApiError
     */
    public xeroOAuthCallback(
        code: string,
        state: string,
    ): CancelablePromise<void> {
        return this.httpRequest.request({
            method: 'GET',
            url: '/api/organization/v1/xero/oauth/callback',
            query: {
                'code': code,
                'state': state,
            },
            errors: {
                302: `redirect back to organization marketplace setup`,
            },
        });
    }
}
