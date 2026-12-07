using Api.Shared.Services;
using Customer.Shared.Mappers;
using Customer.Shared.Models;
using Customer.Shared.Publishers;
using Customer.Shared.Repositories;
using Customer.Shared.Services.Cache;
using Enterprise.Shared.Context;
using Enterprise.Shared.Database;
using Enterprise.Shared.Random;
using Enterprise.Shared.Security.ApiKey;
using Identity = Customer.Shared.Database.Entities.Identity;
using ApiKeyCredential = Customer.Shared.Database.Entities.ApiKeyCredential;

namespace Customer.Shared.Services;

public sealed record CustomerApiKeyDetails(string Id, string Label, DateTimeOffset CreatedAt, DateTimeOffset? ExpiresAt, DateTimeOffset? RevokedAt);

public sealed record CreatedCustomerApiKey(CustomerApiKeyDetails Key, string Secret);

public interface ICustomerApiKeyService
{
    Task<IReadOnlyList<CustomerApiKeyDetails>> GetMyApiKeysAsync(CancellationToken cancellationToken);
    Task<CreatedCustomerApiKey> CreateMyApiKeyAsync(string label, DateTimeOffset? expiresAt, CancellationToken cancellationToken);
    Task<CustomerApiKeyDetails> RevokeMyApiKeyAsync(string id, CancellationToken cancellationToken);
}

public sealed class CustomerApiKeyService(
    IContext context,
    IRepositoryFactory repositoryFactory,
    IDbTransactionBuilder transactionBuilder,
    ICustomerOutboxPublisher customerOutboxPublisher,
    IApiKeyEncryptionService encryptionService,
    IEntityMapper entityMapper,
    IRandomHelper randomHelper,
    ICachedCustomerService cachedCustomerService,
    TimeProvider timeProvider) : ICustomerApiKeyService
{
    public async Task<IReadOnlyList<CustomerApiKeyDetails>> GetMyApiKeysAsync(CancellationToken cancellationToken)
    {
        var customer = await GetOwnerAsync(cancellationToken);
        return customer.Identities
            .Where(identity => identity.Kind == IdentityKindConstants.ApiKey && identity.ApiKeyCredential is not null)
            .Select(identity => ToDetails(identity.ApiKeyCredential!))
            .OrderByDescending(item => item.CreatedAt)
            .ToArray();
    }

    public async Task<CreatedCustomerApiKey> CreateMyApiKeyAsync(string label, DateTimeOffset? expiresAt, CancellationToken cancellationToken)
    {
        EnsureBearerOwner();
        ArgumentException.ThrowIfNullOrWhiteSpace(label);
        if (label.Length > Constants.MaxApiKeyLabelLength)
        {
            throw new ArgumentOutOfRangeException(nameof(label), "API key labels cannot exceed 100 characters.");
        }

        var now = timeProvider.GetUtcNow();
        if (expiresAt.HasValue && expiresAt.Value <= now)
        {
            throw new ArgumentOutOfRangeException(nameof(expiresAt), "API key expiration must be in the future.");
        }

        var customer = await GetOwnerAsync(cancellationToken);
        var generated = ApiKeySecret.Generate();
        var identity = new Identity
        {
            Id = randomHelper.Generate(),
            CustomerId = customer.Id,
            Customer = customer,
            Kind = IdentityKindConstants.ApiKey,
        };
        var credential = new ApiKeyCredential
        {
            IdentityId = identity.Id,
            Identity = identity,
            PublicKeyId = generated.PublicKeyId,
            EncryptedSecret = encryptionService.Encrypt(generated.Secret),
            Verifier = ApiKeySecret.ComputeVerifier(generated.Secret),
            Label = label.Trim(),
            ExpiresAt = expiresAt,
        };
        identity.ApiKeyCredential = credential;

        await using var transaction = await transactionBuilder.BeginTransactionAsync(repositoryFactory.UnitOfWork, cancellationToken);
        repositoryFactory.IdentityRepository.Add(identity);
        repositoryFactory.ApiKeyCredentialRepository.Add(credential);
        customer.Identities.Add(identity);
        repositoryFactory.CustomerRepository.Update(customer);
        customerOutboxPublisher.PublishCustomers([entityMapper.MapTo(customer)], repositoryFactory.UnitOfWork);
        await repositoryFactory.UnitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return new CreatedCustomerApiKey(ToDetails(credential), generated.AuthorizationCredential);
    }

    public async Task<CustomerApiKeyDetails> RevokeMyApiKeyAsync(string id, CancellationToken cancellationToken)
    {
        EnsureBearerOwner();
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        var customer = await GetOwnerAsync(cancellationToken);
        var identity = customer.Identities.SingleOrDefault(item => item.Id == id && item.Kind == IdentityKindConstants.ApiKey)
                       ?? throw new CustomerApiKeyNotFound();
        var credential = identity.ApiKeyCredential ?? throw new CustomerApiKeyNotFound();
        if (credential.RevokedAt.HasValue)
        {
            return ToDetails(credential);
        }

        await using var transaction = await transactionBuilder.BeginTransactionAsync(repositoryFactory.UnitOfWork, cancellationToken);
        credential.RevokedAt = timeProvider.GetUtcNow();
        repositoryFactory.ApiKeyCredentialRepository.Update(credential);
        repositoryFactory.CustomerRepository.Update(customer);
        customerOutboxPublisher.PublishCustomers([entityMapper.MapTo(customer)], repositoryFactory.UnitOfWork);
        await repositoryFactory.UnitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        await cachedCustomerService.RemoveApiKeyCredentialAsync(credential.PublicKeyId, cancellationToken);
        return ToDetails(credential);
    }

    private async Task<Database.Entities.Customer> GetOwnerAsync(CancellationToken cancellationToken)
    {
        EnsureBearerOwner();
        var verifiableToken = context.GetVerifiableToken();
        ArgumentException.ThrowIfNullOrWhiteSpace(verifiableToken);
        return await repositoryFactory.CustomerRepository.GetByVerifiableTokenAsync(verifiableToken, cancellationToken)
               ?? throw new CustomerNotFound();
    }

    private void EnsureBearerOwner()
    {
        if (context.GetAuthenticationMethod() != RequestAuthenticationMethod.Bearer)
        {
            throw new UnauthorizedAccessException("A valid bearer session is required to manage API keys.");
        }
    }

    private static CustomerApiKeyDetails ToDetails(ApiKeyCredential credential) =>
        new(credential.IdentityId, credential.Label, credential.CreatedAt, credential.ExpiresAt, credential.RevokedAt);
}

public sealed class CustomerApiKeyNotFound : Exception
{
}
