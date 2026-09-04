using Flurl.Http;
using Microsoft.Extensions.Configuration;

namespace cartint_api.Services.Intermediary.Keycloack;

public class KeycloakTokenProvider : IKeycloakTokenProvider
{
    private readonly IConfiguration _configuration;
    private readonly object _tokenLock = new();
    private string? _cachedToken;
    private DateTimeOffset _tokenExpiresAt = DateTimeOffset.MinValue;

    public string BaseUrl => _configuration["Keycloak-BaseUrl"]
        ?? throw new ArgumentNullException("Keycloak-BaseUrl");

    public string Realm => _configuration["Keycloak-Realm"]
        ?? throw new ArgumentNullException("Keycloak-Realm");

    public KeycloakTokenProvider(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task<string> GetTokenAsync()
    {
        lock (_tokenLock)
        {
            if (_cachedToken != null && DateTimeOffset.UtcNow < _tokenExpiresAt.AddSeconds(-30))
            {
                return _cachedToken;
            }

            var baseUrl = BaseUrl;
            var realm = Realm;
            var clientId = _configuration["Keycloak-ClientId"]
                ?? throw new ArgumentNullException("Keycloak-ClientId");
            var clientSecret = _configuration["Keycloak-ClientSecret"]
                ?? throw new ArgumentNullException("Keycloak-ClientSecret");

            var tokenUrl = $"{baseUrl.TrimEnd('/')}/realms/{realm}/protocol/openid-connect/token";

            var tokenResponse = tokenUrl
                .PostUrlEncodedAsync(new Dictionary<string, string>
                {
                    ["grant_type"] = "client_credentials",
                    ["client_id"] = clientId,
                    ["client_secret"] = clientSecret
                })
                .ReceiveJson<dynamic>()
                .GetAwaiter()
                .GetResult();

            _cachedToken = (string)tokenResponse.access_token;

            int expiresInSeconds = 60;
            try
            {
                expiresInSeconds = (int)tokenResponse.expires_in;
            }
            catch
            {
            }

            _tokenExpiresAt = DateTimeOffset.UtcNow.AddSeconds(expiresInSeconds);
            return _cachedToken;
        }
    }
}
