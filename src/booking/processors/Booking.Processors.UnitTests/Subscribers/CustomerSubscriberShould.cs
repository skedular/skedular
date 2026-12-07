using Api.Shared.Clients.Events.Skedular.Customer.V1;
using Booking.Processors.Mappers;
using Booking.Processors.Subscribers;
using Booking.Shared.Models;
using Booking.Shared.Publishers;
using Booking.Shared.Repositories;
using Booking.Shared.Services.Cache;
using Enterprise.Shared.Database;
using Enterprise.Shared.Messaging;
using ApiKeyCredential = Booking.Shared.Database.Entities.ApiKeyCredential;
using CustomerEntity = Booking.Shared.Database.Entities.Customer;
using CustomerModel = Booking.Shared.Models.Customer;
using Identity = Booking.Shared.Database.Entities.Identity;
using Location = Booking.Shared.Database.Entities.Location;
using OrganizationTag = Booking.Shared.Database.Entities.OrganizationTag;
using Resource = Booking.Shared.Database.Entities.Resource;
using ValueMetadata = Api.Shared.Clients.Events.Skedular.Customer.V1.Metadata;
using ValueType = Api.Shared.Clients.Events.Skedular.Customer.V1.Type;

namespace Booking.Processors.UnitTests.Subscribers;

[Trait(CategoryNames.Key, CategoryNames.Unit)]
public class CustomerSubscriberShould
{
    [Theory]
    [AutoFakeItEasyData]
    public async Task Remove_missing_api_key_identities_and_evict_their_lookup_after_customer_event(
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
        var model = new CustomerModel
        {
            Id = customerId,
            EventRaisedAt = new DateTimeOffset(2026, 4, 2, 0, 0, 0, TimeSpan.Zero),
        };
        var existing = new CustomerEntity
        {
            Id = customerId,
            EventRaisedAt = new DateTimeOffset(2026, 4, 1, 0, 0, 0, TimeSpan.Zero),
        };
        var existingIdentity = new Identity
        {
            Id = keyIdentityId,
            Customer = existing,
            Kind = IdentityKindConstants.ApiKey,
        };
        existingIdentity.ApiKeyCredential = new ApiKeyCredential
        {
            IdentityId = keyIdentityId,
            Identity = existingIdentity,
            PublicKeyId = publicKeyId,
            Verifier = new string('a', 64),
        };
        existing.Identities = [existingIdentity];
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
        A.CallTo(() => eventMapper.MapTo(@event)).Returns(model);
        A.CallTo(() => customerRepository.UpsertNakedAsync(customerId, false, cancellationToken)).Returns(existing);
        A.CallTo(() => eventMapper.MergeToEntity(
                model,
                existing,
                A<IEnumerable<Identity>>._,
                null,
                A<IReadOnlyList<Location>>._,
                A<IReadOnlyList<Resource>>._,
                A<IEnumerable<OrganizationTag>>._))
            .Returns(existing);
        A.CallTo(() => customerRepository.Update(existing)).Returns(existing);
        A.CallTo(() => unitOfWork.SaveChangesAsync(cancellationToken)).Returns(1);

        var result = await sut.HandleAsync(eventContext, new Key(), @event, cancellationToken);
        var duplicateResult = await sut.HandleAsync(eventContext, new Key(), @event, cancellationToken);

        result.ShouldBe(EventSubscriberResults.Success);
        duplicateResult.ShouldBe(EventSubscriberResults.Success);
        existing.Identities.ShouldBeEmpty();
        A.CallTo(() => identityRepository.RemoveRange(
                A<IEnumerable<Identity>>.That.Matches(items => items.Count() == 1)))
            .MustHaveHappenedOnceExactly();
        A.CallTo(() => cachedCustomerService.RemoveApiKeyCredentialAsync(publicKeyId, cancellationToken))
            .MustHaveHappenedOnceExactly();
    }

