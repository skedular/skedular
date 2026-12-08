using Enterprise.Shared.GraphQL.Types;
using HotChocolate;

namespace Organization.Api.GraphQL.Sso;

[GraphQLName("OrganizationSsoSettingsDetails")]
[GraphQLDescription("Detailed information about organization sso settings.")]
public class OrganizationSsoSettingsDetails : Node
{
    [GraphQLDescription("Whether the organization sso settings is active.")]
    [GraphQLName("isActive")]
    public bool IsActive { get; set; }


    [GraphQLDescription("Entity id for the organization sso settings.")]
    [GraphQLName("entityId")]
    public string EntityId { get; set; } = string.Empty;


    [GraphQLDescription("Login url for the organization sso settings.")]
    [GraphQLName("loginUrl")]
    public string LoginUrl { get; set; } = string.Empty;


    [GraphQLDescription("App federation metadata url for the organization sso settings.")]
    [GraphQLName("appFederationMetadataUrl")]
    public string AppFederationMetadataUrl { get; set; } = string.Empty;
}
