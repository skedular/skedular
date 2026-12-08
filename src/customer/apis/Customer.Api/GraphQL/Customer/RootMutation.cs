using Customer.Api.Mappers;
using Customer.Api.Models;
using Customer.Api.Services;
using Customer.Shared.Services;
using HotChocolate;
using HotChocolate.Types;

namespace Customer.Api.GraphQL.Customer;

[MutationType]
public class RootMutation(IGraphQlMapper graphQlMapper)
{
    [GraphQLDescription("Creates an API key for the signed-in customer. Requires bearer authentication; the credential is returned only once.")]
    [UseResolverScope]
    public async Task<CreateMyApiKeyPayload> CreateMyApiKeyAsync(
        CreateMyApiKeyInput input,
        [Service]
        ICustomerApiKeyService apiKeyService,
        [Service]
        IHttpContextAccessor httpContextAccessor,
        CancellationToken cancellationToken)
    {
        if (httpContextAccessor.HttpContext is not null)
        {
            httpContextAccessor.HttpContext.Response.Headers.CacheControl = "no-store";
            httpContextAccessor.HttpContext.Response.Headers.Pragma = "no-cache";
        }

        var created = await apiKeyService.CreateMyApiKeyAsync(input.Label, input.ExpiresAt, cancellationToken);
        return new CreateMyApiKeyPayload
        {
            Key = CustomerApiKey.Map(created.Key),
            Secret = created.Secret,
            ClientMutationId = input.ClientMutationId,
        };
    }

    [GraphQLDescription("Revokes an API key owned by the signed-in customer. Requires bearer authentication.")]
    [UseResolverScope]
    public async Task<RevokeMyApiKeyPayload> RevokeMyApiKeyAsync(
        RevokeMyApiKeyInput input,
        [Service]
        ICustomerApiKeyService apiKeyService,
        CancellationToken cancellationToken)
    {
        var revoked = await apiKeyService.RevokeMyApiKeyAsync(input.Id, cancellationToken);
        return new RevokeMyApiKeyPayload
        {
            Key = CustomerApiKey.Map(revoked),
            ClientMutationId = input.ClientMutationId,
        };
    }

    [UseResolverScope]
    public async Task<CustomerPayload> UpdateMyCustomerDetailsAsync(
        UpdateMyCustomerDetailsInput input,
        [Service]
        ICustomerDetailsService customerDetailsService,
        CancellationToken cancellationToken)
    {
        var customer = await customerDetailsService.UpdateMyCustomerDetailsAsync(ToPatchRequest(input), cancellationToken);
        return new CustomerPayload
        {
            ClientMutationId = input.ClientMutationId,
            Customer = graphQlMapper.MapTo(customer),
        };
    }

    [UseResolverScope]
    public async Task<CustomerPayload> UpdateCustomerDetailsAsync(
        UpdateCustomerDetailsInput input,
        [Service]
        ICustomerDetailsService customerDetailsService,
        CancellationToken cancellationToken)
    {
        var customer = await customerDetailsService.UpdateCustomerDetailsAsync(input.Id, ToPatchRequest(input), cancellationToken);

        return new CustomerPayload
        {
            ClientMutationId = input.ClientMutationId,
            Customer = graphQlMapper.MapTo(customer),
        };
    }

    private static CustomerDetailsPatchRequest ToPatchRequest(UpdateMyCustomerDetailsInput input) =>
        new(
            input.FieldsToUpdate,
            input.Timezone,
            input.Designation,
            input.Title,
            input.Name,
            input.GivenName,
            input.MiddleName,
            input.FamilyName,
            input.PhoneNumber,
            input.PersonalInformationVisibility);

    private static CustomerDetailsPatchRequest ToPatchRequest(UpdateCustomerDetailsInput input) =>
        new(
            input.FieldsToUpdate,
            input.Timezone,
            input.Designation,
            input.Title,
            input.Name,
            input.GivenName,
            input.MiddleName,
            input.FamilyName,
            input.PhoneNumber,
            input.PersonalInformationVisibility);
}
