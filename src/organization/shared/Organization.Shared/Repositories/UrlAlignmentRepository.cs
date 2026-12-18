using Api.Shared.Services.UrlAlignment;
using Microsoft.EntityFrameworkCore;
using Organization.Shared.Database;
using Entities = Organization.Shared.Database.Entities;

namespace Organization.Shared.Repositories;

public class UrlAlignmentRepository(IDbContextFactory<OrganizationDbContext> contextFactory)
    : UrlAlignmentRepositoryBase<OrganizationDbContext>(contextFactory), IUrlAlignmentMigration
{
    public async Task<int> MigrateAsync(CancellationToken cancellationToken)
    {
        var updated = 0;
        updated += await MigrateEntitiesAsync<Entities.Organization>(
            entity => entity.LogoUrl != null || entity.FeatureImages != null,
            entity =>
            {
                entity.LogoUrl = LegacyApiUrlAlignment.Align(entity.LogoUrl);
                entity.FeatureImages = LegacyApiUrlAlignment.Align(entity.FeatureImages);
            },
            cancellationToken);
        updated += await MigrateEntitiesAsync<Entities.Customer>(
            entity => entity.PhotoUrl != null || entity.PhotoUrl24 != null || entity.PhotoUrl32 != null || entity.PhotoUrl48 != null ||
                      entity.PhotoUrl72 != null || entity.PhotoUrl192 != null || entity.PhotoUrl512 != null,
            entity =>
            {
                entity.PhotoUrl = LegacyApiUrlAlignment.Align(entity.PhotoUrl);
                entity.PhotoUrl24 = LegacyApiUrlAlignment.Align(entity.PhotoUrl24);
                entity.PhotoUrl32 = LegacyApiUrlAlignment.Align(entity.PhotoUrl32);
                entity.PhotoUrl48 = LegacyApiUrlAlignment.Align(entity.PhotoUrl48);
                entity.PhotoUrl72 = LegacyApiUrlAlignment.Align(entity.PhotoUrl72);
                entity.PhotoUrl192 = LegacyApiUrlAlignment.Align(entity.PhotoUrl192);
                entity.PhotoUrl512 = LegacyApiUrlAlignment.Align(entity.PhotoUrl512);
            },
            cancellationToken);
        updated += await MigrateEntitiesAsync<Entities.AzureTenantMember>(
            entity => entity.PhotoUrl != null || entity.PhotoUrl48 != null || entity.PhotoUrl64 != null || entity.PhotoUrl96 != null ||
                      entity.PhotoUrl120 != null || entity.PhotoUrl240 != null || entity.PhotoUrl360 != null || entity.PhotoUrl432 != null ||
                      entity.PhotoUrl504 != null || entity.PhotoUrl648 != null,
            entity =>
            {
                entity.PhotoUrl = LegacyApiUrlAlignment.Align(entity.PhotoUrl);
                entity.PhotoUrl48 = LegacyApiUrlAlignment.Align(entity.PhotoUrl48);
                entity.PhotoUrl64 = LegacyApiUrlAlignment.Align(entity.PhotoUrl64);
                entity.PhotoUrl96 = LegacyApiUrlAlignment.Align(entity.PhotoUrl96);
                entity.PhotoUrl120 = LegacyApiUrlAlignment.Align(entity.PhotoUrl120);
                entity.PhotoUrl240 = LegacyApiUrlAlignment.Align(entity.PhotoUrl240);
                entity.PhotoUrl360 = LegacyApiUrlAlignment.Align(entity.PhotoUrl360);
                entity.PhotoUrl432 = LegacyApiUrlAlignment.Align(entity.PhotoUrl432);
                entity.PhotoUrl504 = LegacyApiUrlAlignment.Align(entity.PhotoUrl504);
                entity.PhotoUrl648 = LegacyApiUrlAlignment.Align(entity.PhotoUrl648);
            },
            cancellationToken);

        return updated;
    }
}
