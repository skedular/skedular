using Customer.Api.GraphQL.Customer;
using Customer.Shared.Services;
using Microsoft.AspNetCore.Http;

namespace Customer.Api.UnitTests.GraphQL.Customer;

[Trait(CategoryNames.Key, CategoryNames.Unit)]
public class CreateMyApiKeyAsyncShould
{
    [Theory]
    [AutoFakeItEasyData]
    public async Task Return_the_generated_secret_with_no_store_headers(
        [Frozen]
        ICustomerApiKeyService apiKeyService,
        [Frozen]
        IHttpContextAccessor httpContextAccessor,
        RootMutation sut,
        string label,
        string secret,
        string clientMutationId,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        var input = new CreateMyApiKeyInput
        {
            Label = label,
            ClientMutationId = clientMutationId,
        };
        var details = new CustomerApiKeyDetails("identity-id", label, now, null, null);
        httpContextAccessor.HttpContext = new DefaultHttpContext();
        A.CallTo(() => apiKeyService.CreateMyApiKeyAsync(label, null, cancellationToken))
            .Returns(new CreatedCustomerApiKey(details, secret));

        var result = await sut.CreateMyApiKeyAsync(input, apiKeyService, httpContextAccessor, cancellationToken);

        result.Secret.ShouldBe(secret);
        result.Key.Id.ShouldBe(details.Id);
        result.ClientMutationId.ShouldBe(clientMutationId);
        httpContextAccessor.HttpContext.Response.Headers.CacheControl.ToString().ShouldBe("no-store");
        httpContextAccessor.HttpContext.Response.Headers.Pragma.ToString().ShouldBe("no-cache");
    }
}
