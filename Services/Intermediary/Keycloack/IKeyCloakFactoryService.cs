using cartint_api.Services.Intermediary.KeyCloak;
using Microsoft.Extensions.Logging;

namespace cartint_api.Services.Intermediary.Keycloack;

public interface IKeyCloakFactoryService
{
    Task<KeycloakUser?> GetUser(string email);

    Task<string> CreateUserAsync(
        string username,
        string firstName,
        string lastName,
        string email,
        bool enabled = true,
        IEnumerable<string>? requiredActions = null,
        object? credentials = null,
        string? temporaryPassword = null);
}
