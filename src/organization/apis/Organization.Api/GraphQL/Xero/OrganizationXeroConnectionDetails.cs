using Api.Shared.Services.Models;
using Enterprise.Shared.GraphQL.Types;
using HotChocolate;

namespace Organization.Api.GraphQL.Xero;

[GraphQLName("OrganizationXeroConnection")]
[GraphQLDescription("Xero connection settings and synchronization state for an organization.")]
public class OrganizationXeroConnectionDetails : Node
{
    [GraphQLDescription("Xero tenant identifier linked to the organization.")]
    [GraphQLName("tenantId")]
    public string TenantId { get; set; } = string.Empty;

    [GraphQLDescription("Display name of the linked Xero tenant.")]
    [GraphQLName("tenantName")]
    public string TenantName { get; set; } = string.Empty;

    [GraphQLDescription("Billing mode used for invoices exported to Xero.")]
    [GraphQLName("billingMode")]
    public OrganizationXeroBillingMode BillingMode { get; set; }

    [GraphQLDescription("OAuth scopes granted to the Xero connection.")]
    [GraphQLName("scopes")]
    public string? Scopes { get; set; }

    [GraphQLDescription("Whether the Xero connection is active.")]
    [GraphQLName("isActive")]
    public bool IsActive { get; set; }

    [GraphQLDescription("Whether booking invoices are sent through Xero.")]
    [GraphQLName("sendInvoicesViaXero")]
    public bool SendInvoicesViaXero { get; set; }

    [GraphQLDescription("Whether Xero payments are reconciled automatically.")]
    [GraphQLName("autoReconcilePayments")]
    public bool AutoReconcilePayments { get; set; }

    [GraphQLDescription("Default Xero sales account code for exported invoices.")]
    [GraphQLName("defaultSalesAccountCode")]
    public string? DefaultSalesAccountCode { get; set; }

    [GraphQLDescription("Default Xero receivables account code for exported invoices.")]
    [GraphQLName("defaultReceivablesAccountCode")]
    public string? DefaultReceivablesAccountCode { get; set; }

    [GraphQLDescription("Default first Xero tracking category for exported invoices.")]
    [GraphQLName("defaultTrackingCategory1")]
    public string? DefaultTrackingCategory1 { get; set; }

    [GraphQLDescription("Default second Xero tracking category for exported invoices.")]
    [GraphQLName("defaultTrackingCategory2")]
    public string? DefaultTrackingCategory2 { get; set; }

    [GraphQLDescription("Default Xero branding theme identifier for exported invoices.")]
    [GraphQLName("defaultBrandingThemeId")]
    public string? DefaultBrandingThemeId { get; set; }

    [GraphQLDescription("Prefix applied to references on exported invoices.")]
    [GraphQLName("defaultReferencePrefix")]
    public string? DefaultReferencePrefix { get; set; }

    [GraphQLDescription("Expiration time of the current Xero access token.")]
    [GraphQLName("accessTokenExpiresAt")]
    public DateTimeOffset? AccessTokenExpiresAt { get; set; }

    [GraphQLDescription("Expiration time of the current Xero refresh token.")]
    [GraphQLName("refreshTokenExpiresAt")]
    public DateTimeOffset? RefreshTokenExpiresAt { get; set; }

    [GraphQLDescription("Time of the most recent successful Xero synchronization.")]
    [GraphQLName("lastSuccessfulSyncAt")]
    public DateTimeOffset? LastSuccessfulSyncAt { get; set; }

    [GraphQLDescription("Most recent Xero synchronization error, if one occurred.")]
    [GraphQLName("lastError")]
    public string? LastError { get; set; }

    [GraphQLDescription("Whether an access token is stored for the connection.")]
    [GraphQLName("hasAccessToken")]
    public bool HasAccessToken { get; set; }

    [GraphQLDescription("Whether a refresh token is stored for the connection.")]
    [GraphQLName("hasRefreshToken")]
    public bool HasRefreshToken { get; set; }
}
