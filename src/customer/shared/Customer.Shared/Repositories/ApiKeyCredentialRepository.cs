using Customer.Shared.Database;
using Customer.Shared.Database.Entities;
using Enterprise.Shared.Database;
using Enterprise.Shared.Database.PostgreSql;
using Enterprise.Shared.Random;
using Microsoft.EntityFrameworkCore;

namespace Customer.Shared.Repositories;

public interface IApiKeyCredentialRepository : IRepository<ApiKeyCredential>
{
    Task<ApiKeyCredential?> GetByPublicKeyIdAsync(string publicKeyId, CancellationToken cancellationToken);
    Task<IReadOnlyList<ApiKeyCredential>> GetByCustomerIdAsync(string customerId, CancellationToken cancellationToken);
    ApiKeyCredential Add(ApiKeyCredential credential);
    ApiKeyCredential Update(ApiKeyCredential credential);
}

public class ApiKeyCredentialRepository(CustomerDbContext dbContext, TimeProvider timeProvider, IRandomHelper randomHelper)
    : RepositoryBase<CustomerDbContext, ApiKeyCredential>(dbContext, timeProvider), IApiKeyCredentialRepository
{
    public async Task<ApiKeyCredential?> GetByPublicKeyIdAsync(string publicKeyId, CancellationToken cancellationToken) =>
        await DbContext.ApiKeyCredential
            .Include(item => item.Identity)
            .ThenInclude(item => item.Customer)
            .AsNoTracking()
            .SingleOrDefaultAsync(item => item.PublicKeyId == publicKeyId, cancellationToken);

    public async Task<IReadOnlyList<ApiKeyCredential>> GetByCustomerIdAsync(string customerId, CancellationToken cancellationToken) =>
        await DbContext.ApiKeyCredential
            .Include(item => item.Identity)
            .AsNoTracking()
            .Where(item => item.Identity.CustomerId == customerId)
            .OrderByDescending(item => item.CreatedAt)
            .ToListAsync(cancellationToken);

    public ApiKeyCredential Add(ApiKeyCredential credential)
    {
        if (string.IsNullOrWhiteSpace(credential.Id))
        {
            credential.Id = randomHelper.Generate();
        }

        credential.CreatedAt = TimeProvider.GetUtcNow();
        return DbContext.ApiKeyCredential.Add(credential).Entity;
    }

    public ApiKeyCredential Update(ApiKeyCredential credential)
    {
        credential.ModifiedAt = TimeProvider.GetUtcNow();
        return DbContext.ApiKeyCredential.Update(credential).Entity;
    }
}
