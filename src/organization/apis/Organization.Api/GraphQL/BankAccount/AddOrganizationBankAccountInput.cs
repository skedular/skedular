using HotChocolate;

// ReSharper disable ClassNeverInstantiated.Global

namespace Organization.Api.GraphQL.BankAccount;

[GraphQLName("AddOrganizationBankAccountInput")]
[GraphQLDescription("Input values for add organization bank account operations.")]
public class AddOrganizationBankAccountInput
{
    [GraphQLDescription("Optional client identifier echoed by the mutation payload.")]
    [GraphQLName("clientMutationId")]
    public string? ClientMutationId { get; set; }


    [GraphQLDescription("Stable identifier for this record.")]
    [GraphQLName("id")]
    public string? Id { get; set; }


    [GraphQLDescription("Identifier of the organization to which the request applies.")]
    [GraphQLName("organizationId")]
    public string? OrganizationId { get; set; }


    [GraphQLDescription("Organization custom domain used to scope the request.")]
    [GraphQLName("organizationCustomDomain")]
    public string? OrganizationCustomDomain { get; set; }


    [GraphQLDescription("Display name to assign to the record.")]
    [GraphQLName("name")]
    public string Name { get; set; } = string.Empty;


    [GraphQLDescription("Bank name value to set on the add organization bank account request.")]
    [GraphQLName("bankName")]
    public string BankName { get; set; } = string.Empty;


    [GraphQLDescription("Account holder name value to set on the add organization bank account request.")]
    [GraphQLName("accountHolderName")]
    public string AccountHolderName { get; set; } = string.Empty;


    [GraphQLDescription("Account number value to set on the add organization bank account request.")]
    [GraphQLName("accountNumber")]
    public string AccountNumber { get; set; } = string.Empty;


    [GraphQLDescription("Country for the address.")]
    [GraphQLName("country")]
    public string Country { get; set; } = string.Empty;


    [GraphQLDescription("Country code for the address.")]
    [GraphQLName("countryCode")]
    public string? CountryCode { get; set; }
}
