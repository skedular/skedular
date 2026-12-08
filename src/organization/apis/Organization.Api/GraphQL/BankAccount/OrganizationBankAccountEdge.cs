using HotChocolate;
using HotChocolate.Types.Pagination;

namespace Organization.Api.GraphQL.BankAccount;

[GraphQLName("OrganizationBankAccountEdge")]
[GraphQLDescription("Paginated organization bank account item with its cursor.")]
public class OrganizationBankAccountEdge(OrganizationBankAccountDetails node, string cursor) : Edge<OrganizationBankAccountDetails>(node, cursor);
