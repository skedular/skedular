using Customer.Shared.Services;
using HotChocolate;

namespace Customer.Api.GraphQL.Customer;

[GraphQLDescription("Metadata for a customer-owned API key. The secret is only returned when the key is created.")]
public sealed class CustomerApiKey
{
    [GraphQLDescription("The identifier used to manage and revoke this key.")]
    public string Id { get; init; } = string.Empty;
    [GraphQLDescription("The customer-provided label for identifying this key.")]
    public string Label { get; init; } = string.Empty;
    [GraphQLDescription("When the key was created.")]
    public DateTimeOffset CreatedAt { get; init; }
    [GraphQLDescription("When the key expires, or null if it has no expiration.")]
    public DateTimeOffset? ExpiresAt { get; init; }
    [GraphQLDescription("When the key was revoked, or null if it has not been revoked.")]
    public DateTimeOffset? RevokedAt { get; init; }

    public static CustomerApiKey Map(CustomerApiKeyDetails value) => new()
    {
        Id = value.Id,
        Label = value.Label,
        CreatedAt = value.CreatedAt,
        ExpiresAt = value.ExpiresAt,
        RevokedAt = value.RevokedAt,
    };
}

[GraphQLDescription("The label and optional expiration for a new customer API key.")]
public sealed class CreateMyApiKeyInput
{
    [GraphQLDescription("A label used to identify the key.")]
    public string Label { get; set; } = string.Empty;
    [GraphQLDescription("An optional future expiration time. Omit it for a key without an expiration.")]
    public DateTimeOffset? ExpiresAt { get; set; }
    [GraphQLDescription("An optional client-provided identifier returned in the mutation payload.")]
    public string? ClientMutationId { get; set; }
}

[GraphQLDescription("The created API key and its one-time secret.")]
public sealed class CreateMyApiKeyPayload
{
    [GraphQLDescription("Metadata for the created key.")]
    public CustomerApiKey Key { get; init; } = new();
    [GraphQLDescription("The credential to send as Authorization: ApiKey <secret>. It is shown only once and must be stored securely.")]
    public string Secret { get; init; } = string.Empty;
    [GraphQLDescription("The client-provided mutation identifier, if supplied.")]
    public string? ClientMutationId { get; init; }
}

[GraphQLDescription("Identifies a customer API key to revoke.")]
public sealed class RevokeMyApiKeyInput
{
    [GraphQLDescription("The identifier of the key to revoke.")]
    public string Id { get; set; } = string.Empty;
    [GraphQLDescription("An optional client-provided identifier returned in the mutation payload.")]
    public string? ClientMutationId { get; set; }
}

[GraphQLDescription("The revoked API key metadata.")]
public sealed class RevokeMyApiKeyPayload
{
    [GraphQLDescription("Metadata for the revoked key.")]
    public CustomerApiKey Key { get; init; } = new();
    [GraphQLDescription("The client-provided mutation identifier, if supplied.")]
    public string? ClientMutationId { get; init; }
}
