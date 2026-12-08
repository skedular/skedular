using HotChocolate;

namespace Organization.Api.GraphQL.BankAccount;

[GraphQLName("DeleteOrganizationBankAccountsInput")]
[GraphQLDescription("Input values for delete organization bank accounts operations.")]
public class DeleteOrganizationBankAccountsInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Identifiers of the records to include in the operation.")]
    [GraphQLName("ids")]
    public IEnumerable<string> Ids { get; set; } = [];
}
