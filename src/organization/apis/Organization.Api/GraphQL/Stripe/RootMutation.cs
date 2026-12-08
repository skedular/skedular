using Enterprise.Shared.Sanitization;
using HotChocolate;
using HotChocolate.Types;
using Organization.Api.Mappers;
using Organization.Api.Services;

namespace Organization.Api.GraphQL.Stripe;

[MutationType]
[GraphQLDescription("Organization GraphQL mutation operations.")]
public class RootMutation(IGraphQlMapper graphQlMapper)
{
    [UseResolverScope]
    [GraphQLDescription("Creates organization stripe connect account and returns the updated result with any validation errors.")]
    public async Task<OrganizationStripeConnectAccountPayload> AddOrganizationStripeConnectAccountAsync(
        [GraphQLDescription("Input values for the addOrganizationStripeConnectAccount operation.")]
        AddOrganizationStripeConnectAccountInput input,
        [Service]
        IOrganizationStripeConnectAccountService organizationStripeConnectAccountService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            OrganizationStripeConnectAccount = graphQlMapper.MapTo(
                await organizationStripeConnectAccountService.AddAsync(
                    input.Id,
                    input.OrganizationId,
                    input.OrganizationCustomDomain,
                    input.Name,
                    input.RedirectUrl,
                    cancellationToken))!,
        };

    [UseResolverScope]
    [GraphQLDescription("Updates organization stripe connect account and returns the updated result with any validation errors.")]
    public async Task<OrganizationStripeConnectAccountPayload> UpdateOrganizationStripeConnectAccountAsync(
        [GraphQLDescription("Input values for the updateOrganizationStripeConnectAccount operation.")]
        UpdateOrganizationStripeConnectAccountInput input,
        [Service]
        IOrganizationStripeConnectAccountService organizationStripeConnectAccountService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            OrganizationStripeConnectAccount =
                graphQlMapper.MapTo(await organizationStripeConnectAccountService.UpdatePatchAsync(graphQlMapper.MapTo(input), cancellationToken))!,
        };

    [UseResolverScope]
    [GraphQLDescription("Deletes organization stripe connect account and returns the updated result with any validation errors.")]
    public async Task<OrganizationStripeConnectAccountPayload> DeleteOrganizationStripeConnectAccountAsync(
        [GraphQLDescription("Input values for the deleteOrganizationStripeConnectAccount operation.")]
        DeleteOrganizationStripeConnectAccountInput input,
        [Service]
        IOrganizationStripeConnectAccountService organizationStripeConnectAccountService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            OrganizationStripeConnectAccount =
                graphQlMapper.MapTo(await organizationStripeConnectAccountService.DeleteAsync(input.Id, cancellationToken))!,
        };

    [UseResolverScope]
    [GraphQLDescription("Deletes organization stripe connect accounts and returns the updated result with any validation errors.")]
    public async Task<OrganizationStripeConnectAccountsPayload> DeleteOrganizationStripeConnectAccountsAsync(
        [GraphQLDescription("Input values for the deleteOrganizationStripeConnectAccounts operation.")]
        DeleteOrganizationStripeConnectAccountsInput input,
        [Service]
        IOrganizationStripeConnectAccountService organizationStripeConnectAccountService,
        CancellationToken cancellationToken)
    {
        var accounts = await organizationStripeConnectAccountService.DeleteAsync([.. input.Ids.RemoveInvalidIds()], cancellationToken);
        return new OrganizationStripeConnectAccountsPayload
        {
            ClientMutationId = input.ClientMutationId,
            OrganizationStripeConnectAccounts = accounts.Select(item => graphQlMapper.MapTo(item)!),
        };
    }

    [UseResolverScope]
    [GraphQLDescription("Sets organization stripe connect account as default and returns the updated result with any validation errors.")]
    public async Task<OrganizationStripeConnectAccountPayload> SetOrganizationStripeConnectAccountAsDefaultAsync(
        [GraphQLDescription("Input values for the setOrganizationStripeConnectAccountAsDefault operation.")]
        SetOrganizationStripeConnectAccountAsDefaultInput input,
        [Service]
        IOrganizationStripeConnectAccountService organizationStripeConnectAccountService,
        CancellationToken cancellationToken)
    {
        var account = await organizationStripeConnectAccountService.SetAsDefaultAsync(input.Id, cancellationToken);
        return new OrganizationStripeConnectAccountPayload
        {
            ClientMutationId = input.ClientMutationId,
            OrganizationStripeConnectAccount = graphQlMapper.MapTo(account)!,
        };
    }
}
