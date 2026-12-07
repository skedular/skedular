using Api.Shared.Services;
using Api.Shared.Services.Security.ApiKey;
using Enterprise.Shared.Configurations;
using Enterprise.Shared.Context;
using Enterprise.Shared.Security.ApiKey;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using Team.Shared.Database.Entities;
using Team.Shared.Repositories;

namespace Team.Shared.Services.Cache;

public interface ICachedCustomerService : IApiKeyCredentialLookup
{
    ValueTask<bool> DoesCustomerExistAsync(CancellationToken cancellationToken);
    ValueTask<string> GetIdAsync(CancellationToken cancellationToken);
    ValueTask<Customer> GetAsync(CancellationToken cancellationToken);
    ValueTask<Customer?> GetByIdAsync(string id, CancellationToken cancellationToken);
    ValueTask RemoveAsync(IReadOnlyList<Customer> customers, CancellationToken cancellationToken);
    ValueTask RemoveByVerifiableTokenAsync(string verifiableToken, CancellationToken cancellationToken);
    ValueTask RemoveApiKeyCredentialAsync(string publicKeyId, CancellationToken cancellationToken);
}

public class CachedCustomerService(
    ApplicationConfiguration applicationConfiguration,
    IRepositoryFactory repositoryFactory,
    IContext context,
    HybridCache hybridCache,
    ILogger<CachedCustomerService> logger)
    : ICachedCustomerService
{
    public async ValueTask<bool> DoesCustomerExistAsync(CancellationToken cancellationToken)
    {
        var verifiableToken = context.GetVerifiableToken();
        ArgumentException.ThrowIfNullOrWhiteSpace(verifiableToken);

        try
        {
            return await hybridCache.GetOrCreateAsync(
                CreateKeyByAnyVerifiableToken(verifiableToken),
                async ct => await repositoryFactory.CustomerRepository.AnyByVerifiableTokenUntrackedAsync(verifiableToken, ct)
                    ? true
                    : throw new CustomerNotFound(),
                new HybridCacheEntryOptions
                {
                    Expiration = TimeSpan.FromDays(30),
                    LocalCacheExpiration = TimeSpan.FromDays(7),
                },
                cancellationToken: cancellationToken);
        }
        catch (CustomerNotFound)
        {
            logger.LogDebug("Customer existence check returned no result for provided verifiable token context");
            return false;
        }
    }

    public async ValueTask<string> GetIdAsync(CancellationToken cancellationToken)
    {
        var verifiableToken = context.GetVerifiableToken();
        ArgumentException.ThrowIfNullOrWhiteSpace(verifiableToken);

        return await hybridCache.GetOrCreateAsync(
            CreateKeyByVerifiableTokenId(verifiableToken),
            async ct => (await repositoryFactory.CustomerRepository.GetMinimalByVerifiableTokenUntrackedAsync(verifiableToken, ct) ??
                         throw new CustomerNotFound()).Id,
            new HybridCacheEntryOptions
            {
                Expiration = TimeSpan.FromMinutes(30),
                LocalCacheExpiration = TimeSpan.FromSeconds(30),
            },
            cancellationToken: cancellationToken);
    }

    public async ValueTask<Customer> GetAsync(CancellationToken cancellationToken)
    {
        var verifiableToken = context.GetVerifiableToken();
        ArgumentException.ThrowIfNullOrWhiteSpace(verifiableToken);

        return await GetByVerifiableTokenAsync(verifiableToken, cancellationToken) ?? throw new CustomerNotFound();
    }

    public async ValueTask<Customer?> GetByIdAsync(string id, CancellationToken cancellationToken)
    {
        try
        {
            return await hybridCache.GetOrCreateAsync(
                CreateKeyById(id),
                async ct => await repositoryFactory.CustomerRepository.GetByIdUntrackedAsync(id, ct) ?? throw new CustomerNotFound(),
                new HybridCacheEntryOptions
                {
                    Expiration = TimeSpan.FromMinutes(30),
                    LocalCacheExpiration = TimeSpan.FromSeconds(30),
                },
                cancellationToken: cancellationToken);
        }
        catch (CustomerNotFound)
        {
            logger.LogDebug("Customer lookup returned no result for customer id {CustomerId}", id);
            return null;
        }
    }

    public async ValueTask<ApiKeyAuthenticationCredential?> GetApiKeyCredentialAsync(string publicKeyId, CancellationToken cancellationToken)
    {
        try
        {
            return await hybridCache.GetOrCreateAsync(
                CreateApiKeyCacheKey(publicKeyId),
                async ct =>
                {
                    var credential = await repositoryFactory.ApiKeyCredentialRepository.GetByPublicKeyIdAsync(publicKeyId, ct)
                                     ?? throw new CustomerNotFound();
                    return new ApiKeyAuthenticationCredential(
                        credential.Identity.Customer.Id,
                        credential.IdentityId,
                        credential.Verifier,
                        credential.ExpiresAt,
                        credential.Identity.Customer.DeletedAt.HasValue);
                },
                ApiKeyAuthenticationCachePolicy.CreateEntryOptions(),
                cancellationToken: cancellationToken);
        }
        catch (CustomerNotFound)
        {
            return null;
        }
    }

    public ValueTask RemoveApiKeyCredentialAsync(string publicKeyId, CancellationToken cancellationToken) =>
        hybridCache.RemoveAsync(CreateApiKeyCacheKey(publicKeyId), cancellationToken);

    public async ValueTask RemoveAsync(IReadOnlyList<Customer> customers, CancellationToken cancellationToken)
    {
        foreach (var item in customers)
        {
            await RemoveByIdAsync(item.Id, cancellationToken);

            foreach (var identity in item.Identities)
            {
                await RemoveByVerifiableTokenAsync(identity.Id, cancellationToken);
                if (identity.ApiKeyCredential is not null)
                {
                    await RemoveApiKeyCredentialAsync(identity.ApiKeyCredential.PublicKeyId, cancellationToken);
                }
            }
        }
    }

    public async ValueTask RemoveByVerifiableTokenAsync(string verifiableToken, CancellationToken cancellationToken)
    {
        await hybridCache.RemoveAsync(CreateKeyByVerifiableToken(verifiableToken), cancellationToken);
        await hybridCache.RemoveAsync(CreateKeyByAnyVerifiableToken(verifiableToken), cancellationToken);
        await hybridCache.RemoveAsync(CreateKeyByVerifiableTokenId(verifiableToken), cancellationToken);
        logger.LogDebug("Cache eviction for customer verifiable token context");
    }

    private string CreateApiKeyCacheKey(string publicKeyId) =>
        $"{applicationConfiguration.Environment}:{applicationConfiguration.Domain}:customer-api-key:{publicKeyId}";

    private async ValueTask RemoveByIdAsync(string id, CancellationToken cancellationToken)
    {
        await hybridCache.RemoveAsync(CreateKeyById(id), cancellationToken);
        logger.LogDebug("Cache eviction for customer {CustomerId}", id);
    }

    private async ValueTask<Customer?> GetByVerifiableTokenAsync(string verifiableToken, CancellationToken cancellationToken)
    {
        try
        {
            return await hybridCache.GetOrCreateAsync(
                CreateKeyByVerifiableToken(verifiableToken),
                async ct => await repositoryFactory.CustomerRepository.GetByVerifiableTokenUntrackedAsync(verifiableToken, ct) ??
                            throw new CustomerNotFound(),
                new HybridCacheEntryOptions
                {
                    Expiration = TimeSpan.FromMinutes(30),
                    LocalCacheExpiration = TimeSpan.FromSeconds(30),
                },
                cancellationToken: cancellationToken);
        }
        catch (CustomerNotFound)
        {
            logger.LogDebug("Customer lookup returned no result for provided verifiable token context");
            return null;
        }
    }

    private string CreateKeyById(string id) => $"{applicationConfiguration.Environment}:{applicationConfiguration.Domain}:customer-id:{id}";

    private string CreateKeyByVerifiableToken(string verifiableToken) =>
        $"{applicationConfiguration.Environment}:{applicationConfiguration.Domain}:customer-verifiabletoken:{verifiableToken}";

    private string CreateKeyByAnyVerifiableToken(string verifiableToken) =>
        $"{applicationConfiguration.Environment}:{applicationConfiguration.Domain}:customer-exists-verifiabletoken:{verifiableToken}";

    private string CreateKeyByVerifiableTokenId(string verifiableToken) =>
        $"{applicationConfiguration.Environment}:{applicationConfiguration.Domain}:customer-verifiabletoken-id:{verifiableToken}";
}
