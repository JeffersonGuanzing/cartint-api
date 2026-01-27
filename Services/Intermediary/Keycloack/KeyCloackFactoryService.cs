using cartint_api.Models.Classes.Responses.Core;
using cartint_api.Models.Interfaces.Auxillary.Services;
using Flurl.Http;
using Keycloak.Net;
using Keycloak.Net.Models.Roles;
using Keycloak.Net.Models.Users;
using Microsoft.Net.Http.Headers;
using System.Collections.ObjectModel;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Text.RegularExpressions;

namespace cartint_api.Services.Intermediary.KeyCloak;

public class KeyCloakFactoryService : IKeyCloakFactoryService
{
    private readonly KeycloakClient _keycloakClient;
    private readonly ILogger<KeyCloakFactoryService> _logger;
    private readonly string _realm;
    private readonly string _clientId;
    private readonly string _defaultPassword;
    private bool _disposed;

    // Constants for KeyCloak required actions
    public static class RequiredActions
    {
        public const string VerifyEmail = "VERIFY_EMAIL";
        public const string UpdatePassword = "UPDATE_PASSWORD";
        public const string ConfigureTotp = "CONFIGURE_TOTP";
        public const string UpdateProfile = "UPDATE_PROFILE";
        public const string UpdateUserLocale = "update_user_locale";
        public const string TermsAndConditions = "terms_and_conditions";
    }

    // Constants for KeyCloak credential types
    public static class CredentialTypes
    {
        public const string Password = "password";
        public const string OtpTotp = "otp-totp";
        public const string X509Certificate = "x509";
    }

    // Initializes a new instance of the KeyCloakFactoryService
    public KeyCloakFactoryService(
        IConfiguration configuration,
        ILogger<KeyCloakFactoryService> logger,
        KeycloakClient keycloakClient) // Inject the client from DI
    {
        _logger = logger;
        _keycloakClient = keycloakClient; // Use the pre-configured client
        _realm = configuration["KeyCloak-Realm"] ?? throw new ArgumentNullException("KeyCloak-Realm");
        _clientId = configuration["KeyCloak-ClientId"] ?? throw new ArgumentNullException("KeyCloak-ClientId");
        _defaultPassword = configuration["KeyCloak-UserDefaultPassword"] ??
                           throw new ArgumentNullException("KeyCloak-UserDefaultPassword");

        _logger.LogInformation("KeyCloakFactoryService initialized with realm: {Realm}, clientId: {ClientId}, defaultPassword: {DefaultPassword}",
            _realm, _clientId, _defaultPassword);
    }

    // Creates a new user in KeyCloak and returns the user ID
    public async Task<string> CreateUserAsync(string username, string firstName, string lastName, string email,
        bool enabled = true, IEnumerable<string>? requiredActions = null, IEnumerable<Credentials>? credentials = null)
    {
        try
        {
            _logger.LogInformation("Creating KeyCloak user with username: {Username}", username);

            var user = new User
            {
                UserName = username,
                Enabled = enabled,
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                RequiredActions = requiredActions != null
                    ? new ReadOnlyCollection<string>(requiredActions.ToList())
                    : new ReadOnlyCollection<string>(new List<string>
                    {
                        RequiredActions.UpdatePassword
                    }),
                Credentials = credentials ?? new ReadOnlyCollection<Credentials>(new List<Credentials>
                {
                    new()
                    {
                        Type = CredentialTypes.Password,
                        Value = _defaultPassword,
                        Temporary = true
                    }
                })
            };

            var userId = await _keycloakClient.CreateAndRetrieveUserIdAsync(_realm, user);
            return userId ?? throw new KeyCloakOperationException("Failed to create KeyCloak user", "CreateUser");
        }
        catch (FlurlHttpException fhe)
        {
            HandleFlurlException(fhe, "CreateUser");
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating KeyCloak user: {Username}", username);
            throw new KeyCloakOperationException("An error occurred while creating the KeyCloak user", "CreateUser", ex);
        }
    }

