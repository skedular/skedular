namespace Customer.Shared.Models;

public class ApiKeyCredential
{
    public string IdentityId { get; set; } = string.Empty;
    public string PublicKeyId { get; set; } = string.Empty;
    public string EncryptedSecret { get; set; } = string.Empty;
    public string Verifier { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? ExpiresAt { get; set; }
    public DateTimeOffset? RevokedAt { get; set; }
    public Identity Identity { get; set; } = new();
}
