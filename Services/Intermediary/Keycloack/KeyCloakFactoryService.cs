using cartint_api.Services.Intermediary.KeyCloak;
using Microsoft.Extensions.Logging;

namespace cartint_api.Services.Intermediary.Keycloack;

public class KeyCloakFactoryService : IKeyCloakFactoryService
{
    private readonly IKeycloakAdminService _keycloakAdminService;
    private readonly ILogger<KeyCloakFactoryService> _logger;

    public KeyCloakFactoryService(
        IKeycloakAdminService keycloakAdminService,
        ILogger<KeyCloakFactoryService> logger)
    {
        _keycloakAdminService = keycloakAdminService;
        _logger = logger;
    }

    public async Task<KeycloakUser?> GetUser(string email)
    {
        return await _keycloakAdminService.GetUserByEmailAsync(email);
    }

    public async Task<string> CreateUserAsync(
        string username,
        string firstName,
        string lastName,
        string email,
        bool enabled = true,
        IEnumerable<string>? requiredActions = null,
        object? credentials = null,
        string? temporaryPassword = null)
    {
        try
        {
            _logger.LogInformation("Creating KeyCloak user with username: {Username}", username);

            var userId = await _keycloakAdminService.CreateUserAsync(
                username,
                firstName,
                lastName,
                email,
                enabled,
                requiredActions,
                temporaryPassword);

            return userId;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating KeyCloak user: {Username}", username);
            throw;
        }
    }
}
