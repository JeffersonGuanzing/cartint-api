using Keycloak.Net.Models.Users;

namespace cartint_api.Models.Interfaces.Auxillary.Services;
public interface IKeyCloakFactoryService : IDisposable, IAsyncDisposable
{
    // User operations
    Task<string> CreateUserAsync(string username, string firstName, string lastName, string email,
        bool enabled = true, IEnumerable<string> requiredActions = null,
        IEnumerable<Credentials> credentials = null);
    Task<bool> DeleteUserAsync(string userId);
    Task<bool> UpdateUserAsync(string userId, string firstName, string lastName, string email, bool? enabled = null);
    Task<bool> UpdateUsernameAsync(string userId, string newUsername);
    Task<bool> ResetPasswordAsync(string userId, string newPassword, bool temporary = true);

    // Role operations
    Task<string> CreateRoleAsync(string roleName, string description = null);
    Task<bool> UpdateRoleAsync(string roleId, string newRoleName, string description = null);
    Task<bool> DeleteRoleAsync(string roleId);

    // User-role operations
    Task<bool> AddUserRolesAsync(string userId, IEnumerable<string> roleIds);
    Task<bool> RemoveUserRolesAsync(string userId, IEnumerable<string> roleIds);

    // Helper methods
    string GenerateUsername(string prefix, string firstName, string lastName, Guid guid);
}

