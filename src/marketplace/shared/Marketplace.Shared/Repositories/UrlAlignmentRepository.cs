using Api.Shared.Services.UrlAlignment;
using Marketplace.Shared.Database;
using Microsoft.EntityFrameworkCore;
using Entities = Marketplace.Shared.Database.Entities;

namespace Marketplace.Shared.Repositories;

public class UrlAlignmentRepository(IDbContextFactory<MarketplaceDbContext> contextFactory)
    : UrlAlignmentRepositoryBase<MarketplaceDbContext>(contextFactory), IUrlAlignmentMigration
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
        updated += await MigrateEntitiesAsync<Entities.ProductVersion>(
            entity => entity.FeatureImages != null,
            entity =>
            {
                entity.FeatureImages = LegacyApiUrlAlignment.Align(entity.FeatureImages);
            },
            cancellationToken);

        return updated;
    }
}
