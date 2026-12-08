using Enterprise.Shared;
using Enterprise.Shared.GraphQL.Types;
using Enterprise.Shared.Pagination;
using HotChocolate;
using HotChocolate.Types;
using HotChocolate.Types.Composite;
using HotChocolate.Types.Relay;
using Organization.Api.Mappers;
using Organization.Api.Services;
using Organization.Shared.Models;

namespace Organization.Api.GraphQL.BankAccount;

[QueryType]
[GraphQLDescription("Organization GraphQL query operations.")]
public class RootQuery(IGraphQlMapper graphQlMapper)
{
    [UseResolverScope]
    [GraphQLDescription("Returns organization bank account using the supplied identifiers and current caller access.")]
    public async Task<OrganizationBankAccountDetails?> OrganizationBankAccountAsync(
        [GraphQLDescription("Unique identifier of the record requested by this operation.")]
        string id,
        [Service]
        IOrganizationBankAccountService organizationBankAccountService,
        CancellationToken cancellationToken) =>
        graphQlMapper.MapTo(await organizationBankAccountService.GetByIdAsync(id, cancellationToken));

    [UseResolverScope]
    [Lookup]
    [Internal]
    [GraphQLDescription("Returns organization bank account by id using the supplied identifiers and current caller access.")]
    public async Task<OrganizationBankAccountDetails?> OrganizationBankAccountByIdAsync(
        [GraphQLDescription("Unique identifier of the record requested by this operation.")] [ID]
        string id,
        [Service]
        IOrganizationBankAccountService organizationBankAccountService,
        CancellationToken cancellationToken) =>
        await OrganizationBankAccountAsync(id, organizationBankAccountService, cancellationToken);

    [UseResolverScope]
    [GraphQLDescription("Returns organization bank accounts using the supplied identifiers and current caller access.")]
    public async Task<Connection<OrganizationBankAccountEdge>> OrganizationBankAccountsAsync(
        [GraphQLDescription("Pagination cursor after which to return results.")]
        string? after,
        [GraphQLDescription("Maximum number of results to return after the cursor.")]
        int? first,
        [GraphQLDescription("Pagination cursor before which to return results.")]
        string? before,
        [GraphQLDescription("Maximum number of results to return before the cursor.")]
        int? last,
        [GraphQLDescription("Filters to apply to the results.")]
        OrganizationBankAccountWhereInput where,
        [GraphQLDescription("Ordering rules for the results.")]
        IEnumerable<OrganizationBankAccountOrderInput>? orderBy,
        [Service]
        IOrganizationBankAccountService organizationBankAccountService,
        CancellationToken cancellationToken)
    {
        var (paginatedInfo, edges, totalCount) = await organizationBankAccountService.GetPaginatedAccountsAsync(
            new PaginationInputParam(after, first, before, last),
            new OrganizationBankAccountSearchCriteria(null, where.OrganizationCustomDomain, where.NameContains),
            orderBy.ToSafeCollection().Select(item => new OrganizationBankAccountOrder(item.Direction, item.Field)),
            false,
            cancellationToken);

        return new Connection<OrganizationBankAccountEdge>
        {
            PageInfo = new PageInfo
            {
                HasNextPage = paginatedInfo.HasNextPage,
                HasPreviousPage = paginatedInfo.HasPreviousPage,
                StartCursor = paginatedInfo.StartCursor,
                EndCursor = paginatedInfo.EndCursor,
            },
            Edges = edges.Select(graphQlMapper.MapTo),
            TotalCount = totalCount,
        };
    }
}
