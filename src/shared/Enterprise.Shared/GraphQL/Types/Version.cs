namespace Enterprise.Shared.GraphQL.Types;

[GraphQLDescription("The deployed service version, split into numeric components.")]
[GraphQLName("Version")]
[Shareable]
public class Version
{
    [GraphQLName("major")]
    [GraphQLDescription("The major version component.")]
    public int Major { get; set; }

    [GraphQLName("minor")]
    [GraphQLDescription("The minor version component.")]
    public int Minor { get; set; }

    [GraphQLName("build")]
    [GraphQLDescription("The build version component.")]
    public int Build { get; set; }

    [GraphQLName("revision")]
    [GraphQLDescription("The revision version component.")]
    public int Revision { get; set; }
}
