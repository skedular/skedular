namespace Organization.Shared.Models;

public class ApiKeyCredential
{
    public string PublicKeyId { get; set; } = string.Empty;
    public string Verifier { get; set; } = string.Empty;
    public DateTimeOffset? ExpiresAt { get; set; }
    public Identity Identity { get; set; } = new();
}
