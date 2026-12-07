using Enterprise.Shared.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Slack.Shared.Database.Entities;

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
public class ApiKeyCredential : ReplicatedEntityBase
{
    public string PublicKeyId { get; set; }
    public string Verifier { get; set; }
    public DateTimeOffset? ExpiresAt { get; set; }

    // ReSharper disable once EntityFramework.ModelValidation.UnlimitedStringLength
    public string IdentityId { get; set; }
    public virtual Identity Identity { get; set; }
}
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.

public class ApiKeyCredentialConfiguration : IEntityTypeConfiguration<ApiKeyCredential>
{
    public void Configure(EntityTypeBuilder<ApiKeyCredential> builder)
    {
        builder.ConfigureReplicatedEntityBase();

        builder.Property(item => item.PublicKeyId).HasMaxLength(Api.Shared.Services.Constants.MaxApiKeyPublicKeyIdLength);
        builder.Property(item => item.Verifier).HasMaxLength(Api.Shared.Services.Constants.MaxApiKeyVerifierLength);

        builder.HasOne(item => item.Identity).WithOne(item => item.ApiKeyCredential).HasForeignKey<ApiKeyCredential>(item => item.IdentityId);

        builder.HasIndex(item => item.IdentityId).IsUnique();
        builder.HasIndex(item => item.PublicKeyId).IsUnique();
        builder.HasIndex(item => item.Verifier).IsUnique();
    }
}
