using Enterprise.Shared.Database;
using Enterprise.Shared.Database.PostgreSql;
using Microsoft.EntityFrameworkCore;
using Organization.Shared.Database;
using Organization.Shared.Database.Entities;

namespace Organization.Shared.Repositories;

public interface IIdentityRepository : IRepository<Identity>
{
    Identity Add(Identity identity);
    void AddRange(IEnumerable<Identity> identities);
    Identity Update(Identity identity);
    void RemoveRange(IEnumerable<Identity> identities);
}

public class IdentityRepository(OrganizationDbContext dbContext, TimeProvider timeProvider)
    : RepositoryBase<OrganizationDbContext, Identity>(dbContext, timeProvider), IIdentityRepository
{
    public Identity Add(Identity identity)
    {
        var now = TimeProvider.GetUtcNow();
        identity.CreatedAt = now;
        DbContext.Entry(identity).State = EntityState.Added;
        return identity;
    }

    public void AddRange(IEnumerable<Identity> identities)
    {
        var now = TimeProvider.GetUtcNow();
        foreach (var identity in identities)
        {
            identity.CreatedAt = now;
            DbContext.Entry(identity).State = EntityState.Added;
        }
    }

    public Identity Update(Identity identity)
    {
        var now = TimeProvider.GetUtcNow();
        identity.ModifiedAt = now;
        DbContext.Entry(identity).State = EntityState.Modified;
        return identity;
    }

    public void RemoveRange(IEnumerable<Identity> identities)
    {
        foreach (var identity in identities)
        {
            DbContext.Entry(identity).State = EntityState.Deleted;
        }
    }
}
