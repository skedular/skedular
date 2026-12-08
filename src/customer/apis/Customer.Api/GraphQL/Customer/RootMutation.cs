using Customer.Api.Mappers;
using Customer.Api.Models;
using Customer.Api.Services;
using Customer.Shared.Services;
using HotChocolate;
using HotChocolate.Types;

namespace Customer.Api.GraphQL.Customer;

[MutationType]
[GraphQLDescription("Customer profile updates and API key management.")]
public class RootMutation(IGraphQlMapper graphQlMapper)
{
    [GraphQLDescription("Creates an API key for the signed-in customer. Requires bearer authentication; the credential is returned only once.")]
    [UseResolverScope]
    public async Task<CreateMyApiKeyPayload> CreateMyApiKeyAsync(
        [GraphQLDescription("The label and optional expiration for the new key.")]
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
        [GraphQLDescription("The key identifier to revoke.")]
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
    [GraphQLDescription("Updates the signed-in customer's profile fields selected in fieldsToUpdate.")]
    public async Task<CustomerPayload> UpdateMyCustomerDetailsAsync(
        [GraphQLDescription("The selected profile fields and their replacement values.")]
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
    [GraphQLDescription("Updates a customer profile when the caller has permission to manage that customer.")]
    public async Task<CustomerPayload> UpdateCustomerDetailsAsync(
        [GraphQLDescription("The customer identifier and selected profile fields with their replacement values.")]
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
