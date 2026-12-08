namespace Enterprise.Shared.GraphQL.Types;

[GraphQLDescription("A GraphQL entity with a stable identifier.")]
[GraphQLName("Node")]
public class Node(string? id = null)
{
    [GraphQLDescription("The stable identifier of this entity.")]
    [GraphQLName("id")]
    [ID]
    public string Id { get; set; } = string.IsNullOrWhiteSpace(id) ? string.Empty : id;
}
