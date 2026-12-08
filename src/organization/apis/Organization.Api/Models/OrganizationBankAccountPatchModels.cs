using HotChocolate;

namespace Organization.Api.Models;

[GraphQLName("OrganizationBankAccountPatchField")]
[GraphQLDescription("Detailed information about organization bank account patch field.")]
public enum OrganizationBankAccountPatchField
{
    [GraphQLDescription("Name.")]
    Name,

    [GraphQLDescription("Bank name.")]
    BankName,

    [GraphQLDescription("Account holder name.")]
    AccountHolderName,

    [GraphQLDescription("Account number.")]
    AccountNumber,

    [GraphQLDescription("Country.")]
    Country,
}

public record OrganizationBankAccountPatchRequest(
    string Id,
    IReadOnlySet<OrganizationBankAccountPatchField> FieldsToUpdate,
    string? Name,
    string? BankName,
    string? AccountHolderName,
    string? AccountNumber,
    string? Country);