    // Deletes a user from KeyCloak and returns true if successful
    public async Task<bool> DeleteUserAsync(string userId)
    {
        try
        {
            _logger.LogInformation("Deleting KeyCloak user with ID: {UserId}", userId);
            return await _keycloakClient.DeleteUserAsync(_realm, userId);
        }
        catch (FlurlHttpException fhe)
        {
            HandleFlurlException(fhe, "DeleteUser");
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting KeyCloak user: {UserId}", userId);
            throw new KeyCloakOperationException("An error occurred while deleting the KeyCloak user", "DeleteUser",
                ex);
        }
    }

    // Updates user information in KeyCloak and returns true if successful
    public async Task<bool> UpdateUserAsync(string userId, string firstName, string lastName, string email,
        bool? enabled = null)
    {
        try
        {
            _logger.LogInformation("Updating KeyCloak user with ID: {UserId}", userId);

            // Get current user info
            var user = await _keycloakClient.GetUserAsync(_realm, userId);
            if (user == null) throw new KeyCloakOperationException($"User not found with ID: {userId}", "UpdateUser");

            // Update user properties
            user.FirstName = firstName;
            user.LastName = lastName;
            user.Email = email;
            if (enabled.HasValue) user.Enabled = enabled.Value;

            return await _keycloakClient.UpdateUserAsync(_realm, userId, user);
        }
        catch (FlurlHttpException fhe)
        {
            HandleFlurlException(fhe, "UpdateUser");
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating KeyCloak user: {UserId}", userId);
            throw new KeyCloakOperationException("An error occurred while updating the KeyCloak user", "UpdateUser",
                ex);
        }
    }

    // Updates a user's username in KeyCloak and returns true if successful
    public async Task<bool> UpdateUsernameAsync(string userId, string newUsername)
    {
        try
        {
            _logger.LogInformation("Updating username for user ID: {UserId} to {NewUsername}", userId, newUsername);

            // Get current user info
            var user = await _keycloakClient.GetUserAsync(_realm, userId);
            if (user == null)
                throw new KeyCloakOperationException($"User not found with ID: {userId}", "UpdateUsername");

            // Update username
            user.UserName = newUsername;

            return await _keycloakClient.UpdateUserAsync(_realm, userId, user);
        }
        catch (FlurlHttpException fhe)
        {
            HandleFlurlException(fhe, "UpdateUsername");
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating username for user: {UserId}", userId);
            throw new KeyCloakOperationException("An error occurred while updating the username", "UpdateUsername", ex);
        }
    }

    // Resets a user's password in KeyCloak and returns true if successful
    public async Task<bool> ResetPasswordAsync(string userId, string newPassword, bool temporary = true)
    {
        try
        {
            _logger.LogInformation("Resetting password for user ID: {UserId}", userId);

            var credential = new Credentials
            {
                Type = CredentialTypes.Password,
                Value = newPassword,
                Temporary = temporary
            };

            return await _keycloakClient.ResetUserPasswordAsync(_realm, userId, credential);
        }
        catch (FlurlHttpException fhe)
        {
            HandleFlurlException(fhe, "ResetPassword");
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error resetting password for user: {UserId}", userId);
            throw new KeyCloakOperationException("An error occurred while resetting the user password", "ResetPassword",
                ex);
        }
    }

    // Creates a new role in KeyCloak and returns the role ID
    public async Task<string> CreateRoleAsync(string roleName, string description = null)
    {
        try
        {
            _logger.LogInformation("Creating KeyCloak role with name: {RoleName}", roleName);

            var role = new Role
            {
                Name = roleName,
                Description = description
            };

            await _keycloakClient.CreateRoleAsync(_realm, _clientId, role);

            // Get the created role to retrieve its ID
            var createdRole = await _keycloakClient.GetRoleByNameAsync(_realm, _clientId, roleName);
            return createdRole?.Id ??
                   throw new KeyCloakOperationException("Failed to retrieve created role ID", "CreateRole");
        }
        catch (FlurlHttpException fhe)
        {
            HandleFlurlException(fhe, "CreateRole");
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating KeyCloak role: {RoleName}", roleName);
            throw new KeyCloakOperationException("An error occurred while creating the KeyCloak role", "CreateRole",
                ex);
        }
    }