    [Theory]
    [AutoFakeItEasyData]
    public async Task Publish_Provisioned_After_Fresh_CustomerUpserted(
        [Frozen]
        IEventMapper eventMapper,
        [Frozen]
        IRepositoryFactory repositoryFactory,
        [Frozen]
        ICustomerRepository customerRepository,
        [Frozen]
        IUnitOfWork unitOfWork,
        [Frozen]
        ICustomerReadinessPublisher customerReadinessPublisher,
        [Frozen]
        EventContext eventContext,
        CustomerSubscriber sut,
        string customerId,
        string correlationId,
        CancellationToken cancellationToken)
    {
        var model = new CustomerModel
        {
            Id = customerId,
            EventRaisedAt = new DateTimeOffset(2026, 4, 2, 0, 0, 0, TimeSpan.Zero),
        };
        var existing = new CustomerEntity
        {
            Id = customerId,
            EventRaisedAt = new DateTimeOffset(2026, 4, 1, 0, 0, 0, TimeSpan.Zero),
        };
        var @event = new Event
        {
            Metadata = new ValueMetadata
            {
                Type = ValueType.CustomerUpserted,
                CorrelationId = correlationId,
            },
        };

        A.CallTo(() => repositoryFactory.CustomerRepository).Returns(customerRepository);
        A.CallTo(() => repositoryFactory.UnitOfWork).Returns(unitOfWork);
        A.CallTo(() => eventMapper.MapTo(@event)).Returns(model);
        A.CallTo(() => customerRepository.UpsertNakedAsync(customerId, false, cancellationToken)).Returns(existing);
        A.CallTo(() => unitOfWork.SaveChangesAsync(cancellationToken)).Returns(1);

        var result = await sut.HandleAsync(eventContext, new Key(), @event, cancellationToken);

        result.ShouldBe(EventSubscriberResults.Success);
        A.CallTo(() => customerReadinessPublisher.PublishProvisionedAsync(customerId, correlationId, cancellationToken))
            .MustHaveHappenedOnceExactly();
    }

    [Theory]
    [AutoFakeItEasyData]
    public async Task Not_Publish_After_Stale_CustomerUpserted(
        [Frozen]
        IEventMapper eventMapper,
        [Frozen]
        IRepositoryFactory repositoryFactory,
        [Frozen]
        ICustomerRepository customerRepository,
        [Frozen]
        ICustomerReadinessPublisher customerReadinessPublisher,
        [Frozen]
        EventContext eventContext,
        CustomerSubscriber sut,
        string customerId,
        CancellationToken cancellationToken)
    {
        var model = new CustomerModel
        {
            Id = customerId,
            EventRaisedAt = new DateTimeOffset(2026, 4, 1, 0, 0, 0, TimeSpan.Zero),
        };
        var existing = new CustomerEntity
        {
            Id = customerId,
            EventRaisedAt = new DateTimeOffset(2026, 4, 2, 0, 0, 0, TimeSpan.Zero),
        };
        var @event = new Event
        {
            Metadata = new ValueMetadata
            {
                Type = ValueType.CustomerUpserted,
            },
        };

        A.CallTo(() => repositoryFactory.CustomerRepository).Returns(customerRepository);
        A.CallTo(() => eventMapper.MapTo(@event)).Returns(model);
        A.CallTo(() => customerRepository.UpsertNakedAsync(customerId, false, cancellationToken)).Returns(existing);

        var result = await sut.HandleAsync(eventContext, new Key(), @event, cancellationToken);

        result.ShouldBe(EventSubscriberResults.Success);
        A.CallTo(() => customerReadinessPublisher.PublishProvisionedAsync(A<string>._, A<string?>._, cancellationToken))
            .MustNotHaveHappened();
    }

    [Theory]
    [AutoFakeItEasyData]
    public async Task Not_Publish_After_CustomerDeleted(
        [Frozen]
        IEventMapper eventMapper,
        [Frozen]
        IRepositoryFactory repositoryFactory,
        [Frozen]
        ICustomerRepository customerRepository,
        [Frozen]
        IUnitOfWork unitOfWork,
        [Frozen]
        ICustomerReadinessPublisher customerReadinessPublisher,
        [Frozen]
        EventContext eventContext,
        CustomerSubscriber sut,
        string customerId,
        CancellationToken cancellationToken)
    {
        var model = new CustomerModel
        {
            Id = customerId,
            EventRaisedAt = new DateTimeOffset(2026, 4, 2, 0, 0, 0, TimeSpan.Zero),
        };
        var existing = new CustomerEntity
        {
            Id = customerId,
            EventRaisedAt = new DateTimeOffset(2026, 4, 1, 0, 0, 0, TimeSpan.Zero),
        };
        var @event = new Event
        {
            Metadata = new ValueMetadata
            {
                Type = ValueType.CustomerDeleted,
            },
        };

        A.CallTo(() => repositoryFactory.CustomerRepository).Returns(customerRepository);
        A.CallTo(() => repositoryFactory.UnitOfWork).Returns(unitOfWork);
        A.CallTo(() => eventMapper.MapTo(@event)).Returns(model);
        A.CallTo(() => customerRepository.GetByIdAsync(customerId, false, cancellationToken)).Returns(existing);
        A.CallTo(() => unitOfWork.SaveChangesAsync(cancellationToken)).Returns(1);

        var result = await sut.HandleAsync(eventContext, new Key(), @event, cancellationToken);

        result.ShouldBe(EventSubscriberResults.Success);
        A.CallTo(() => customerReadinessPublisher.PublishProvisionedAsync(A<string>._, A<string?>._, cancellationToken))
            .MustNotHaveHappened();
    }
}
