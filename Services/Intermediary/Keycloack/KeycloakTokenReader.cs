using Microsoft.Net.Http.Headers;
using System.IdentityModel.Tokens.Jwt;

namespace cartint_api.Services.Intermediary.Keycloack;

public class KeycloakTokenReader(IHttpContextAccessor httpContextAccessor)
{
    private readonly IHttpContextAccessor _httpContextAccessor =
        httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));

    public JwtSecurityToken? DecodeToken()
    {
        var handler = new JwtSecurityTokenHandler();
        var session = _httpContextAccessor.HttpContext?.Request.Headers[HeaderNames.Authorization].ToString();
        if (string.IsNullOrEmpty(session)) return null;
        var token = handler.ReadJwtToken(session.Replace("Bearer ", string.Empty));
        return token;
    }

    public string? GetTokenString()
    {
        var session = _httpContextAccessor.HttpContext?.Request.Headers[HeaderNames.Authorization].ToString();
        return session?.Replace("Bearer ", string.Empty);
    }

    public string? GetUserId()
    {
        var token = DecodeToken();
        if (token == null) return null;
        var userIdClaim = token.Claims.FirstOrDefault(c => c.Type == "sub");
        return userIdClaim?.Value;
    }

    public IEnumerable<string> GetRoles()
    {
        var token = DecodeToken();
        if (token == null) return Enumerable.Empty<string>();
        var roles = new List<string>();

        // realm_access.roles
        if (token.Payload.TryGetValue("realm_access", out var realmAccessObj) && realmAccessObj is Newtonsoft.Json.Linq.JObject realmAccess)
        {
            var realmRoles = realmAccess["roles"] as Newtonsoft.Json.Linq.JArray;
            if (realmRoles != null)
                roles.AddRange(realmRoles.Select(r => r.ToString()));
        }
        else if (token.Payload.TryGetValue("realm_access", out var ra2) && ra2 is System.Collections.Generic.IDictionary<string, object> raDict)
        {
            if (raDict.TryGetValue("roles", out var rr) && rr is System.Collections.IEnumerable rrEnum)
                foreach (var r in rrEnum) roles.Add(r?.ToString() ?? "");
        }

        // resource_access.*.roles
        if (token.Payload.TryGetValue("resource_access", out var resAccessObj))
        {
            try
            {
                var json = Newtonsoft.Json.JsonConvert.SerializeObject(resAccessObj);
                var resAccess = Newtonsoft.Json.Linq.JObject.Parse(json);
                foreach (var prop in resAccess.Properties())
                {
                    var rRoles = prop.Value["roles"] as Newtonsoft.Json.Linq.JArray;
                    if (rRoles != null)
                        roles.AddRange(rRoles.Select(r => r.ToString()));
                }
            }
            catch { }
        }

        // Fallback: token.Claims of type "roles" / "groups" / "role"
        foreach (var claim in token.Claims.Where(c => c.Type == "roles" || c.Type == "role" || c.Type == "groups" || c.Type == "group"))
            roles.Add(claim.Value);

        return roles.Where(r => !string.IsNullOrWhiteSpace(r)).Distinct(StringComparer.OrdinalIgnoreCase);
    }

    public bool IsInRole(string role)
    {
        if (string.IsNullOrWhiteSpace(role)) return false;
        var normalized = role.Trim().ToLowerInvariant().Replace("_", "-").Replace(" ", "-");
        var roles = GetRoles().Select(r => r.ToLowerInvariant().Replace("_", "-").Replace(" ", "-")).ToList();

        // Exact match (including split last segment for "/customer" groups)
        if (roles.Any(r => r.Equals(normalized, StringComparison.OrdinalIgnoreCase) || r.Split('/').Last().Equals(normalized, StringComparison.OrdinalIgnoreCase)))
            return true;

        // Partial / contains match — mirrors frontend KeycloakAuthService.hasRole() which does includes check
        // This allows "Super Admin" / "super-admin" to satisfy "admin", and "base-admin-tf" to satisfy "admin"
        if (roles.Any(r => r.Contains(normalized) || normalized.Contains(r)))
            return true;

        // Special handling for admin family: "admin" should match super-admin, base-admin, administrator, etc.
        if (normalized == "admin")
        {
            return roles.Any(r => r.Contains("admin"));
        }
        if (normalized == "super-admin" || normalized == "superadmin")
        {
            return roles.Any(r => r.Contains("super") && r.Contains("admin"));
        }

        return false;
    }

    public bool IsAdmin() => IsInRole("admin") || IsInRole("super-admin") || IsInRole("base-admin-tf");
}