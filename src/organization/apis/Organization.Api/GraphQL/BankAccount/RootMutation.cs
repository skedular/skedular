using Enterprise.Shared.Sanitization;
using HotChocolate;
using HotChocolate.Types;
using Organization.Api.Mappers;
using Organization.Api.Services;

namespace Organization.Api.GraphQL.BankAccount;

[MutationType]
[GraphQLDescription("Organization GraphQL mutation operations.")]
public class RootMutation(IGraphQlMapper graphQlMapper)
{
    [UseResolverScope]
    [GraphQLDescription("Creates organization bank account and returns the updated result with any validation errors.")]
    public async Task<OrganizationBankAccountPayload> AddOrganizationBankAccountAsync(
        [GraphQLDescription("Input values for the addOrganizationBankAccount operation.")]
        AddOrganizationBankAccountInput input,
        [Service]
        IOrganizationBankAccountService organizationBankAccountService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            OrganizationBankAccount =
                graphQlMapper.MapTo(await organizationBankAccountService.AddAsync(graphQlMapper.MapTo(input), cancellationToken))!,
        };

    [UseResolverScope]
    [GraphQLDescription("Updates organization bank account and returns the updated result with any validation errors.")]
    public async Task<OrganizationBankAccountPayload> UpdateOrganizationBankAccountAsync(
        [GraphQLDescription("Input values for the updateOrganizationBankAccount operation.")]
        UpdateOrganizationBankAccountInput input,
        [Service]
        IOrganizationBankAccountService organizationBankAccountService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            OrganizationBankAccount =
                graphQlMapper.MapTo(await organizationBankAccountService.UpdatePatchAsync(graphQlMapper.MapTo(input), cancellationToken))!,
        };

    [UseResolverScope]
    [GraphQLDescription("Deletes organization bank account and returns the updated result with any validation errors.")]
    public async Task<OrganizationBankAccountPayload> DeleteOrganizationBankAccountAsync(
        [GraphQLDescription("Input values for the deleteOrganizationBankAccount operation.")]
        DeleteOrganizationBankAccountInput input,
        [Service]
        IOrganizationBankAccountService organizationBankAccountService,
        CancellationToken cancellationToken) =>
        new()
        {
            ClientMutationId = input.ClientMutationId,
            OrganizationBankAccount = graphQlMapper.MapTo(await organizationBankAccountService.DeleteAsync(input.Id, cancellationToken))!,
        };

    [UseResolverScope]
    [GraphQLDescription("Deletes organization bank accounts and returns the updated result with any validation errors.")]
    public async Task<OrganizationBankAccountsPayload> DeleteOrganizationBankAccountsAsync(
        [GraphQLDescription("Input values for the deleteOrganizationBankAccounts operation.")]
        DeleteOrganizationBankAccountsInput input,
        [Service]
        IOrganizationBankAccountService organizationBankAccountService,
        CancellationToken cancellationToken)
    {
        var resources = await organizationBankAccountService.DeleteAsync([.. input.Ids.RemoveInvalidIds()], cancellationToken);
        return new OrganizationBankAccountsPayload
        {
            ClientMutationId = input.ClientMutationId,
            OrganizationBankAccounts = resources.Select(graphQlMapper.MapTo)!,
        };
    }

    [UseResolverScope]
    [GraphQLDescription("Sets organization bank account as default and returns the updated result with any validation errors.")]
    public async Task<OrganizationBankAccountPayload> SetOrganizationBankAccountAsDefaultAsync(
        [GraphQLDescription("Input values for the setOrganizationBankAccountAsDefault operation.")]
        SetOrganizationBankAccountAsDefaultInput input,
        [Service]
        IOrganizationBankAccountService organizationBankAccountService,
        CancellationToken cancellationToken)
    {
        var account = await organizationBankAccountService.SetAsDefaultAsync(input.Id, cancellationToken);
        return new OrganizationBankAccountPayload
        {
            ClientMutationId = input.ClientMutationId,
            OrganizationBankAccount = graphQlMapper.MapTo(account)!,
        };
    }
}
