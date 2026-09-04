using System.Text.Json;
using System.Text.Json.Serialization;
using Flurl;
using Flurl.Http;
using cartint_api.Services.Intermediary.KeyCloak;
using cartint_api.Services.Intermediary.Keycloack;

namespace cartint_api.Services.Intermediary.KeyCloak;

public class KeycloakUser
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("username")]
    public string Username { get; set; } = string.Empty;

    [JsonPropertyName("email")]
    public string? Email { get; set; }

    [JsonPropertyName("firstName")]
    public string? FirstName { get; set; }

    [JsonPropertyName("lastName")]
    public string? LastName { get; set; }

    [JsonPropertyName("enabled")]
    public bool Enabled { get; set; }

    [JsonPropertyName("emailVerified")]
    public bool EmailVerified { get; set; }
}

public class KeycloakCredentialInput
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = "password";

    [JsonPropertyName("value")]
    public string Value { get; set; } = string.Empty;

    [JsonPropertyName("temporary")]
    public bool Temporary { get; set; } = true;
}

public class KeycloakUserInput
{
    [JsonPropertyName("username")]
    public string Username { get; set; } = string.Empty;

    [JsonPropertyName("firstName")]
    public string? FirstName { get; set; }

    [JsonPropertyName("lastName")]
    public string? LastName { get; set; }

    [JsonPropertyName("email")]
    public string? Email { get; set; }

    [JsonPropertyName("enabled")]
    public bool Enabled { get; set; } = true;

    [JsonPropertyName("requiredActions")]
    public List<string>? RequiredActions { get; set; }

    [JsonPropertyName("credentials")]
    public List<KeycloakCredentialInput>? Credentials { get; set; }
}

public interface IKeycloakAdminService
{
    Task<KeycloakUser?> GetUserByEmailAsync(string email);

    Task<string> CreateUserAsync(
        string username,
        string firstName,
        string lastName,
        string email,
        bool enabled = true,
        IEnumerable<string>? requiredActions = null,
        string? temporaryPassword = null);
}

/// <summary>
/// Talks to Keycloak's Admin REST API directly via HttpClient (through Flurl),
/// instead of going through Keycloak.Net's KeycloakClient. This sidesteps
/// Keycloak.Net auto-prefixing "/auth" onto the base URL, which 404s against
/// Keycloak servers (17+) that dropped that path segment.
/// </summary>
public class KeycloakAdminService : IKeycloakAdminService
{
    private readonly IKeycloakTokenProvider _tokenProvider;

    public KeycloakAdminService(IKeycloakTokenProvider tokenProvider)
    {
        _tokenProvider = tokenProvider;
    }

    public async Task<KeycloakUser?> GetUserByEmailAsync(string email)
    {
        var token = await _tokenProvider.GetTokenAsync();

        var url = $"{_tokenProvider.BaseUrl.TrimEnd('/')}/admin/realms/{_tokenProvider.Realm}/users";

        var users = await url
            .SetQueryParam("email", email)
            .WithOAuthBearerToken(token)
            .GetJsonAsync<List<KeycloakUser>>();

        return users.FirstOrDefault();
    }

    public async Task<string> CreateUserAsync(
        string username,
        string firstName,
        string lastName,
        string email,
        bool enabled = true,
        IEnumerable<string>? requiredActions = null,
        string? temporaryPassword = null)
    {
        var token = await _tokenProvider.GetTokenAsync();
        var url = $"{_tokenProvider.BaseUrl.TrimEnd('/')}/admin/realms/{_tokenProvider.Realm}/users";

        var payload = new KeycloakUserInput
        {
            Username = username,
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            Enabled = enabled
        };

        var requiredActionsList = requiredActions?.ToList();
        if (requiredActionsList != null && requiredActionsList.Count > 0)
        {
            payload.RequiredActions = requiredActionsList;
        }

        if (temporaryPassword != null)
        {
            payload.Credentials = new List<KeycloakCredentialInput>
            {
                new()
                {
                    Type = "password",
                    Value = temporaryPassword,
                    Temporary = true
                }
            };
        }

        var options = new JsonSerializerOptions
        {
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
            PropertyNamingPolicy = null
        };

        var json = JsonSerializer.Serialize(payload, options);

        var response = await url
            .WithOAuthBearerToken(token)
            .WithHeader("Content-Type", "application/json")
            .AllowHttpStatus("2xx")
            .PostStringAsync(json);

        var locationHeader = response.Headers.FirstOrDefault(h => h.Key.Equals("Location", StringComparison.OrdinalIgnoreCase)).Value?.FirstOrDefault();

        if (string.IsNullOrWhiteSpace(locationHeader))
        {
            throw new InvalidOperationException(
                "Keycloak user creation succeeded but no Location header was returned to extract the user ID.");
        }

        return locationHeader.TrimEnd('/').Split('/').Last();
    }
}