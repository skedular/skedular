using HotChocolate;

namespace Organization.Api.GraphQL.BankAccount;

[GraphQLName("OrganizationBankAccountsPayload")]
[GraphQLDescription("Result returned by organization bank accounts mutations, including any operation errors.")]
public class OrganizationBankAccountsPayload
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Organization bank accounts for the organization bank accounts payload.")]
    [GraphQLName("organizationBankAccounts")]
    public IEnumerable<OrganizationBankAccountDetails> OrganizationBankAccounts { get; set; } = [];
}
