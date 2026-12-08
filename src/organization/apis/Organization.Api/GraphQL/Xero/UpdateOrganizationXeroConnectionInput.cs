using Api.Shared.Services.Models;
using HotChocolate;
using Organization.Api.Models;

namespace Organization.Api.GraphQL.Xero;

[GraphQLName("UpdateOrganizationXeroConnectionInput")]
[GraphQLDescription("Input values for update organization xero connection operations.")]
public class UpdateOrganizationXeroConnectionInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Identifier of the organization to which the request applies.")]
    [GraphQLName("organizationId")]
    public string? OrganizationId { get; set; }


    [GraphQLDescription("Organization custom domain used to scope the request.")]
    [GraphQLName("organizationCustomDomain")]
    public string? OrganizationCustomDomain { get; set; }


    [GraphQLDescription("Fields to update; omitted fields retain their current values.")]
    [GraphQLName("fieldsToUpdate")]
    public HashSet<OrganizationXeroConnectionPatchField> FieldsToUpdate { get; set; } = [];


    [GraphQLDescription("Tenant id value to set on the update organization xero connection request.")]
    [GraphQLName("tenantId")]
    public string? TenantId { get; set; }


    [GraphQLDescription("Tenant name value to set on the update organization xero connection request.")]
    [GraphQLName("tenantName")]
    public string? TenantName { get; set; }


    [GraphQLDescription("Billing mode value to set on the update organization xero connection request.")]
    [GraphQLName("billingMode")]
    public OrganizationXeroBillingMode? BillingMode { get; set; }


    [GraphQLDescription("Scopes value to set on the update organization xero connection request.")]
    [GraphQLName("scopes")]
    public string? Scopes { get; set; }


    [GraphQLDescription("Is active value to set on the update organization xero connection request.")]
    [GraphQLName("isActive")]
    public bool? IsActive { get; set; }


    [GraphQLDescription("Send invoices via xero value to set on the update organization xero connection request.")]
    [GraphQLName("sendInvoicesViaXero")]
    public bool? SendInvoicesViaXero { get; set; }


    [GraphQLDescription("Auto reconcile payments value to set on the update organization xero connection request.")]
    [GraphQLName("autoReconcilePayments")]
    public bool? AutoReconcilePayments { get; set; }


    [GraphQLDescription("Default sales account code value to set on the update organization xero connection request.")]
    [GraphQLName("defaultSalesAccountCode")]
    public string? DefaultSalesAccountCode { get; set; }


    [GraphQLDescription("Default receivables account code value to set on the update organization xero connection request.")]
    [GraphQLName("defaultReceivablesAccountCode")]
    public string? DefaultReceivablesAccountCode { get; set; }


    [GraphQLDescription("Default tracking category1 value to set on the update organization xero connection request.")]
    [GraphQLName("defaultTrackingCategory1")]
    public string? DefaultTrackingCategory1 { get; set; }


    [GraphQLDescription("Default tracking category2 value to set on the update organization xero connection request.")]
    [GraphQLName("defaultTrackingCategory2")]
    public string? DefaultTrackingCategory2 { get; set; }


    [GraphQLDescription("Default branding theme id value to set on the update organization xero connection request.")]
    [GraphQLName("defaultBrandingThemeId")]
    public string? DefaultBrandingThemeId { get; set; }


    [GraphQLDescription("Default reference prefix value to set on the update organization xero connection request.")]
    [GraphQLName("defaultReferencePrefix")]
    public string? DefaultReferencePrefix { get; set; }
}
