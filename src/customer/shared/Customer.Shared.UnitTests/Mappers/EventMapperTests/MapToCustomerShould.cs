using Api.Shared.Services.Models;
using Customer.Shared.Mappers;
using Customer.Shared.Models;

namespace Customer.Shared.UnitTests.Mappers.EventMapperTests;

[Trait(CategoryNames.Key, CategoryNames.Unit)]
public class MapToCustomerShould
{
    [Fact]
    public void Publish_full_identity_set_with_only_active_api_key_metadata()
    {
        var activeIdentity = CreateApiKeyIdentity("active", "public-active", new string('a', 64));
        var revokedIdentity = CreateApiKeyIdentity("revoked", "public-revoked", new string('b', 64));
        revokedIdentity.ApiKeyCredential!.RevokedAt = DateTimeOffset.UtcNow;
        var providerIdentity = new Identity
        {
            Id = "provider",
            Kind = IdentityKind.Provider,
            Email = "customer@example.com",
        };
        var customer = new Models.Customer
        {
            Id = "customer",
            Type = CustomerType.Registered,
            PersonalInformationVisibility = PersonalInformationVisibility.Visible,
            Identities = [providerIdentity, activeIdentity, revokedIdentity],
        };

        var result = new EventMapper().MapTo(customer);

        result.Identities.Select(item => item.Id).ShouldBe(["provider", "active"]);
        result.Identities[1].ApiKeyCredential.PublicKeyId.ShouldBe("public-active");
        result.Identities[1].ApiKeyCredential.Verifier.ShouldBe(new string('a', 64));
        result.Identities[1].ApiKeyCredential.IdentityId.ShouldBe("active");
        result.Identities[1].ApiKeyCredential.ToString().ShouldNotContain("encrypted");
    }

    private static Identity CreateApiKeyIdentity(string id, string publicKeyId, string verifier)
    {
        var identity = new Identity
        {
            Id = id,
            Kind = IdentityKind.ApiKey,
        };
        identity.ApiKeyCredential = new ApiKeyCredential
        {
            IdentityId = id,
            Identity = identity,
            PublicKeyId = publicKeyId,
            Verifier = verifier,
            EncryptedSecret = "encrypted-secret-material",
        };
        return identity;
    }
}
