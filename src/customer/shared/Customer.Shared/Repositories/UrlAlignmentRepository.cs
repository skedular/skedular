using Api.Shared.Services.UrlAlignment;
using Customer.Shared.Database;
using Microsoft.EntityFrameworkCore;
using Entities = Customer.Shared.Database.Entities;

namespace Customer.Shared.Repositories;

public class UrlAlignmentRepository(IDbContextFactory<CustomerDbContext> contextFactory)
    : UrlAlignmentRepositoryBase<CustomerDbContext>(contextFactory), IUrlAlignmentMigration
{
    public async Task<int> MigrateAsync(CancellationToken cancellationToken)
    {
        var updated = 0;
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

        return updated;
    }
}
