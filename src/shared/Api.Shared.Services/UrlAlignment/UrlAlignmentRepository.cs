using System.Linq.Expressions;
using Enterprise.Shared.Database;
using Microsoft.EntityFrameworkCore;

namespace Api.Shared.Services.UrlAlignment;

public interface IUrlAlignmentMigration
{
    Task<int> MigrateAsync(CancellationToken cancellationToken);
}

public abstract class UrlAlignmentRepositoryBase<TContext>(IDbContextFactory<TContext> contextFactory)
    where TContext : DbContext
{
    protected async Task<int> MigrateEntitiesAsync<TEntity>(
        Expression<Func<TEntity, bool>> predicate,
        Action<TEntity> align,
        CancellationToken cancellationToken) where TEntity : EntityBase
    {
        const int batchSize = 200;
        string? lastId = null;
        var updated = 0;

        while (true)
        {
            await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
            var query = context.Set<TEntity>().IgnoreQueryFilters().IgnoreAutoIncludes().AsTracking().Where(predicate);
            if (lastId is not null)
            {
                var cursor = lastId;
                query = query.Where(entity => string.Compare(entity.Id, cursor) > 0);
            }

            var entities = await query.OrderBy(entity => entity.Id).Take(batchSize).ToListAsync(cancellationToken);
            if (entities.Count == 0)
            {
                return updated;
            }

            foreach (var entity in entities)
            {
                align(entity);
            }

            context.ChangeTracker.DetectChanges();
            var changed = context.ChangeTracker.Entries<TEntity>().Count(entry => entry.State == EntityState.Modified);
            if (changed > 0)
            {
                await context.SaveChangesAsync(cancellationToken);
                updated += changed;
            }

            lastId = entities[^1].Id;
        }
    }
}
