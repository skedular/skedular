using Customer.Shared.Database.Entities;
using Customer.Shared.Mappers;
using Customer.Shared.Publishers;
using Customer.Shared.Repositories;
using Customer.Shared.Services;
using Enterprise.Shared.Context;
using Enterprise.Shared.Database;
using Enterprise.Shared.Random;
using Enterprise.Shared.Security.ApiKey;
using Microsoft.EntityFrameworkCore.Storage;

namespace Customer.Shared.UnitTests.Services.CustomerApiKeyServiceTests;

[Trait(CategoryNames.Key, CategoryNames.Unit)]
public class CreateMyApiKeyAsyncShould
{
    [Theory]
    [AutoFakeItEasyData]
    public async Task Require_a_bearer_session(
        [Frozen]
        IContext context,
        CustomerApiKeyService sut,
        string label,
        CancellationToken cancellationToken)
    {
        A.CallTo(() => context.GetAuthenticationMethod()).Returns(RequestAuthenticationMethod.ApiKey);

        await Should.ThrowAsync<UnauthorizedAccessException>(() => sut.CreateMyApiKeyAsync(label, null, cancellationToken));
    }

    [Theory]
    [AutoFakeItEasyData]
    public async Task Reject_labels_over_100_characters(
        [Frozen]
        IContext context,
        CustomerApiKeyService sut,
        CancellationToken cancellationToken)
    {
        A.CallTo(() => context.GetAuthenticationMethod()).Returns(RequestAuthenticationMethod.Bearer);

        await Should.ThrowAsync<ArgumentOutOfRangeException>(() => sut.CreateMyApiKeyAsync(new string('x', 101), null, cancellationToken));
    }

    [Theory]
    [AutoFakeItEasyData]
    public async Task Reject_expiration_at_or_before_current_time(
        [Frozen]
        IContext context,
        [Frozen]
        TimeProvider timeProvider,
        CustomerApiKeyService sut,
        string label,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        A.CallTo(() => context.GetAuthenticationMethod()).Returns(RequestAuthenticationMethod.Bearer);
        A.CallTo(() => timeProvider.GetUtcNow()).Returns(now);

        await Should.ThrowAsync<ArgumentOutOfRangeException>(() => sut.CreateMyApiKeyAsync(label, now, cancellationToken));
    }

    [Theory]
    [AutoFakeItEasyData]
    public async Task Store_only_encrypted_secret_and_return_secret_once(
        [Frozen]
        IContext context,
        [Frozen]
        IRepositoryFactory repositoryFactory,
        [Frozen]
        ICustomerRepository customerRepository,
        [Frozen]
        IIdentityRepository identityRepository,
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
        IApiKeyEncryptionService encryptionService,
        [Frozen]
        TimeProvider timeProvider,
        [Frozen]
        IEntityMapper entityMapper,
        [Frozen]
        IRandomHelper randomHelper,
        CustomerApiKeyService sut,
        string label,
        string verifiableToken,
        string identityId,
        string secondIdentityId,
        string secondLabel,
        string ciphertext,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        var customer = new Database.Entities.Customer
        {
            Id = "customer-id",
        };
        var customerModel = new Models.Customer
        {
            Id = customer.Id,
        };
        A.CallTo(() => context.GetAuthenticationMethod()).Returns(RequestAuthenticationMethod.Bearer);
        A.CallTo(() => context.GetVerifiableToken()).Returns(verifiableToken);
        A.CallTo(() => repositoryFactory.CustomerRepository).Returns(customerRepository);
        A.CallTo(() => repositoryFactory.IdentityRepository).Returns(identityRepository);
        A.CallTo(() => repositoryFactory.ApiKeyCredentialRepository).Returns(credentialRepository);
        A.CallTo(() => repositoryFactory.UnitOfWork).Returns(unitOfWork);
        A.CallTo(() => customerRepository.GetByVerifiableTokenAsync(verifiableToken, cancellationToken)).Returns(customer);
        A.CallTo(() => randomHelper.Generate()).ReturnsNextFromSequence(identityId, secondIdentityId);
        A.CallTo(() => encryptionService.Encrypt(A<string>._)).Returns(ciphertext);
        A.CallTo(() => entityMapper.MapTo(customer)).Returns(customerModel);
        A.CallTo(() => transactionBuilder.BeginTransactionAsync(unitOfWork, cancellationToken)).Returns(transaction);
        A.CallTo(() => timeProvider.GetUtcNow()).Returns(now);

        var expiresAt = now.AddMinutes(1);
        var result = await sut.CreateMyApiKeyAsync(label, expiresAt, cancellationToken);
        var secondResult = await sut.CreateMyApiKeyAsync(secondLabel, null, cancellationToken);

        ApiKeySecret.TryParse(result.Secret, out var publicKeyId, out var secret).ShouldBeTrue();
        ApiKeySecret.TryParse(secondResult.Secret, out var secondPublicKeyId, out var secondSecret).ShouldBeTrue();
        result.Secret.ShouldNotBe(secondResult.Secret);
        result.Key.Id.ShouldBe(identityId);
        result.Key.ExpiresAt.ShouldBe(expiresAt);
        secondResult.Key.Id.ShouldBe(secondIdentityId);
        secondResult.Key.ExpiresAt.ShouldBeNull();
        customer.Identities.Count.ShouldBe(2);
        var identity = customer.Identities.Single(item => item.Id == identityId);
        identity.ApiKeyCredential!.Id.ShouldBe(identity.Id);
        identity.ApiKeyCredential!.PublicKeyId.ShouldBe(publicKeyId);
        identity.ApiKeyCredential.EncryptedSecret.ShouldBe(ciphertext);
        identity.ApiKeyCredential.EncryptedSecret.ShouldNotBe(secret);
        identity.ApiKeyCredential.Verifier.ShouldBe(ApiKeySecret.ComputeVerifier(secret));
        var secondIdentity = customer.Identities.Single(item => item.Id == secondIdentityId);
        secondIdentity.ApiKeyCredential!.PublicKeyId.ShouldBe(secondPublicKeyId);
        secondIdentity.ApiKeyCredential.Verifier.ShouldBe(ApiKeySecret.ComputeVerifier(secondSecret));
        A.CallTo(() => credentialRepository.Add(A<ApiKeyCredential>._))
            .MustHaveHappenedTwiceExactly();
        A.CallTo(() => outboxPublisher.PublishCustomers(A<IEnumerable<Models.Customer>>._, unitOfWork))
            .MustHaveHappenedTwiceExactly();
    }

