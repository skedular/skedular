using Api.Shared.Services.Models;
using Enterprise.Shared.Models;

namespace Customer.Shared.Models;

public class Identity : ModelBase, IIdentityDetails
{
    public Customer Customer { get; set; } = new();
    public string CustomerId { get; set; } = string.Empty;
    public IdentityKind Kind { get; set; } = IdentityKind.Provider;
    public ApiKeyCredential? ApiKeyCredential { get; set; }
    public string? Email { get; set; }
    public bool? EmailVerified { get; set; }
}
