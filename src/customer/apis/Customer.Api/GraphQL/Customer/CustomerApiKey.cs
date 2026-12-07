using Customer.Shared.Services;

namespace Customer.Api.GraphQL.Customer;

public sealed class CustomerApiKey
{
    public string Id { get; init; } = string.Empty;
    public string Label { get; init; } = string.Empty;
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset? ExpiresAt { get; init; }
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

public sealed class CreateMyApiKeyInput
{
    public string Label { get; set; } = string.Empty;
    public DateTimeOffset? ExpiresAt { get; set; }
    public string? ClientMutationId { get; set; }
}

public sealed class CreateMyApiKeyPayload
{
    public CustomerApiKey Key { get; init; } = new();
    public string Secret { get; init; } = string.Empty;
    public string? ClientMutationId { get; init; }
}

public sealed class RevokeMyApiKeyInput
{
    public string Id { get; set; } = string.Empty;
    public string? ClientMutationId { get; set; }
}

public sealed class RevokeMyApiKeyPayload
{
    public CustomerApiKey Key { get; init; } = new();
    public string? ClientMutationId { get; init; }
}
