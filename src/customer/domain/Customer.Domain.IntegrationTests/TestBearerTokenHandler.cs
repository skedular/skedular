using System.Net.Http.Headers;

namespace Customer.Domain.IntegrationTests;

public class TestBearerTokenHandler : DelegatingHandler
{
    private static readonly AsyncLocal<string?> CurrentToken = new();

    public static void SetToken(string token, string scheme = "Bearer") =>
        CurrentToken.Value = $"{scheme} {token}";

    public static void ClearToken() => CurrentToken.Value = null;

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (CurrentToken.Value is not null)
        {
            var authorization = CurrentToken.Value.Split(' ', 2);
            request.Headers.Authorization = new AuthenticationHeaderValue(authorization[0], authorization[1]);
        }

        return base.SendAsync(request, cancellationToken);
    }
}
