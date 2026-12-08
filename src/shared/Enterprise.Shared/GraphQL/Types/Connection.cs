namespace Enterprise.Shared.GraphQL.Types;

[GraphQLDescription("A paginated result containing edges, page cursors, and the total matching item count.")]
public class Connection<T> where T : class
{
    [GraphQLName("pageInfo")]
    [GraphQLDescription("Cursor information indicating whether more results are available.")]
    public PageInfo PageInfo { get; set; } = new();

    [GraphQLName("edges")]
    [GraphQLDescription("The items in this page, each paired with its cursor.")]
    public IEnumerable<T> Edges { get; set; } = [];

    [GraphQLName("totalCount")]
    [GraphQLDescription("The total number of matching items across all pages.")]
    public int TotalCount { get; set; }

    public static Connection<T> Empty => new()
    {
        Edges = [],
        TotalCount = 0,
        PageInfo = new PageInfo
        {
            HasNextPage = false,
            HasPreviousPage = false,
            StartCursor = null,
            EndCursor = null,
        },
    };
}
