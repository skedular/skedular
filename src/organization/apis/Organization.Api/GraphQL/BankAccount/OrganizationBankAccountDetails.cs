using Enterprise.Shared.GraphQL.Types;
using HotChocolate;
using Organization.Api.GraphQL.Organization;

namespace Organization.Api.GraphQL.BankAccount;

[GraphQLName("OrganizationBankAccountDetails")]
[GraphQLDescription("Detailed information about organization bank account.")]
public class OrganizationBankAccountDetails : Node
{
    [GraphQLDescription("Whether the organization bank account is the default selection.")]
    [GraphQLName("isDefault")]
    public bool IsDefault { get; set; }


    [GraphQLDescription("Display name shown for the organization bank account.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;


    [GraphQLDescription("Bank name for the organization bank account.")]
    [GraphQLName("bankName")]
    public string BankName { get; set; } = string.Empty;


    [GraphQLDescription("Account holder name for the organization bank account.")]
    [GraphQLName("accountHolderName")]
    public string AccountHolderName { get; set; } = string.Empty;


    [GraphQLDescription("Account number for the organization bank account.")]
    [GraphQLName("accountNumber")]
    public string AccountNumber { get; set; } = string.Empty;


    [GraphQLDescription("Country in which the organization bank account is located.")]
    [GraphQLName("country")]
    public string Country { get; set; } = string.Empty;


    [GraphQLDescription("Country code for the organization bank account address.")]
    [GraphQLName("countryCode")]
    public string? CountryCode { get; set; }


    [GraphQLDescription("Organization that owns or scopes the organization bank account.")]
    [GraphQLName("organization")]
    public OrganizationDetails Organization { get; set; } = new();
}
