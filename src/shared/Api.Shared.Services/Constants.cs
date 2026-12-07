namespace Api.Shared.Services;

public static class Constants
{
    public const int MaxVerifiableTokenLength = 200;

    public const int MaxPersonTitleLength = 100;

    public const int MaxPersonDesignationLength = 100;

    public const int MaxGivenNameLength = 100;

    public const int MaxMiddleNameLength = 100;

    public const int MaxFamilyNameLength = 100;

    public const int MaxPersonNameLength = MaxGivenNameLength + MaxGivenNameLength + MaxFamilyNameLength;

    public const int MaxUrlLength = 2000;

    public const int MaxContentTypeLength = 100;

    public const int MaxTimezoneLength = 64;

    public const int MaxLocaleLength = 32;

    public const int MaxPhoneNumberLength = 64;

    public const int MaxEmailLength = 64 + 1 + 255; // RFC 5321 and RFC 5322

    public const int MaxDescriptionLength = 100000;

    public const int MaxCorrelationIdLength = 200;

    public const int MaxOrganizationCustomDomainLength = 63;
    public const int MaxOrganizationNameLength = 200;
    public const int MaxOrganizationIndustryMainCategoryNameLength = 100;
    public const int MaxOrganizationIndustrySubCategoryNameLength = 100;

    public const int MaxLocationNameLength = 2000;
    public const int MaxLocationRestrictedInformationTitleLength = 200;
    public const int MaxLocationRestrictedInformationCategoryLength = 50;
    public const int MaxLocationRestrictedInformationContentLength = 100000;
    public const int MaxResourceNameLength = 200;
    public const int MaxResourceAvailabilityClassificationLength = 32;

    public const int MaxBrandingThemeLength = 200;
    public const int MaxTagNameLength = 100;
    public const int MaxTagDescriptionLength = 1000;
    public const int MaxTagTypeLength = 50;
    public const int MaxColorValueLength = 32;

    public const int MaxOsmTypeLength = 20;
    public const int MaxOsmIdLength = 1000;
    public const int MaxPlaceIdLength = 1000;

    public const int MaxFormattedAddressLength = 1000;
    public const int MaxAddressLineLength = 200;
    public const int MaxSuburbLength = 100;
    public const int MaxCityLength = 100;
    public const int MaxProvinceLength = 100;
    public const int MaxZipcodeLength = 20;
    public const int MaxCountryLength = 100;
    public const int MaxCountryCodeLength = 20;
    public const int MaxCurrencyLength = 20;
    public const int MaxTermsOfUseLength = 10000;
    public const int MaxCatalogVersionLength = 64;

    public const int StripeCustomerIdLength = 200;

    public const int MaxTeamNameLength = 2000;
    public const int MaxTenantNameLength = 200;

    public const int MaxBookingNotesLength = 1000;

    public const int MaxAzureTeamNameLength = 1000;
    public const int MaxAzureTeamChannelNameLength = 1000;

    public const int MaxSsoEntityIdLength = 200;

    public const int MaxRoleLength = 32;

    public const int MaxInvitationStatusLength = 32;
    public const int MaxBookingCategoryLength = 100;
    public const int MaxBookingChannelLength = 100;
    public const int MaxBookingPaymentStatusLength = 32;
    public const int MaxBookingMethodLength = 32;

    public const int MaxOrganizationMemberStatusLength = 64;
    public const int MaxTeamMemberStatusLength = 64;

    public const int MaxFeedbackLength = 10240;
    public const int MaxFeedbackChannelLength = 32;

    public const int MaxLocationTypeLength = 50;

    public const int MaxOrganizationTypeLength = 50;
    public const int MaxOrganizationBillingCycleLength = 20;

    public const int MaxPersonalInformationVisibilityLength = 50;

    public const int MaxStripeConnectAccountIdLength = 100;
    public const int MaxStripeConnectAccountNameLength = 200;
    public const int MaxStripeConnectAccountTypeLength = 50;
    public const int MaxStripeCapabilitiesStatusLength = 50;
    public const int MaxStripeCurrencyLength = 10;
    public const int MaxStripeConnectAccountCompanyNameLength = 200;
    public const int MaxStripeBusinessTypeLength = 50;
    public const int MaxStripeConnectAccountRefreshCodeLength = 50;

