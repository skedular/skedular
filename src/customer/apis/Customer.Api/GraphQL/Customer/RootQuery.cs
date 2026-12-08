using Api.Shared.Services;
using Api.Shared.Services.Models;
using Customer.Api.Mappers;
using Customer.Api.Services;
using Customer.Shared.Services;
using HotChocolate;
using HotChocolate.Types;
using HotChocolate.Types.Composite;
using HotChocolate.Types.Relay;

namespace Customer.Api.GraphQL.Customer;

[QueryType]
public class RootQuery(IGraphQlMapper graphQlMapper)
{
    [GraphQLDescription("Lists the visibility choices customers can select for personal information in their profile.")]
    public IEnumerable<PersonalInformationVisibilityDetails> PersonalInformationVisibilityTypes() =>
    [
        new()
        {
            Type = PersonalInformationVisibility.Visible,
            Name = PersonalInformationVisibility.Visible.ToPersonalInformationVisibilityName(),
        },
        new()
        {
            Type = PersonalInformationVisibility.Redacted,
            Name = PersonalInformationVisibility.Redacted.ToPersonalInformationVisibilityName(),
        },
    ];

    [GraphQLDescription("Returns the profile of the signed-in customer, including preferences and available payment methods.")]
    [UseResolverScope]
    public async Task<CustomerDetails> MeAsync([Service] ICustomerService customerService, CancellationToken cancellationToken) =>
        graphQlMapper.MapTo(await customerService.GetMeAsync(true, cancellationToken));

    [GraphQLDescription("Returns a customer profile by its identifier when the caller is authorized to view it.")]
    [UseResolverScope]
    public async Task<CustomerDetails?> CustomerAsync(
        [GraphQLDescription("The stable identifier of the customer to retrieve.")]
        string id,
        [Service]
        ICustomerService customerService,
        CancellationToken cancellationToken) =>
        graphQlMapper.MapTo(await customerService.GetByIdAsync(id, false, cancellationToken));

    [GraphQLDescription("Resolves a customer entity by its stable identifier for federated schema execution.")]
    [UseResolverScope]
    [Lookup]
    [Internal]
    public async Task<CustomerDetails?> CustomerByIdAsync(
        [GraphQLDescription("The stable identifier used to resolve the federated customer entity.")] [ID]
        string id,
        [Service]
        ICustomerService customerService,
        CancellationToken cancellationToken)
    {
        try
        {
            return graphQlMapper.MapTo(await customerService.GetByIdAsync(id, false, cancellationToken));
        }
        catch (CustomerNotFound)
        {
            return null;
        }
    }

    [GraphQLDescription("Lists API key metadata for the signed-in customer without exposing key secrets.")]
    [UseResolverScope]
    public async Task<IReadOnlyList<CustomerApiKey>> MyApiKeysAsync(
        [Service]
        ICustomerApiKeyService apiKeyService,
        CancellationToken cancellationToken) =>
        (await apiKeyService.GetMyApiKeysAsync(cancellationToken)).Select(CustomerApiKey.Map).ToArray();
}
