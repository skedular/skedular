using HotChocolate;
using Organization.Api.Models;

namespace Organization.Api.GraphQL.BankAccount;

[GraphQLName("UpdateOrganizationBankAccountInput")]
[GraphQLDescription("Input values for update organization bank account operations.")]
public class UpdateOrganizationBankAccountInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Stable identifier for this record.")]
    [GraphQLName("id")]
    public string Id { get; set; } = string.Empty;


    [GraphQLDescription("Fields to update; omitted fields retain their current values.")]
    [GraphQLName("fieldsToUpdate")]
    public HashSet<OrganizationBankAccountPatchField> FieldsToUpdate { get; set; } = [];


    [GraphQLDescription("Display name to assign to the record.")]
    [GraphQLName("name")]
    public string? Name { get; set; }


    [GraphQLDescription("Bank name value to set on the update organization bank account request.")]
    [GraphQLName("bankName")]
    public string? BankName { get; set; }


    [GraphQLDescription("Account holder name value to set on the update organization bank account request.")]
    [GraphQLName("accountHolderName")]
    public string? AccountHolderName { get; set; }


    [GraphQLDescription("Account number value to set on the update organization bank account request.")]
    [GraphQLName("accountNumber")]
    public string? AccountNumber { get; set; }


    [GraphQLDescription("Country for the address.")]
    [GraphQLName("country")]
    public string? Country { get; set; }
}