    // Updates a role in KeyCloak and returns true if successful
    public async Task<bool> UpdateRoleAsync(string roleId, string newRoleName, string description = null)
    {
        try
        {
            _logger.LogInformation("Updating KeyCloak role with ID: {RoleId}", roleId);

            // Get current role info by id
            var role = await _keycloakClient.GetRoleByIdAsync(_realm, roleId);
            if (role == null) throw new KeyCloakOperationException($"Role not found with ID: {roleId}", "UpdateRole");

            // Update role properties
            role.Name = newRoleName;
            role.Description = description ?? role.Description;

            await _keycloakClient.UpdateRoleByIdAsync(_realm, roleId, role);
            return true;
        }
        catch (FlurlHttpException fhe)
        {
            HandleFlurlException(fhe, "UpdateRole");
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating KeyCloak role: {RoleId}", roleId);
            throw new KeyCloakOperationException("An error occurred while updating the KeyCloak role", "UpdateRole",
                ex);
        }
    }

    // Deletes a role from KeyCloak and returns true if successful
    public async Task<bool> DeleteRoleAsync(string roleId)
    {
        try
        {
            _logger.LogInformation("Deleting KeyCloak role with ID: {RoleId}", roleId);

            // First get the role to have its name
            var role = await _keycloakClient.GetRoleByIdAsync(_realm, roleId);
            if (role == null) throw new KeyCloakOperationException($"Role not found with ID: {roleId}", "DeleteRole");

            await _keycloakClient.DeleteRoleByIdAsync(_realm, roleId);
            return true;
        }
        catch (FlurlHttpException fhe)
        {
            HandleFlurlException(fhe, "DeleteRole");
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting KeyCloak role: {RoleId}", roleId);
            throw new KeyCloakOperationException("An error occurred while deleting the KeyCloak role", "DeleteRole",
                ex);
        }
    }

    // Adds roles to a user in KeyCloak and returns true if successful
    public async Task<bool> AddUserRolesAsync(string userId, IEnumerable<string> roleIds)
    {
        try
        {
            _logger.LogInformation("Adding roles to user ID: {UserId}", userId);

            var roles = new List<Role>();
            foreach (var roleId in roleIds)
            {
                var role = await _keycloakClient.GetRoleByIdAsync(_realm, roleId);
                if (role == null)
                {
                    _logger.LogWarning("Role not found with ID: {RoleId}", roleId);
                    continue;
                }

                roles.Add(role);
            }

            if (roles.Count == 0)
            {
                _logger.LogWarning("No valid roles found to add to user");
                return false;
            }

            return await _keycloakClient.AddRealmRoleMappingsToUserAsync(_realm, userId, roles);
        }
        catch (FlurlHttpException fhe)
        {
            HandleFlurlException(fhe, "AddUserRoles");
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding roles to user: {UserId}", userId);
            throw new KeyCloakOperationException("An error occurred while adding roles to the user", "AddUserRoles",
                ex);
        }
    }

    // Removes roles from a user in KeyCloak
    public async Task<bool> RemoveUserRolesAsync(string userId, IEnumerable<string> roleIds)
    {
        try
        {
            _logger.LogInformation("Removing roles from user ID: {UserId}", userId);

            var roles = new List<Role>();
            foreach (var roleId in roleIds)
            {
                var role = await _keycloakClient.GetRoleByIdAsync(_realm, roleId);
                if (role == null)
                {
                    _logger.LogWarning("Role not found with ID: {RoleId}", roleId);
                    continue;
                }

                roles.Add(role);
            }

            if (roles.Count == 0)
            {
                _logger.LogWarning("No valid roles found to remove from user");
                return false;
            }

            return await _keycloakClient.DeleteRealmRoleMappingsFromUserAsync(_realm, userId, roles);
        }
        catch (FlurlHttpException fhe)
        {
            HandleFlurlException(fhe, "RemoveUserRoles");
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing roles from user: {UserId}", userId);
            throw new KeyCloakOperationException("An error occurred while removing roles from the user",
                "RemoveUserRoles", ex);
        }
    }

