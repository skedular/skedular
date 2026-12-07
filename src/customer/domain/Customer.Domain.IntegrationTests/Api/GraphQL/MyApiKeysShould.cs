using System.Security.Cryptography;
using System.Text;
using Api.Shared.Services.Models;
using Confluent.Kafka;
using Customer.Domain.IntegrationTests.Skedular.GraphQL.V1;
using Customer.Shared.Database.Entities;
using Customer.Shared.Mappers;
using Customer.Shared.Repositories;
using Enterprise.Shared.Messaging.Kafka.Configurations;
using Enterprise.Shared.Security.ApiKey;
using Microsoft.EntityFrameworkCore;
using IdentityKindConstants = Customer.Shared.Models.IdentityKindConstants;
using CustomerEntity = Customer.Shared.Database.Entities.Customer;
using CustomerEvent = Api.Shared.Clients.Events.Skedular.Customer.V1.Customer;
using EventIdentityKind = Api.Shared.Clients.Events.Skedular.Customer.V1.IdentityKind;

namespace Customer.Domain.IntegrationTests.Api.GraphQL;

[Trait(CategoryNames.Key, CategoryNames.Integration)]
[Collection("Customer.Api")]
public class MyApiKeysShould(
    ICreateMyApiKeyMutation createMyApiKeyMutation,
    IMyApiKeysQuery myApiKeysQuery,
    IRevokeMyApiKeyMutation revokeMyApiKeyMutation,
    IUpdateMyCustomerPatchSaveMutation updateMyCustomerPatchSaveMutation,
    IRepositoryFactory repositoryFactory,
    IEntityMapper entityMapper,
    IEventMapper eventMapper,
    KafkaConfiguration kafkaConfiguration)
{
    [Theory]
    [AutoFakeItEasyData]
    public async Task Create_list_and_revoke_customer_keys_with_encrypted_persistence(
        string customerId,
        string identityId,
        string firstLabel,
        string secondLabel,
        string customerName,
        CancellationToken cancellationToken)
    {
        var customer = repositoryFactory.CustomerRepository.Add(new CustomerEntity
        {
            Id = customerId,
            Type = CustomerTypeConstants.Registered,
            PersonalInformationVisibility = PersonalInformationVisibilityConstants.Visible,
        });
        repositoryFactory.IdentityRepository.Add(new Identity
        {
            Id = identityId,
            Customer = customer,
        });
        await repositoryFactory.UnitOfWork.SaveChangesAsync(cancellationToken);

        TestBearerTokenHandler.SetToken(identityId);
        try
        {
            var firstResult = await createMyApiKeyMutation.ExecuteAsync(firstLabel, cancellationToken);
            var secondResult = await createMyApiKeyMutation.ExecuteAsync(secondLabel, cancellationToken);
            firstResult.Errors.Select(error => error.Message).ShouldBeEmpty();
            secondResult.Errors.Select(error => error.Message).ShouldBeEmpty();
            var first = firstResult.Data.ShouldNotBeNull().CreateMyApiKey.ShouldNotBeNull();
            var second = secondResult.Data.ShouldNotBeNull().CreateMyApiKey.ShouldNotBeNull();
            first.Key.Id.ShouldNotBe(second.Key.Id);
            first.Secret.ShouldNotBe(second.Secret);
            first.Key.ExpiresAt.ShouldBeNull();

            TestBearerTokenHandler.SetToken(first.Secret, "ApiKey");
            var apiKeyProfileUpdate = await updateMyCustomerPatchSaveMutation.ExecuteAsync(
                [CustomerDetailsPatchField.Name],
                customerName,
                null,
                null,
                cancellationToken);
            apiKeyProfileUpdate.Errors.Select(error => error.Message).ShouldBeEmpty();
            apiKeyProfileUpdate.Data.ShouldNotBeNull().UpdateMyCustomerDetails.Customer.Name.ShouldBe(customerName);

            ApiKeySecret.TryParse(first.Secret, out var firstPublicKeyId, out var firstSecret).ShouldBeTrue();
            ApiKeySecret.TryParse(second.Secret, out var secondPublicKeyId, out var secondSecret).ShouldBeTrue();

            TestBearerTokenHandler.SetToken(identityId);
            var persistedCredentials = await repositoryFactory.ApiKeyCredentialRepository.GetByCustomerIdAsync(customerId, cancellationToken);
            persistedCredentials.Count.ShouldBe(2);
            persistedCredentials.ShouldContain(item =>
                item.PublicKeyId == firstPublicKeyId &&
                item.EncryptedSecret != firstSecret &&
                item.Verifier == ApiKeySecret.ComputeVerifier(firstSecret));
            persistedCredentials.ShouldContain(item =>
                item.PublicKeyId == secondPublicKeyId &&
                item.EncryptedSecret != secondSecret &&
                item.Verifier == ApiKeySecret.ComputeVerifier(secondSecret));

            var publishedCustomer = await GetEventCustomerAsync(customerId, cancellationToken);
            var publishedApiKeyIds = publishedCustomer.Identities
                .Where(item => item.Kind == EventIdentityKind.ApiKey)
                .Select(item => item.Id)
                .ToArray();
            publishedApiKeyIds.ShouldContain(first.Key.Id);
            publishedApiKeyIds.ShouldContain(second.Key.Id);
            publishedCustomer.Identities.ShouldContain(item => item.Id == identityId);
            await AssertCustomerEventPublishedAsync(
                customerId,
                [firstPublicKeyId, secondPublicKeyId],
                [],
                cancellationToken);

            var listed = await myApiKeysQuery.ExecuteAsync(cancellationToken);
            listed.Errors.Select(error => error.Message).ShouldBeEmpty();
            listed.Data.ShouldNotBeNull().MyApiKeys.Select(item => item.Id).ShouldContain(first.Key.Id);
            listed.Data.MyApiKeys.Select(item => item.Id).ShouldContain(second.Key.Id);

            var revoked = await revokeMyApiKeyMutation.ExecuteAsync(first.Key.Id, cancellationToken);
            revoked.Errors.Select(error => error.Message).ShouldBeEmpty();
            revoked.Data.ShouldNotBeNull().RevokeMyApiKey.Key.RevokedAt.ShouldNotBeNull();
            var credentialsAfterRevoke = await repositoryFactory.ApiKeyCredentialRepository.GetByCustomerIdAsync(customerId, cancellationToken);
            credentialsAfterRevoke.Single(item => item.IdentityId == first.Key.Id).RevokedAt.ShouldNotBeNull();
            credentialsAfterRevoke.Single(item => item.IdentityId == second.Key.Id).RevokedAt.ShouldBeNull();

            var revokedCustomerEvent = await GetEventCustomerAsync(customerId, cancellationToken);
            var remainingEventKeys = revokedCustomerEvent.Identities
                .Where(item => item.Kind == EventIdentityKind.ApiKey)
                .Select(item => item.Id)
                .ToArray();
            remainingEventKeys.ShouldNotContain(first.Key.Id);
            remainingEventKeys.ShouldContain(second.Key.Id);
            await AssertCustomerEventPublishedAsync(
                customerId,
                [secondPublicKeyId],
                [firstPublicKeyId],
                cancellationToken);

            var duplicateKeyIdentityId = Guid.NewGuid().ToString();
            repositoryFactory.IdentityRepository.Add(new Identity
            {
                Id = duplicateKeyIdentityId,
                CustomerId = customerId,
                Kind = IdentityKindConstants.ApiKey,
            });
            repositoryFactory.ApiKeyCredentialRepository.Add(new ApiKeyCredential
            {
                Id = Guid.NewGuid().ToString(),
                IdentityId = duplicateKeyIdentityId,
                PublicKeyId = secondPublicKeyId,
                EncryptedSecret = "encrypted-test-value",
                Verifier = Convert.ToHexString(SHA256.HashData(Guid.NewGuid().ToByteArray())),
                Label = "duplicate-public-key-id",
            });

            await Should.ThrowAsync<DbUpdateException>(async () =>
                await repositoryFactory.UnitOfWork.SaveChangesAsync(cancellationToken));
        }
        finally
        {
            TestBearerTokenHandler.ClearToken();
        }
    }

    private async Task<CustomerEvent> GetEventCustomerAsync(
        string customerId,
        CancellationToken cancellationToken)
    {
        var entity = await repositoryFactory.CustomerRepository.GetByIdUntrackedAsync(customerId, cancellationToken);
        entity.ShouldNotBeNull();
        return eventMapper.MapTo(entityMapper.MapTo(entity));
    }

    private Task AssertCustomerEventPublishedAsync(
        string customerId,
        IReadOnlyList<string> requiredPublicKeyIds,
        IReadOnlyList<string> absentPublicKeyIds,
        CancellationToken cancellationToken)
    {
        using var consumer = new ConsumerBuilder<byte[], byte[]>(new ConsumerConfig
        {
            BootstrapServers = kafkaConfiguration.BootstrapServers,
            GroupId = $"customer-api-key-test-{Guid.NewGuid():N}",
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = false,
        }).Build();
        consumer.Subscribe($"{kafkaConfiguration.OutgoingTopicPrefix}.customer.v1.event");

        var customerIdBytes = Encoding.UTF8.GetBytes(customerId);
        var requiredPublicKeyBytes = requiredPublicKeyIds.Select(Encoding.UTF8.GetBytes).ToArray();
        var absentPublicKeyBytes = absentPublicKeyIds.Select(Encoding.UTF8.GetBytes).ToArray();
        var deadline = DateTimeOffset.UtcNow.AddSeconds(20);

        while (DateTimeOffset.UtcNow < deadline)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var message = consumer.Consume(TimeSpan.FromMilliseconds(250));
            if (message?.Message is null || !Contains(message.Message.Key, customerIdBytes))
            {
                continue;
            }

            var payload = message.Message.Value;
            if (requiredPublicKeyBytes.All(value => Contains(payload, value)) &&
                absentPublicKeyBytes.All(value => !Contains(payload, value)))
            {
                return Task.CompletedTask;
            }
        }

        throw new TimeoutException("The expected customer API-key snapshot was not published to Kafka.");
    }

    private static bool Contains(byte[] source, byte[] value) => source.AsSpan().IndexOf(value) >= 0;
}
