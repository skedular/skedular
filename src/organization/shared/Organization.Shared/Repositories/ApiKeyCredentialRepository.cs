using Enterprise.Shared.Database;
using Enterprise.Shared.Database.PostgreSql;
using Enterprise.Shared.Random;
using Microsoft.EntityFrameworkCore;
using Organization.Shared.Database;
using Organization.Shared.Database.Entities;

namespace Organization.Shared.Repositories;

public interface IApiKeyCredentialRepository : IRepository<ApiKeyCredential>
{
    Task<ApiKeyCredential?> GetByPublicKeyIdAsync(string publicKeyId, CancellationToken cancellationToken);
    ApiKeyCredential Add(ApiKeyCredential credential);
    ApiKeyCredential Update(ApiKeyCredential credential);
    void RemoveRange(IEnumerable<ApiKeyCredential> credentials);
}

public class ApiKeyCredentialRepository(OrganizationDbContext dbContext, TimeProvider timeProvider, IRandomHelper randomHelper)
    : RepositoryBase<OrganizationDbContext, ApiKeyCredential>(dbContext, timeProvider), IApiKeyCredentialRepository
{
    public async Task<ApiKeyCredential?> GetByPublicKeyIdAsync(string publicKeyId, CancellationToken cancellationToken) =>
        await DbContext.Set<ApiKeyCredential>()
            .Include(item => item.Identity)
            .ThenInclude(item => item.Customer)
            .AsNoTracking()
            .SingleOrDefaultAsync(item => item.PublicKeyId == publicKeyId, cancellationToken);

    public ApiKeyCredential Add(ApiKeyCredential credential)
    {
        if (string.IsNullOrWhiteSpace(credential.Id))
        {
            credential.Id = randomHelper.Generate();
        }

        credential.CreatedAt = TimeProvider.GetUtcNow();
        var entry = DbContext.Entry(credential);
        if (entry.State == EntityState.Detached)
        {
            entry.State = EntityState.Added;
        }

        return credential;
    }

    public ApiKeyCredential Update(ApiKeyCredential credential)
    {
        credential.ModifiedAt = TimeProvider.GetUtcNow();
        DbContext.Entry(credential).State = EntityState.Modified;
        return credential;
    }

    public void RemoveRange(IEnumerable<ApiKeyCredential> credentials)
    {
        foreach (var credential in credentials)
        {
            DbContext.Entry(credential).State = EntityState.Deleted;
        }
    }
}
