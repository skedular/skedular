using Api.Shared.Clients.Events.Skedular.Customer.V1;
using Enterprise.Shared.Database;
using Enterprise.Shared.Messaging;
using Organization.Processors.Mappers;
using Organization.Processors.Subscribers;
using Organization.Shared.Models;
using Organization.Shared.Repositories;
using Organization.Shared.Services.Cache;
using ApiKeyCredential = Organization.Shared.Database.Entities.ApiKeyCredential;
using CustomerEntity = Organization.Shared.Database.Entities.Customer;
using CustomerModel = Organization.Shared.Models.Customer;
using Identity = Organization.Shared.Database.Entities.Identity;
using ValueMetadata = Api.Shared.Clients.Events.Skedular.Customer.V1.Metadata;
using ValueType = Api.Shared.Clients.Events.Skedular.Customer.V1.Type;

namespace Organization.Processors.UnitTests.Subscribers;

[Trait(CategoryNames.Key, CategoryNames.Unit)]
public class ReconcileApiKeySnapshotShould
{
    [Theory]
    [AutoFakeItEasyData]
    public async Task Remove_keys_missing_from_the_full_customer_snapshot_and_evict_their_lookup(
        [Frozen]
        IEventMapper eventMapper,
        [Frozen]
        IRepositoryFactory repositoryFactory,
        [Frozen]
        ICustomerRepository customerRepository,
        [Frozen]
        IIdentityRepository identityRepository,
        [Frozen]
        IUnitOfWork unitOfWork,
        [Frozen]
        ICachedCustomerService cachedCustomerService,
        [Frozen]
        EventContext eventContext,
        CustomerSubscriber sut,
        string customerId,
        string keyIdentityId,
        string publicKeyId,
        string correlationId,
        CancellationToken cancellationToken)
    {
        var snapshot = new CustomerModel
        {
            Id = customerId,
            EventRaisedAt = new DateTimeOffset(2026, 4, 2, 0, 0, 0, TimeSpan.Zero),
        };
        var existing = new CustomerEntity
        {
            Id = customerId,
            EventRaisedAt = new DateTimeOffset(2026, 4, 1, 0, 0, 0, TimeSpan.Zero),
        };
        var identity = new Identity
        {
            Id = keyIdentityId,
            Customer = existing,
            Kind = IdentityKindConstants.ApiKey,
        };
        identity.ApiKeyCredential = new ApiKeyCredential
        {
            Id = keyIdentityId,
            IdentityId = keyIdentityId,
            Identity = identity,
            PublicKeyId = publicKeyId,
            Verifier = new string('a', 64),
        };
        existing.Identities = [identity];
        var @event = new Event
        {
            Metadata = new ValueMetadata
            {
                Type = ValueType.CustomerUpserted,
                CorrelationId = correlationId,
            },
        };

        A.CallTo(() => repositoryFactory.CustomerRepository).Returns(customerRepository);
        A.CallTo(() => repositoryFactory.IdentityRepository).Returns(identityRepository);
        A.CallTo(() => repositoryFactory.UnitOfWork).Returns(unitOfWork);
        A.CallTo(() => eventMapper.MapTo(@event)).Returns(snapshot);
        A.CallTo(() => customerRepository.UpsertNakedAsync(customerId, cancellationToken)).Returns(existing);
        A.CallTo(() => eventMapper.MergeToEntity(snapshot, existing, existing.Identities)).Returns(existing);
        A.CallTo(() => customerRepository.Update(existing)).Returns(existing);
        A.CallTo(() => unitOfWork.SaveChangesAsync(cancellationToken)).Returns(1);

        var result = await sut.HandleAsync(eventContext, new Key(), @event, cancellationToken);
        var duplicateResult = await sut.HandleAsync(eventContext, new Key(), @event, cancellationToken);

        result.ShouldBe(EventSubscriberResults.Success);
        duplicateResult.ShouldBe(EventSubscriberResults.Success);
        existing.Identities.ShouldBeEmpty();
        A.CallTo(() => identityRepository.RemoveRange(A<IEnumerable<Identity>>.That.Matches(items => items.Count() == 1)))
            .MustHaveHappenedOnceExactly();
        A.CallTo(() => cachedCustomerService.RemoveApiKeyCredentialAsync(publicKeyId, cancellationToken))
            .MustHaveHappenedOnceExactly();
    }
}
