namespace Enterprise.Shared.GraphQL.Types;

[GraphQLDescription("Cursor metadata for navigating a paginated result set.")]
[GraphQLName("PageInfo")]
[Shareable]
public class PageInfo
{
    [GraphQLName("hasNextPage")]
    [GraphQLDescription("Whether another page exists after the current page.")]
    public bool HasNextPage { get; set; }

    [GraphQLName("hasPreviousPage")]
    [GraphQLDescription("Whether a page exists before the current page.")]
    public bool HasPreviousPage { get; set; }

    [GraphQLName("startCursor")]
    [GraphQLDescription("Cursor of the first item in the current page, when present.")]
    public string? StartCursor { get; set; }

    [GraphQLName("endCursor")]
    [GraphQLDescription("Cursor of the last item in the current page, when present.")]
    public string? EndCursor { get; set; }
}
