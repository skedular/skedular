using Api.Shared.Services.UrlAlignment;
using Core.Shared.Database;
using Microsoft.EntityFrameworkCore;
using Entities = Core.Shared.Database.Entities;

namespace Core.Shared.Repositories;

public class UrlAlignmentRepository(IDbContextFactory<CoreDbContext> contextFactory)
    : UrlAlignmentRepositoryBase<CoreDbContext>(contextFactory), IUrlAlignmentMigration
{
    public async Task<int> MigrateAsync(CancellationToken cancellationToken)
    {
        var updated = 0;
        updated += await MigrateEntitiesAsync<Entities.CdnFile>(
            entity => entity.CdnUrl != null || entity.ThumbnailCdnUrl != null,
            entity =>
            {
                entity.CdnUrl = LegacyApiUrlAlignment.Align(entity.CdnUrl)!;
                entity.ThumbnailCdnUrl = LegacyApiUrlAlignment.Align(entity.ThumbnailCdnUrl);
            },
            cancellationToken);
        updated += await MigrateEntitiesAsync<Entities.PrivateFile>(
            entity => entity.StorageUrl != null || entity.ThumbnailStorageUrl != null,
            entity =>
            {
                entity.StorageUrl = LegacyApiUrlAlignment.Align(entity.StorageUrl)!;
                entity.ThumbnailStorageUrl = LegacyApiUrlAlignment.Align(entity.ThumbnailStorageUrl);
            },
            cancellationToken);

        return updated;
    }
}
