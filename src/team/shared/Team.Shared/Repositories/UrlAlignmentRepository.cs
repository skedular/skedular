using Api.Shared.Services.UrlAlignment;
using Microsoft.EntityFrameworkCore;
using Team.Shared.Database;
using Entities = Team.Shared.Database.Entities;

namespace Team.Shared.Repositories;

public class UrlAlignmentRepository(IDbContextFactory<TeamDbContext> contextFactory)
    : UrlAlignmentRepositoryBase<TeamDbContext>(contextFactory), IUrlAlignmentMigration
{
    public async Task<int> MigrateAsync(CancellationToken cancellationToken)
    {
        var updated = 0;
        updated += await MigrateEntitiesAsync<Entities.Organization>(
            entity => entity.LogoUrl != null,
            entity =>
            {
                entity.LogoUrl = LegacyApiUrlAlignment.Align(entity.LogoUrl);
            },
            cancellationToken);
        updated += await MigrateEntitiesAsync<Entities.Team>(
            entity => entity.FeatureImages != null,
            entity =>
            {
                entity.FeatureImages = LegacyApiUrlAlignment.Align(entity.FeatureImages);
            },
            cancellationToken);

        return updated;
    }
}
