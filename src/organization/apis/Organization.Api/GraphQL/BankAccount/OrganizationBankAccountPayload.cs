using HotChocolate;

namespace Organization.Api.GraphQL.BankAccount;

[GraphQLName("OrganizationBankAccountPayload")]
[GraphQLDescription("Result returned by organization bank account mutations, including any operation errors.")]
public class OrganizationBankAccountPayload
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Organization bank account for the organization bank account payload.")]
    [GraphQLName("organizationBankAccount")]
    public OrganizationBankAccountDetails OrganizationBankAccount { get; set; } = new();
}
