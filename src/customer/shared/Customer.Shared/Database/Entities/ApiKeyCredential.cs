using Api.Shared.Services;
using Enterprise.Shared.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Customer.Shared.Database.Entities;

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
public class ApiKeyCredential : EntityBase
{
    public string PublicKeyId { get; set; }
    public string EncryptedSecret { get; set; }
    public string Verifier { get; set; }
    public string Label { get; set; }
    public DateTimeOffset? ExpiresAt { get; set; }
    public DateTimeOffset? RevokedAt { get; set; }

    // ReSharper disable once EntityFramework.ModelValidation.UnlimitedStringLength
    public string IdentityId { get; set; }
    public virtual Identity Identity { get; set; }
}
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.

public class ApiKeyCredentialConfiguration : IEntityTypeConfiguration<ApiKeyCredential>
{
    public void Configure(EntityTypeBuilder<ApiKeyCredential> builder)
    {
        builder.ConfigureEntityBase();

        builder.Property(item => item.PublicKeyId).HasMaxLength(Constants.MaxApiKeyPublicKeyIdLength);
        builder.Property(item => item.EncryptedSecret).HasMaxLength(Constants.MaxApiKeyEncryptedSecretLength);
        builder.Property(item => item.Verifier).HasMaxLength(Constants.MaxApiKeyVerifierLength);
        builder.Property(item => item.Label).HasMaxLength(Constants.MaxApiKeyLabelLength);

        builder.HasOne(item => item.Identity).WithOne(item => item.ApiKeyCredential).HasForeignKey<ApiKeyCredential>(item => item.IdentityId);

        builder.HasIndex(item => item.PublicKeyId).IsUnique();
        builder.HasIndex(item => item.Verifier).IsUnique();
        builder.HasIndex(item => item.IdentityId).IsUnique();
    }
}