    public const int MaxStripeSetupIntentIdLength = 100;
    public const int MaxStripePaymentMethodIdLength = 100;
    public const int MaxStripeCardBrandLength = 20;
    public const int MaxStripeCardCountryLength = 10;
    public const int MaxStripeCardDescriptionLength = 200;
    public const int MaxStripeCardFingerprintLength = 20;
    public const int MaxStripeCardFundingLength = 50;
    public const int MaxStripeCardIssuerLength = 20;
    public const int MaxStripeCardLastFourDigitLength = 10;
    public const int MaxStripeProductIdLength = 100;
    public const int MaxStripePriceIdLength = 100;
    public const int MaxStripeCheckoutSessionIdLength = 100;
    public const int MaxMembershipTermLength = 100;
    public const int MaxProductPricingBillingModeLength = 32;
    public const int MaxMarketplaceBookingSubscriptionStatusLength = 32;
    public const int MaxCreditLedgerActorOrSourceLength = 256;
    public const int MaxCreditLedgerTransactionTypeLength = 32;

    public const int MaxFloorPlanNameLength = 100;

    public const int MaxOrganizationBankAccountNameLength = 200;
    public const int MaxOrganizationBankNameLength = 100;
    public const int MaxOrganizationAccountHolderNameLength = 200;
    public const int MaxOrganizationAccountNumberLength = 100;

    public const int MaxInvoiceNumberLength = 100;
    public const int MaxTaxDetailsTaxIdLength = 100;
    public const int MaxAccountingProviderLength = 32;
    public const int MaxAccountingEntityTypeLength = 64;
    public const int MaxAccountingStatusLength = 64;
    public const int MaxAccountingAccountCodeLength = 50;
    public const int MaxAccountingReferencePrefixLength = 100;
    public const int MaxAccountingScopesLength = 4000;
    public const int MaxAccountingErrorLength = 10000;
    public const int MaxEncryptedTokenLength = 10000;
    public const int MaxXeroTenantIdLength = 100;
    public const int MaxXeroBillingModeLength = 50;
    public const int MaxLocalEntityLength = 200;
    public const int MaxExternalContactIdLength = 200;
    public const int MaxExternalInvoiceIdLength = 200;
    public const int MaxSourcePaymentReferenceLength = 200;
    public const int MaxExternalRefundIdLength = 200;
    public const int MaxExternalPaymentRefundIdLength = 200;
    public const int MaxFailureKeyLength = 200;
    public const int MaxExternalPaymentIdLength = 200;
    public const int MaxExternalDeliverKeyLength = 200;
    public const int MaxRecipientKeyLength = 200;

    public const int MaxRefundCorrelationIdLength = 128;
    public const int MaxRefundProviderLength = 64;
    public const int MaxRefundExternalIdLength = 256;
    public const int MaxRefundResolutionReasonLength = 2000;
    public const int MaxRefundNotificationRecipientIdLength = 200;
    public const int MaxRefundIdempotencyKeyLength = 256;
    public const int MaxRefundTimezoneIdLength = 128;
    public const int MaxRefundBankTransferReferenceLength = 256;
    public const int MaxRefundStripeAccountIdLength = 128;
    public const int MaxRefundStripeTransferIdLength = 128;
    public const int MaxRefundStripeChargeIdLength = 128;
    public const int MaxRefundStripePaymentIntentIdLength = 128;
    public const int MaxRefundLeaseOwnerLength = 256;
    public const int MaxRefundNotificationStatusLength = 64;
    public const int MaxStripePayoutStatusLength = 64;
    public const int MaxStripePayoutFailureMessageLength = 2000;

    public const int DefaultMaxAllowedResourcesLockTimePaidViaCard = 5; // Default to 5 minutes
    public const int DefaultMaxAllowedResourcesLockTimePaidViaBankTransfer = 30 * 24 * 60; // Default to 30 days
    public const int MaxCustomerTypeLength = 20;
    public const int MaxIdentityKindLength = 20;
    public const int MaxApiKeyPublicKeyIdLength = 100;
    public const int MaxApiKeyEncryptedSecretLength = 2048;
    public const int MaxApiKeyVerifierLength = 64;
    public const int MaxApiKeyLabelLength = 100;
    public const int MaxProductTypeLength = 20;
    public const int MaxRecurringBookingFrequencyLength = 10;
    public const int MaxRecurringBookingEndTypeLength = 10;

    public const string SkedularPublicLocationsCustomDomainName = "skedularpubliclocations";
}

public static class AccountingProviderConstants
{
    public const string Xero = "Xero";
    public const string Skedular = "Skedular";
}

public static class AccountingEntityTypeConstants
{
    public const string Customer = "Customer";
    public const string MarketplaceBooking = "MarketplaceBooking";
    public const string RecurringBooking = "RecurringBooking";
    public const string EntitlementPurchase = "EntitlementPurchase";
    public const string OrganizationArrearsInvoice = "OrganizationArrearsInvoice";
}

public static class AccountingStatusConstants
{
    public const string PendingExport = "PendingExport";
    public const string Exported = "Exported";
    public const string Sent = "Sent";
    public const string Paid = "Paid";
    public const string Failed = "Failed";
    public const string Cancelled = "Cancelled";
}