    // Generates a username in kebab-case format from prefix, first name, and last name
    public string GenerateUsername(string prefix, string firstName, string lastName, Guid guid)
    {
        prefix = SanitizeForKebabCase(prefix ?? string.Empty);
        firstName = SanitizeForKebabCase(firstName ?? string.Empty);
        lastName = SanitizeForKebabCase(lastName ?? string.Empty);

        prefix = "taxa";

        var guidSubstring = guid.ToString("N").Substring(0, 6);

        var usernameSubstring = string.Empty;
        if (!string.IsNullOrWhiteSpace(firstName) && !string.IsNullOrWhiteSpace(lastName))
        {
            usernameSubstring = $"{firstName.Substring(0, Math.Min(4, firstName.Length))}" +
                               $"{lastName.Substring(0, Math.Min(4, lastName.Length))}";
        }
        else if (!string.IsNullOrWhiteSpace(firstName))
        {
            usernameSubstring = firstName.Substring(0, Math.Min(4, firstName.Length));
        }
        else if (!string.IsNullOrWhiteSpace(lastName))
        {
            usernameSubstring = lastName.Substring(0, Math.Min(4, lastName.Length));
        }

        var parts = new List<string> { prefix, guidSubstring };
        if (!string.IsNullOrWhiteSpace(usernameSubstring))
        {
            parts.Add(usernameSubstring);
        }

        return string.Join("-", parts);
    }

    // Sanitizes a string for kebab-case format
    private string SanitizeForKebabCase(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return string.Empty;

        // Convert to lowercase
        input = input.ToLowerInvariant();

        // Replace special characters, spaces, and diacritics
        input = Regex.Replace(input, @"[^a-z0-9]", "-");

        // Replace multiple consecutive hyphens with a single hyphen
        input = Regex.Replace(input, @"-+", "-");

        // Remove leading and trailing hyphens
        input = input.Trim('-');

        return input;
    }

    // Handles common FlurlHttpExceptions with appropriate context
    private void HandleFlurlException(FlurlHttpException exception, string operation)
    {
        var statusCode = exception.Call?.HttpStatus;
        _logger.LogError(exception, "KeyCloak API error during {Operation}: {StatusCode}", operation, statusCode);

        switch (statusCode)
        {
            case HttpStatusCode.Conflict:
                throw new KeyCloakOperationException(
                    $"A conflict occurred in KeyCloak during {operation}. The resource might already exist.",
                    operation,
                    exception,
                    statusCode);
            case HttpStatusCode.NotFound:
                throw new KeyCloakOperationException(
                    $"Resource not found in KeyCloak during {operation}.",
                    operation,
                    exception,
                    statusCode);
            case HttpStatusCode.Unauthorized:
            case HttpStatusCode.Forbidden:
                throw new KeyCloakOperationException(
                    $"Authentication or authorization failed in KeyCloak during {operation}.",
                    operation,
                    exception,
                    statusCode);
            default:
                throw new KeyCloakOperationException(
                    $"An error occurred in KeyCloak during {operation}.",
                    operation,
                    exception,
                    statusCode ?? HttpStatusCode.InternalServerError);
        }
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                // Since KeycloakClient may not implement IDisposable directly,
                // only clean up resources we explicitly know about
                // No explicit disposal of _keycloakClient needed here

                // If in the future KeycloakClient implements IDisposable,
                // we can add the disposal code back
            }

            _disposed = true;
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    public async ValueTask DisposeAsync()
    {
        // Perform async cleanup
        if (_keycloakClient is IAsyncDisposable asyncDisposable)
            await asyncDisposable.DisposeAsync().ConfigureAwait(false);

        // Dispose of unmanaged resources
        Dispose(false);
        GC.SuppressFinalize(this);
    }
}