    [Theory]
    [AutoFakeItEasyData]
    public async Task Do_not_commit_or_return_a_key_when_persistence_fails(
        [Frozen]
        IContext context,
        [Frozen]
        IRepositoryFactory repositoryFactory,
        [Frozen]
        ICustomerRepository customerRepository,
        [Frozen]
        IIdentityRepository identityRepository,
        [Frozen]
        IApiKeyCredentialRepository credentialRepository,
        [Frozen]
        IDbTransactionBuilder transactionBuilder,
        [Frozen]
        IDbContextTransaction transaction,
        [Frozen]
        IUnitOfWork unitOfWork,
        [Frozen]
        IEntityMapper entityMapper,
        [Frozen]
        IRandomHelper randomHelper,
        CustomerApiKeyService sut,
        string verifiableToken,
        string identityId,
        CancellationToken cancellationToken)
    {
        var customer = new Database.Entities.Customer
        {
            Id = "customer-id",
        };
        A.CallTo(() => context.GetAuthenticationMethod()).Returns(RequestAuthenticationMethod.Bearer);
        A.CallTo(() => context.GetVerifiableToken()).Returns(verifiableToken);
        A.CallTo(() => repositoryFactory.CustomerRepository).Returns(customerRepository);
        A.CallTo(() => repositoryFactory.IdentityRepository).Returns(identityRepository);
        A.CallTo(() => repositoryFactory.ApiKeyCredentialRepository).Returns(credentialRepository);
        A.CallTo(() => repositoryFactory.UnitOfWork).Returns(unitOfWork);
        A.CallTo(() => customerRepository.GetByVerifiableTokenAsync(verifiableToken, cancellationToken)).Returns(customer);
        A.CallTo(() => randomHelper.Generate()).Returns(identityId);
        A.CallTo(() => entityMapper.MapTo(customer)).Returns(new Models.Customer
        {
            Id = customer.Id,
        });
        A.CallTo(() => transactionBuilder.BeginTransactionAsync(unitOfWork, cancellationToken)).Returns(transaction);
        A.CallTo(() => unitOfWork.SaveChangesAsync(cancellationToken)).ThrowsAsync(new InvalidOperationException("persistence failed"));

        await Should.ThrowAsync<InvalidOperationException>(() => sut.CreateMyApiKeyAsync("automation", null, cancellationToken));

        A.CallTo(() => transaction.CommitAsync(cancellationToken)).MustNotHaveHappened();
    }
}
