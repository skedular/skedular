using Customer.Shared.Models;
using Customer.Shared.Repositories;
using Customer.Shared.Services;
using Enterprise.Shared.Context;
using ApiKeyCredential = Customer.Shared.Database.Entities.ApiKeyCredential;
using Identity = Customer.Shared.Database.Entities.Identity;

namespace Customer.Shared.UnitTests.Services.CustomerApiKeyServiceTests;

[Trait(CategoryNames.Key, CategoryNames.Unit)]
public class GetMyApiKeysAsyncShould
{
    [Theory]
    [AutoFakeItEasyData]
    public async Task Return_only_the_current_customers_api_key_metadata_in_created_order(
        [Frozen]
        IContext context,
        [Frozen]
        IRepositoryFactory repositoryFactory,
        [Frozen]
        ICustomerRepository customerRepository,
        CustomerApiKeyService sut,
        string verifiableToken,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        var customer = new Database.Entities.Customer
        {
            Id = "customer-id",
        };
        var first = CreateIdentity("key-1", "Public Key 1", now);
        var second = CreateIdentity("key-2", "Public Key 2", now.AddSeconds(1));
        var providerIdentity = new Identity
        {
            Id = "provider-id",
            CustomerId = customer.Id,
            Kind = IdentityKindConstants.Provider,
        };
        customer.Identities = [first, providerIdentity, second];
        A.CallTo(() => context.GetAuthenticationMethod()).Returns(RequestAuthenticationMethod.Bearer);
        A.CallTo(() => context.GetVerifiableToken()).Returns(verifiableToken);
        A.CallTo(() => repositoryFactory.CustomerRepository).Returns(customerRepository);
        A.CallTo(() => customerRepository.GetByVerifiableTokenAsync(verifiableToken, cancellationToken)).Returns(customer);

        var result = await sut.GetMyApiKeysAsync(cancellationToken);

        result.Select(item => item.Id).ShouldBe(["key-2", "key-1"]);
        result.Select(item => item.Label).ShouldBe(["Public Key 2", "Public Key 1"]);
    }

    private static Identity CreateIdentity(string id, string label, DateTimeOffset createdAt)
    {
        var identity = new Identity
        {
            Id = id,
            CustomerId = "customer-id",
            Kind = IdentityKindConstants.ApiKey,
        };
        identity.ApiKeyCredential = new ApiKeyCredential
        {
            IdentityId = id,
            Identity = identity,
            PublicKeyId = $"public-{id}",
            EncryptedSecret = "ciphertext",
            Verifier = new string('b', 64),
            Label = label,
            CreatedAt = createdAt,
        };
        return identity;
    }
}
