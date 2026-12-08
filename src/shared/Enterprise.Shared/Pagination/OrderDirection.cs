namespace Enterprise.Shared.Pagination;

[GraphQLDescription("The direction in which results are sorted.")]
public enum OrderDirection
{
    [GraphQLDescription("Sort from the lowest or earliest value to the highest or latest value.")]
    Ascending,

    [GraphQLDescription("Sort from the highest or latest value to the lowest or earliest value.")]
    Descending,
}
