using Enterprise.Shared.Pagination;
using HotChocolate;
using Organization.Shared.Models;

namespace Organization.Api.GraphQL.BankAccount;

[GraphQLName("OrganizationBankAccountOrderInput")]
[GraphQLDescription("Input values for organization bank account order operations.")]
public class OrganizationBankAccountOrderInput
{
    [GraphQLDescription("Direction in which to sort the results.")]
    [GraphQLName("direction")]
    public OrderDirection Direction { get; set; }


    [GraphQLDescription("Field by which to sort the results.")]
    [GraphQLName("field")]
    public OrganizationBankAccountOrderField Field { get; set; }
}
