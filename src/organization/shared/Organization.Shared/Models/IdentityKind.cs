namespace Organization.Shared.Models;

public enum IdentityKind
{
    Provider,
    ApiKey,
}

public static class IdentityKindConstants
{
    public const string Provider = "PROVIDER";
    public const string ApiKey = "API_KEY";
}

public static class IdentityKindExtensions
{
    extension(string src)
    {
        public IdentityKind ToIdentityKind() => src switch
        {
            IdentityKindConstants.Provider => IdentityKind.Provider,
            IdentityKindConstants.ApiKey => IdentityKind.ApiKey,
            _ => throw new ArgumentOutOfRangeException(nameof(src), src, "Unknown identity kind."),
        };
    }

    extension(IdentityKind src)
    {
        public string ToIdentityKindValue() => src switch
        {
            IdentityKind.Provider => IdentityKindConstants.Provider,
            IdentityKind.ApiKey => IdentityKindConstants.ApiKey,
            _ => throw new ArgumentOutOfRangeException(nameof(src), src, "Unknown identity kind."),
        };
    }
}
