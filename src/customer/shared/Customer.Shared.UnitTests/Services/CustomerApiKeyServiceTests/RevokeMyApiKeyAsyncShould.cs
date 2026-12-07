using Customer.Shared.Mappers;
using Customer.Shared.Models;
using Customer.Shared.Publishers;
using Customer.Shared.Repositories;
using Customer.Shared.Services;
using Customer.Shared.Services.Cache;
using Enterprise.Shared.Context;
using Enterprise.Shared.Database;
using Microsoft.EntityFrameworkCore.Storage;
using ApiKeyCredential = Customer.Shared.Database.Entities.ApiKeyCredential;
using Identity = Customer.Shared.Database.Entities.Identity;

namespace Customer.Shared.UnitTests.Services.CustomerApiKeyServiceTests;

[Trait(CategoryNames.Key, CategoryNames.Unit)]
public class RevokeMyApiKeyAsyncShould
{
    [Theory]
    [AutoFakeItEasyData]
    public async Task Revoke_only_the_owned_key_publish_the_snapshot_and_evict_its_lookup(
        [Frozen]
        IContext context,
        [Frozen]
        IRepositoryFactory repositoryFactory,
        [Frozen]
        ICustomerRepository customerRepository,
        [Frozen]
        IApiKeyCredentialRepository credentialRepository,
        [Frozen]
        IDbTransactionBuilder transactionBuilder,
        [Frozen]
        IDbContextTransaction transaction,
        [Frozen]
        IUnitOfWork unitOfWork,
        [Frozen]
        ICustomerOutboxPublisher outboxPublisher,
        [Frozen]
        IEntityMapper entityMapper,
        [Frozen]
        ICachedCustomerService cachedCustomerService,
        [Frozen]
        TimeProvider timeProvider,
        CustomerApiKeyService sut,
        string verifiableToken,
        string keyId,
        string publicKeyId,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        var customer = new Database.Entities.Customer
        {
            Id = "customer-id",
        };
        var identity = new Identity
        {
            Id = keyId,
            CustomerId = customer.Id,
            Kind = IdentityKindConstants.ApiKey,
        };
        var credential = new ApiKeyCredential
        {
            IdentityId = keyId,
            Identity = identity,
            PublicKeyId = publicKeyId,
            Label = "automation",
            EncryptedSecret = "encrypted-value",
            Verifier = new string('a', 64),
        };
        identity.ApiKeyCredential = credential;
        customer.Identities.Add(identity);
        A.CallTo(() => context.GetAuthenticationMethod()).Returns(RequestAuthenticationMethod.Bearer);
        A.CallTo(() => context.GetVerifiableToken()).Returns(verifiableToken);
        A.CallTo(() => repositoryFactory.CustomerRepository).Returns(customerRepository);
        A.CallTo(() => repositoryFactory.ApiKeyCredentialRepository).Returns(credentialRepository);
        A.CallTo(() => repositoryFactory.UnitOfWork).Returns(unitOfWork);
        A.CallTo(() => customerRepository.GetByVerifiableTokenAsync(verifiableToken, cancellationToken)).Returns(customer);
        A.CallTo(() => transactionBuilder.BeginTransactionAsync(unitOfWork, cancellationToken)).Returns(transaction);
        A.CallTo(() => timeProvider.GetUtcNow()).Returns(now);
        A.CallTo(() => entityMapper.MapTo(customer)).Returns(new Models.Customer
        {
            Id = customer.Id,
        });

        var result = await sut.RevokeMyApiKeyAsync(keyId, cancellationToken);
        var repeatedResult = await sut.RevokeMyApiKeyAsync(keyId, cancellationToken);

        result.RevokedAt.ShouldBe(now);
        repeatedResult.RevokedAt.ShouldBe(now);
        credential.RevokedAt.ShouldBe(now);
        A.CallTo(() => credentialRepository.Update(credential)).MustHaveHappenedOnceExactly();
        A.CallTo(() => outboxPublisher.PublishCustomers(A<IEnumerable<Models.Customer>>._, unitOfWork))
            .MustHaveHappenedOnceExactly();
        A.CallTo(() => cachedCustomerService.RemoveApiKeyCredentialAsync(publicKeyId, cancellationToken))
            .MustHaveHappenedOnceExactly();
    }
}
