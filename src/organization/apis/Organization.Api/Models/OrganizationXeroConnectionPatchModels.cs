using Api.Shared.Services.Models;
using HotChocolate;

namespace Organization.Api.Models;

[GraphQLName("OrganizationXeroConnectionPatchField")]
[GraphQLDescription("Detailed information about organization xero connection patch field.")]
public enum OrganizationXeroConnectionPatchField
{
    [GraphQLDescription("Tenant id.")]
    TenantId,

    [GraphQLDescription("Tenant name.")]
    TenantName,

    [GraphQLDescription("Billing mode.")]
    BillingMode,

    [GraphQLDescription("Scopes.")]
    Scopes,

    [GraphQLDescription("Is active.")]
    IsActive,

    [GraphQLDescription("Send invoices via xero.")]
    SendInvoicesViaXero,

    [GraphQLDescription("Auto reconcile payments.")]
    AutoReconcilePayments,

    [GraphQLDescription("Default sales account code.")]
    DefaultSalesAccountCode,

    [GraphQLDescription("Default receivables account code.")]
    DefaultReceivablesAccountCode,

    [GraphQLDescription("Default tracking category1.")]
    DefaultTrackingCategory1,

    [GraphQLDescription("Default tracking category2.")]
    DefaultTrackingCategory2,

    [GraphQLDescription("Default branding theme id.")]
    DefaultBrandingThemeId,

    [GraphQLDescription("Default reference prefix.")]
    DefaultReferencePrefix,
}

public record OrganizationXeroConnectionPatchRequest(
    string? OrganizationId,
    string? OrganizationCustomDomain,
    IReadOnlySet<OrganizationXeroConnectionPatchField> FieldsToUpdate,
    string? TenantId,
    string? TenantName,
    OrganizationXeroBillingMode? BillingMode,
    string? Scopes,
    bool? IsActive,
    bool? SendInvoicesViaXero,
    bool? AutoReconcilePayments,
    string? DefaultSalesAccountCode,
    string? DefaultReceivablesAccountCode,
    string? DefaultTrackingCategory1,
    string? DefaultTrackingCategory2,
    string? DefaultBrandingThemeId,
    string? DefaultReferencePrefix);
