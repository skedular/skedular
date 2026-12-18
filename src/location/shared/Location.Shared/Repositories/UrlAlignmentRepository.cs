using Api.Shared.Services.UrlAlignment;
using Location.Shared.Database;
using Microsoft.EntityFrameworkCore;
using Entities = Location.Shared.Database.Entities;

namespace Location.Shared.Repositories;

public class UrlAlignmentRepository(IDbContextFactory<LocationDbContext> contextFactory)
    : UrlAlignmentRepositoryBase<LocationDbContext>(contextFactory), IUrlAlignmentMigration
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
        updated += await MigrateEntitiesAsync<Entities.Location>(
            entity => entity.FeatureImages != null || entity.ExtraMetadata != null,
            entity =>
            {
                entity.FeatureImages = LegacyApiUrlAlignment.Align(entity.FeatureImages);
                if (entity.ExtraMetadata is { } metadata)
                {
                    var website = LegacyApiUrlAlignment.Align(metadata.Website);
                    var images = LegacyApiUrlAlignment.AlignLinks(metadata.RelatedImageLinks);
                    var videos = LegacyApiUrlAlignment.AlignLinks(metadata.RelatedVideoLinks);
                    var links = LegacyApiUrlAlignment.AlignLinks(metadata.OtherLinks);
                    if (website != metadata.Website || !ReferenceEquals(images, metadata.RelatedImageLinks) ||
                        !ReferenceEquals(videos, metadata.RelatedVideoLinks) || !ReferenceEquals(links, metadata.OtherLinks))
                    {
                        entity.ExtraMetadata = metadata with
                        {
                            Website = website,
                            RelatedImageLinks = images,
                            RelatedVideoLinks = videos,
                            OtherLinks = links,
                        };
                    }
                }
            },
            cancellationToken);
        updated += await MigrateEntitiesAsync<Entities.FloorPlan>(
            entity => entity.Image != null,
            entity =>
            {
                entity.Image = LegacyApiUrlAlignment.Align(entity.Image)!;
            },
            cancellationToken);

        return updated;
    }
}
