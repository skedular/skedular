using Api.Shared.Services;
using Api.Shared.Services.Models;
using Enterprise.Shared.Database;
using HotChocolate;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Organization.Shared.Database.Entities;

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
[GraphQLDescription("Paginated organization xero results with page information.")]
public class OrganizationXeroConnection : EntityBase
{
    [GraphQLDescription("Tenant id for the organization xero connection.")]
    public string TenantId { get; set; }

    [GraphQLDescription("Tenant name for the organization xero connection.")]
    public string TenantName { get; set; }

    [GraphQLDescription("Billing mode for the organization xero connection.")]
    public string BillingMode { get; set; }

    [GraphQLDescription("Scopes for the organization xero connection.")]
    public string? Scopes { get; set; }

    [GraphQLDescription("Whether the organization xero connection is active.")]
    public bool IsActive { get; set; }

    [GraphQLDescription("Send invoices via xero for the organization xero connection.")]
    public bool SendInvoicesViaXero { get; set; }

    [GraphQLDescription("Whether payments for the organization xero connection are reconciled automatically.")]
    public bool AutoReconcilePayments { get; set; }

    [GraphQLDescription("Default sales account code for the organization xero connection.")]
    public string? DefaultSalesAccountCode { get; set; }

    [GraphQLDescription("Default receivables account code for the organization xero connection.")]
    public string? DefaultReceivablesAccountCode { get; set; }

    [GraphQLDescription("Default tracking category1 for the organization xero connection.")]
    public string? DefaultTrackingCategory1 { get; set; }

    [GraphQLDescription("Default tracking category2 for the organization xero connection.")]
    public string? DefaultTrackingCategory2 { get; set; }

    [GraphQLDescription("Default branding theme id for the organization xero connection.")]
    public string? DefaultBrandingThemeId { get; set; }

    [GraphQLDescription("Default reference prefix for the organization xero connection.")]
    public string? DefaultReferencePrefix { get; set; }

    public string? AccessTokenEncrypted { get; set; }
    public string? RefreshTokenEncrypted { get; set; }

    [GraphQLDescription("Access token expires at for the organization xero connection.")]
    public DateTimeOffset? AccessTokenExpiresAt { get; set; }

    [GraphQLDescription("Refresh token expires at for the organization xero connection.")]
    public DateTimeOffset? RefreshTokenExpiresAt { get; set; }

    [GraphQLDescription("Last successful sync at for the organization xero connection.")]
    public DateTimeOffset? LastSuccessfulSyncAt { get; set; }

    [GraphQLDescription("Last error for the organization xero connection.")]
    public string? LastError { get; set; }

    // ReSharper disable once EntityFramework.ModelValidation.UnlimitedStringLength
    public string? OrganizationId { get; set; }
    public virtual Organization Organization { get; set; }
}
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.

public class OrganizationXeroConnectionConfiguration : IEntityTypeConfiguration<OrganizationXeroConnection>
{
    public void Configure(EntityTypeBuilder<OrganizationXeroConnection> builder)
    {
        builder.ConfigureEntityBase();

        builder.Property(item => item.TenantId).HasMaxLength(Constants.MaxXeroTenantIdLength);
        builder.Property(item => item.TenantName).HasMaxLength(Constants.MaxTenantNameLength);
        builder.Property(item => item.BillingMode)
            .HasMaxLength(Constants.MaxXeroBillingModeLength)
            .HasDefaultValue(XeroBillingModeConstants.Disabled);
        builder.Property(item => item.Scopes).HasMaxLength(Constants.MaxAccountingScopesLength);
        builder.Property(item => item.IsActive).HasDefaultValue(false);
        builder.Property(item => item.SendInvoicesViaXero).HasDefaultValue(true);
        builder.Property(item => item.AutoReconcilePayments).HasDefaultValue(true);
        builder.Property(item => item.DefaultSalesAccountCode).HasMaxLength(Constants.MaxAccountingAccountCodeLength);
        builder.Property(item => item.DefaultReceivablesAccountCode).HasMaxLength(Constants.MaxAccountingAccountCodeLength);
        builder.Property(item => item.DefaultTrackingCategory1).HasMaxLength(Constants.MaxTagNameLength);
        builder.Property(item => item.DefaultTrackingCategory2).HasMaxLength(Constants.MaxTagNameLength);
        builder.Property(item => item.DefaultBrandingThemeId).HasMaxLength(Constants.MaxBrandingThemeLength);
        builder.Property(item => item.DefaultReferencePrefix).HasMaxLength(Constants.MaxAccountingReferencePrefixLength);
        builder.Property(item => item.AccessTokenEncrypted).HasMaxLength(Constants.MaxEncryptedTokenLength);
        builder.Property(item => item.RefreshTokenEncrypted).HasMaxLength(Constants.MaxEncryptedTokenLength);
        builder.Property(item => item.LastError).HasMaxLength(Constants.MaxAccountingErrorLength);

        builder
            .HasOne(item => item.Organization)
            .WithOne(item => item.OrganizationXeroConnection)
            .HasForeignKey<OrganizationXeroConnection>(item => item.OrganizationId);

        builder.HasIndex(item => item.OrganizationId).IsUnique();
        builder.HasIndex(item => item.TenantId);
        builder.HasIndex(item => item.BillingMode);
        builder.HasIndex(item => item.IsActive);
    }
}
